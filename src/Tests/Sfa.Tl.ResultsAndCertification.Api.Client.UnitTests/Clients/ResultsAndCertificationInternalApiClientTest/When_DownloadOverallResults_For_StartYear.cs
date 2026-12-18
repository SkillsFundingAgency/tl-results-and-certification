using FluentAssertions;
using NSubstitute;
using Sfa.Tl.ResultsAndCertification.Api.Client.Clients;
using Sfa.Tl.ResultsAndCertification.Api.Client.Interfaces;
using Sfa.Tl.ResultsAndCertification.Common.Helpers;
using Sfa.Tl.ResultsAndCertification.Models.Configuration;
using Sfa.Tl.ResultsAndCertification.Models.Contracts.DataExport;
using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace Sfa.Tl.ResultsAndCertification.Api.Client.UnitTests.Clients.ResultsAndCertificationInternalApiClientTest
{
    public class When_DownloadOverallResults_For_StartYear
    {
        [Theory]
        [InlineData(false, 2022)]
        [InlineData(true, 2022)]
        [InlineData(false, 2023)]
        [InlineData(true, 2023)]
        [InlineData(false, null)]
        [InlineData(true, null)]
        public async Task Then_StartYear_Is_Passed_In_Download_Request(bool resultSlips, int? startYear)
        {
            var expected = new DataExportResponse { BlobUniqueReference = Guid.NewGuid(), IsDataFound = true };
            string template = startYear.HasValue
                ? (resultSlips ? ApiConstants.DownloadOverallResultSlipsDataForStartYearUri : ApiConstants.DownloadOverallResultsDataForStartYearUri)
                : (resultSlips ? ApiConstants.DownloadOverallResultSlipsDataUri : ApiConstants.DownloadOverallResultsDataUri);
            string uri = string.Format(template, 10011881, "test@example.com", startYear);

            using var httpClient = new HttpClient(new MockHttpMessageHandler<DataExportResponse>(expected, uri, HttpStatusCode.OK));
            var configuration = new ResultsAndCertificationConfiguration
            {
                ResultsAndCertificationInternalApiSettings = new ResultsAndCertificationInternalApiSettings { Uri = "http://tlevel.api.com" }
            };
            var client = new ResultsAndCertificationInternalApiClient(httpClient, Substitute.For<ITokenServiceClient>(), configuration);

            var result = startYear.HasValue
                ? (resultSlips
                    ? await client.DownloadOverallResultSlipsDataAsync(10011881, "test@example.com", startYear.Value)
                    : await client.DownloadOverallResultsDataAsync(10011881, "test@example.com", startYear.Value))
                : (resultSlips
                    ? await client.DownloadOverallResultSlipsDataAsync(10011881, "test@example.com")
                    : await client.DownloadOverallResultsDataAsync(10011881, "test@example.com"));

            result.BlobUniqueReference.Should().Be(expected.BlobUniqueReference);
        }
    }
}
