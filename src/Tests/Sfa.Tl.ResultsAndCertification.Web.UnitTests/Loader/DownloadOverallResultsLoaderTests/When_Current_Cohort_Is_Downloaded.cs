using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Sfa.Tl.ResultsAndCertification.Api.Client.Interfaces;
using Sfa.Tl.ResultsAndCertification.Common.Enum;
using Sfa.Tl.ResultsAndCertification.Common.Services.BlobStorage.Interface;
using Sfa.Tl.ResultsAndCertification.Models.BlobStorage;
using Sfa.Tl.ResultsAndCertification.Models.Contracts.DataExport;
using Sfa.Tl.ResultsAndCertification.Web.Loader;
using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace Sfa.Tl.ResultsAndCertification.Web.UnitTests.Loader.DownloadOverallResultsLoaderTests
{
    public class When_Current_Cohort_Is_Downloaded
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Then_Existing_Admin_Download_Uses_Current_Cohort_Endpoint(bool resultSlips)
        {
            var client = Substitute.For<IResultsAndCertificationInternalApiClient>();
            var storage = Substitute.For<IBlobStorageService>();
            var response = new DataExportResponse { BlobUniqueReference = Guid.NewGuid() };
            client.DownloadOverallResultsDataAsync(10011881, "admin@example.com").Returns(response);
            client.DownloadOverallResultSlipsDataAsync(10011881, "admin@example.com").Returns(response);
            using var expected = new MemoryStream();
            var documentType = resultSlips ? DocumentType.ResultSlips : DocumentType.OverallResults;
            var fileType = resultSlips ? FileType.Pdf : FileType.Csv;
            storage.DownloadFileAsync(Arg.Is<BlobStorageData>(x =>
                x.ContainerName == documentType.ToString() &&
                x.SourceFilePath == "10011881" &&
                x.BlobFileName == $"{response.BlobUniqueReference}.{fileType}")).Returns(expected);
            var loader = new DownloadOverallResultsLoader(client, storage, Substitute.For<ILogger<DownloadOverallResultsLoader>>());

            var result = resultSlips
                ? await loader.DownloadOverallResultSlipsDataAsync(10011881, "admin@example.com")
                : await loader.DownloadOverallResultsDataAsync(10011881, "admin@example.com");

            result.Should().BeSameAs(expected);
            if (resultSlips)
                await client.Received(1).DownloadOverallResultSlipsDataAsync(10011881, "admin@example.com");
            else
                await client.Received(1).DownloadOverallResultsDataAsync(10011881, "admin@example.com");
            await client.DidNotReceive().GetResultCalculationAssessmentAsync();
        }
    }
}
