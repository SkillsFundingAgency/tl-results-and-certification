using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Sfa.Tl.ResultsAndCertification.Application.Mappers;
using Sfa.Tl.ResultsAndCertification.Common.Enum;
using Sfa.Tl.ResultsAndCertification.Domain.Models;
using Sfa.Tl.ResultsAndCertification.Models.Contracts;
using Sfa.Tl.ResultsAndCertification.Tests.Common.DataProvider;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Sfa.Tl.ResultsAndCertification.IntegrationTests.Services.OverallResultCalculationServiceTests
{
    public class When_DownloadOverallResults_For_StartYear_IsCalled : OverallResultCalculationServiceBaseTest
    {
        private static readonly DateTime DownloadDate = new DateTime(2026, 8, 20);

        public override void Given()
        {
            SeedTestData();
            AddLearner(1111111111, "Zulu", 2023);
            AddLearner(1111111112, "Adams", 2023);
            AddLearner(1111111113, "Brown", 2023);
            AddLearner(1111111114, "Earlier", 2022);
            AddLearner(1111111115, "Current", 2024);
            AddLearner(1111111116, "Withdrawn", 2023, RegistrationPathwayStatus.Withdrawn);
            AddLearner(1111111117, "Unpublished", 2023, publishDate: DownloadDate.AddDays(1));
            AddLearner(1111111118, "Ended", 2023, endDate: DownloadDate.AddDays(-1));
            AddLearner(1111111119, "Opted out", 2023, isOptedin: false);
            DbContext.SaveChanges();
            CreateService();
        }

        public override Task When() => Task.CompletedTask;

        private void AddLearner(long uln, string surname, int startYear,
            RegistrationPathwayStatus status = RegistrationPathwayStatus.Active,
            DateTime? publishDate = null, DateTime? endDate = null, bool isOptedin = true)
        {
            var profile = SeedRegistrationData(uln, status);
            profile.Lastname = surname;
            var pathway = profile.TqRegistrationPathways.Single();
            pathway.AcademicYear = startYear;
            OverallResultDataProvider.CreateOverallResult(DbContext, new[]
            {
                new OverallResult
                {
                    TqRegistrationPathwayId = pathway.Id,
                    Details = "{\"TlevelTitle\":\"Test T Level\",\"PathwayName\":\"Test core\",\"SpecialismDetails\":[]}",
                    ResultAwarded = "Merit",
                    IsOptedin = isOptedin,
                    PublishDate = publishDate ?? DownloadDate,
                    EndDate = endDate
                }
            }.ToList(), true);
        }

        [Theory]
        [InlineData(2022, 1111111114L)]
        [InlineData(2024, 1111111115L)]
        public async Task Then_Only_Selected_Cohort_Is_In_Both_Exports(int startYear, long expectedUln)
        {
            var csv = await OverallResultCalculationService.DownloadOverallResultsDataAsync(TlProvider.UkPrn, startYear, DownloadDate);
            var pdf = await OverallResultCalculationService.DownloadOverallResultSlipsDataAsync(TlProvider.UkPrn, startYear, DownloadDate);
            csv.Select(x => x.Uln).Should().Equal(expectedUln);
            pdf.Select(x => x.Uln).Should().Equal(expectedUln);
        }

        [Fact]
        public async Task Then_Both_Exports_Are_Ordered_By_Surname_And_Exclude_Ineligible_Learners()
        {
            var csv = await OverallResultCalculationService.DownloadOverallResultsDataAsync(TlProvider.UkPrn, 2023, DownloadDate);
            var pdf = await OverallResultCalculationService.DownloadOverallResultSlipsDataAsync(TlProvider.UkPrn, 2023, DownloadDate);
            csv.Select(x => x.Uln).Should().Equal(1111111112, 1111111113, 1111111111);
            pdf.Select(x => x.Uln).Should().Equal(1111111112, 1111111113, 1111111111);
            csv.Select(x => x.LastName).Should().Equal("Adams", "Brown", "Zulu");
        }

        [Fact]
        public async Task Then_Other_Providers_And_Empty_Cohorts_Have_No_Results()
        {
            (await OverallResultCalculationService.DownloadOverallResultsDataAsync(99999999, 2023, DownloadDate)).Should().BeEmpty();
            (await OverallResultCalculationService.DownloadOverallResultSlipsDataAsync(99999999, 2023, DownloadDate)).Should().BeEmpty();
            (await OverallResultCalculationService.DownloadOverallResultsDataAsync(TlProvider.UkPrn, 2021, DownloadDate)).Should().BeEmpty();
            (await OverallResultCalculationService.DownloadOverallResultSlipsDataAsync(TlProvider.UkPrn, 2021, DownloadDate)).Should().BeEmpty();
        }

        [Fact]
        public void Then_Assessment_Response_Uses_Configured_Result_Calculation_Year()
        {
            var mapper = new MapperConfiguration(c => c.AddProfile<AssessmentMapper>(), NullLoggerFactory.Instance).CreateMapper();
            var response = mapper.Map<AssessmentSeriesDetails>(new AssessmentSeries { Year = 2026, ResultCalculationYear = 2023 });
            response.ResultCalculationYear.Should().Be(2023);
        }
    }
}
