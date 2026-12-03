using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using Sfa.Tl.ResultsAndCertification.Common.Helpers;
using Sfa.Tl.ResultsAndCertification.Web.ViewModel.DownloadResults;
using Sfa.Tl.ResultsAndCertification.Web.ViewModel.ProviderRegistrations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace Sfa.Tl.ResultsAndCertification.Web.UnitTests.Controllers.DownloadOverallResultsControllerTests
{
    public class When_Cohort_Is_Selected : DownloadResultsControllerTestBase
    {
        protected override DateTime CurrentDate => DateTime.Today.AddDays(-1);

        public override void Given()
        {
            var startYears = new List<AvailableStartYearViewModel>
            {
                new AvailableStartYearViewModel { Year = 2022, DisplayYear = "2022 to 2023" },
                new AvailableStartYearViewModel { Year = 2023, DisplayYear = "2023 to 2024" }
            };
            DownloadOverallResultsLoader.GetAvailableStartYearsAsync().Returns(startYears);
            DownloadOverallResultsLoader.GetAvailableStartYearsAsync(Arg.Any<int>()).Returns(startYears);
        }

        public override Task When() => Task.CompletedTask;

        [Fact]
        public async Task Then_Historic_Years_And_Breadcrumbs_Are_Returned()
        {
            var result = await Controller.DownloadHistoricOverallResultsAsync() as ViewResult;
            var model = result.Model as DownloadHistoricOverallResultsViewModel;
            model.AvailableStartYearViewModels.Should().HaveCount(2);
            model.Breadcrumb.BreadcrumbItems.Should().HaveCount(3);
            model.Breadcrumb.BreadcrumbItems[1].RouteName.Should().Be(RouteConstants.DownloadOverallResultsPage);
            model.Breadcrumb.BreadcrumbItems[2].DisplayName.Should().Be("Historic results");
        }

        [Theory]
        [InlineData(2022, "2022 to 2023")]
        [InlineData(2023, "2023 to 2024")]
        public async Task Then_Selected_Year_And_Breadcrumbs_Are_Returned(int startYear, string displayYear)
        {
            var result = await Controller.DownloadOverallResultsForAsync(startYear) as ViewResult;
            var model = result.Model as DownloadOverallResultsForViewModel;
            model.StartYear.Should().Be(startYear);
            model.DisplayStartYear.Should().Be(displayYear);
            model.DownloadLinks.StartYear.Should().Be(startYear);
            model.DownloadLinks.ShowPdfDescription.Should().BeFalse();
            model.Breadcrumb.BreadcrumbItems.Should().HaveCount(4);
            model.Breadcrumb.BreadcrumbItems[2].RouteName.Should().Be(RouteConstants.DownloadHistoricOverallResults);
            model.Breadcrumb.BreadcrumbItems[3].DisplayName.Should().Be($"Download results for {displayYear}");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(2021)]
        [InlineData(2024)]
        [InlineData(2025)]
        public async Task Then_Unavailable_Historic_Year_Is_Rejected(int startYear)
        {
            var result = await Controller.DownloadOverallResultsForAsync(startYear) as RedirectToRouteResult;
            result.RouteName.Should().Be(RouteConstants.PageNotFound);
        }

        [Theory]
        [InlineData(2022)]
        [InlineData(2023)]
        [InlineData(2024)]
        public async Task Then_Both_Downloads_Use_Selected_Cohort(int startYear)
        {
            int expectedYear = startYear;
            DownloadOverallResultsLoader.DownloadOverallResultsDataAsync(ProviderUkprn, Email, expectedYear).Returns(new MemoryStream());
            DownloadOverallResultsLoader.DownloadOverallResultSlipsDataAsync(ProviderUkprn, Email, expectedYear).Returns(new MemoryStream());

            (await Controller.DownloadOverallResultsFileAsync(startYear)).Should().BeAssignableTo<FileStreamResult>();
            (await Controller.DownloadOverallResultSlipsFileAsync(startYear)).Should().BeAssignableTo<FileStreamResult>();

            await DownloadOverallResultsLoader.Received(1).DownloadOverallResultsDataAsync(ProviderUkprn, Email, expectedYear);
            await DownloadOverallResultsLoader.Received(1).DownloadOverallResultSlipsDataAsync(ProviderUkprn, Email, expectedYear);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(2021)]
        [InlineData(2025)]
        public async Task Then_Unavailable_Download_Year_Is_Rejected(int startYear)
        {
            var csv = await Controller.DownloadOverallResultsFileAsync(startYear) as RedirectToRouteResult;
            var pdf = await Controller.DownloadOverallResultSlipsFileAsync(startYear) as RedirectToRouteResult;
            csv.RouteName.Should().Be(RouteConstants.PageNotFound);
            pdf.RouteName.Should().Be(RouteConstants.PageNotFound);
            await DownloadOverallResultsLoader.DidNotReceiveWithAnyArgs().DownloadOverallResultsDataAsync(default, default, default);
            await DownloadOverallResultsLoader.DidNotReceiveWithAnyArgs().DownloadOverallResultSlipsDataAsync(default, default, default);
        }

        [Fact]
        public async Task Then_Missing_Assessment_Redirects_To_Service_Problem()
        {
            DownloadOverallResultsLoader.GetCurrentStartYearAsync().Returns((int?)null);
            var result = await Controller.DownloadOverallResults() as RedirectToRouteResult;
            result.RouteName.Should().Be(RouteConstants.ProblemWithService);
        }

        [Fact]
        public async Task Then_Unavailable_Start_Years_Redirect_To_Service_Problem()
        {
            DownloadOverallResultsLoader.GetAvailableStartYearsAsync().Returns((IList<AvailableStartYearViewModel>)null);
            var result = await Controller.DownloadHistoricOverallResultsAsync() as RedirectToRouteResult;
            result.RouteName.Should().Be(RouteConstants.ProblemWithService);
            var selectedYearResult = await Controller.DownloadOverallResultsForAsync(2023) as RedirectToRouteResult;
            selectedYearResult.RouteName.Should().Be(RouteConstants.ProblemWithService);
        }

        [Fact]
        public async Task Then_Current_Cohort_Is_In_Main_Page_Model()
        {
            var result = await Controller.DownloadOverallResults() as ViewResult;
            var model = result.Model as DownloadOverallResultsViewModel;
            model.StartYear.Should().Be(2024);
            model.DisplayStartYear.Should().Be("2024 to 2025");
            model.DownloadLinks.StartYear.Should().Be(2024);
            model.DownloadLinks.ShowPdfDescription.Should().BeTrue();
        }
    }
}
