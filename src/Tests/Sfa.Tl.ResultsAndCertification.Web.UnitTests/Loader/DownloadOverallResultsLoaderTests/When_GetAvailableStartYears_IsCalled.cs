using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Sfa.Tl.ResultsAndCertification.Api.Client.Interfaces;
using Sfa.Tl.ResultsAndCertification.Common.Services.BlobStorage.Interface;
using Sfa.Tl.ResultsAndCertification.Models.Contracts;
using Sfa.Tl.ResultsAndCertification.Web.Loader;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Sfa.Tl.ResultsAndCertification.Web.UnitTests.Loader.DownloadOverallResultsLoaderTests
{
    public class When_GetAvailableStartYears_IsCalled
    {
        [Fact]
        public async Task Then_Known_Current_Year_Is_Reused_Without_Another_Assessment_Request()
        {
            var client = Substitute.For<IResultsAndCertificationInternalApiClient>();
            client.GetProviderRegistrationsAvailableStartYearsAsync().Returns(new List<int> { 2021, 2022, 2023, 2024 });
            var loader = new DownloadOverallResultsLoader(client, Substitute.For<IBlobStorageService>(), Substitute.For<ILogger<DownloadOverallResultsLoader>>());

            var result = await loader.GetAvailableStartYearsAsync(2024);

            result.Select(x => x.Year).Should().Equal(2022, 2023);
            await client.DidNotReceive().GetResultCalculationAssessmentAsync();
        }

        [Fact]
        public async Task Then_Missing_Assessment_Does_Not_Offer_Any_Cohorts()
        {
            var client = Substitute.For<IResultsAndCertificationInternalApiClient>();
            client.GetResultCalculationAssessmentAsync().Returns((AssessmentSeriesDetails)null);
            var loader = new DownloadOverallResultsLoader(client, Substitute.For<IBlobStorageService>(), Substitute.For<ILogger<DownloadOverallResultsLoader>>());

            (await loader.GetCurrentStartYearAsync()).Should().BeNull();
            (await loader.GetAvailableStartYearsAsync()).Should().BeNull();
            await client.DidNotReceive().GetProviderRegistrationsAvailableStartYearsAsync();
        }

        [Theory]
        [InlineData(2022)]
        [InlineData(2024)]
        [InlineData(2026)]
        public async Task Then_Only_Previous_Two_Cohorts_Are_Returned_In_Ascending_Order(int currentStartYear)
        {
            var client = Substitute.For<IResultsAndCertificationInternalApiClient>();
            client.GetResultCalculationAssessmentAsync().Returns(new AssessmentSeriesDetails { Year = 2099, ResultCalculationYear = currentStartYear });
            client.GetProviderRegistrationsAvailableStartYearsAsync().Returns(new List<int> { currentStartYear + 1, currentStartYear - 1, currentStartYear - 3, currentStartYear, currentStartYear - 2 });
            var loader = new DownloadOverallResultsLoader(client, Substitute.For<IBlobStorageService>(), Substitute.For<ILogger<DownloadOverallResultsLoader>>());

            (await loader.GetCurrentStartYearAsync()).Should().Be(currentStartYear);
            var result = await loader.GetAvailableStartYearsAsync();
            result.Select(x => x.Year).Should().Equal(currentStartYear - 2, currentStartYear - 1);
            result.Select(x => x.DisplayYear).Should().Equal($"{currentStartYear - 2} to {currentStartYear - 1}", $"{currentStartYear - 1} to {currentStartYear}");
        }

        [Fact]
        public async Task Then_Years_Without_Academic_Year_Data_Are_Not_Offered()
        {
            var client = Substitute.For<IResultsAndCertificationInternalApiClient>();
            client.GetResultCalculationAssessmentAsync().Returns(new AssessmentSeriesDetails { ResultCalculationYear = 2021 });
            client.GetProviderRegistrationsAvailableStartYearsAsync().Returns(new List<int> { 2020, 2021 });
            var loader = new DownloadOverallResultsLoader(client, Substitute.For<IBlobStorageService>(), Substitute.For<ILogger<DownloadOverallResultsLoader>>());

            (await loader.GetAvailableStartYearsAsync()).Select(x => x.Year).Should().Equal(2020);
        }
    }
}
