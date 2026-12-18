using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Sfa.Tl.ResultsAndCertification.Common.Extensions;
using Sfa.Tl.ResultsAndCertification.Common.Helpers;
using Sfa.Tl.ResultsAndCertification.Models.Configuration;
using Sfa.Tl.ResultsAndCertification.Web.FileResult;
using Sfa.Tl.ResultsAndCertification.Web.Loader.Interfaces;
using Sfa.Tl.ResultsAndCertification.Web.ViewModel.DownloadResults;
using System;
using System.Linq;
using System.Threading.Tasks;

using DownloadOverallResultContent = Sfa.Tl.ResultsAndCertification.Web.Content.DownloadOverallResults.DownloadOverallResults;

namespace Sfa.Tl.ResultsAndCertification.Web.Controllers
{
    [Authorize(Policy = RolesExtensions.RequireLearnerRecordsEditorAccess)]
    public class DownloadOverallResultsController : Controller
    {
        private readonly ResultsAndCertificationConfiguration _configuration;
        private readonly IDownloadOverallResultsLoader _downloadOverallResultsLoader;
        private readonly ILogger _logger;

        public DownloadOverallResultsController(ResultsAndCertificationConfiguration configuration,
            IDownloadOverallResultsLoader downloadOverallResultsLoader,
            ILogger<DownloadOverallResultsController> logger)
        {
            _configuration = configuration;
            _downloadOverallResultsLoader = downloadOverallResultsLoader;
            _logger = logger;
        }

        [HttpGet]
        [Route("download-tlevel-results", Name = RouteConstants.DownloadOverallResultsPage)]
        public async Task<IActionResult> DownloadOverallResults()
        {
            int? startYear = await _downloadOverallResultsLoader.GetCurrentStartYearAsync();
            if (!startYear.HasValue)
                return RedirectToRoute(RouteConstants.ProblemWithService);

            var viewModel = new DownloadOverallResultsViewModel
            {
                StartYear = startYear.Value,
                IsOverallResultsAvailable =
                    _configuration.OverallResultsAvailableDate == null ||
                    DateTime.Today >= _configuration.OverallResultsAvailableDate
            };

            return View(viewModel);
        }

        [HttpGet]
        [Route("download-historic-tlevel-results", Name = RouteConstants.DownloadHistoricOverallResults)]
        public async Task<IActionResult> DownloadHistoricOverallResultsAsync()
        {
            var startYears = await _downloadOverallResultsLoader.GetAvailableStartYearsAsync();
            if (startYears == null)
                return RedirectToRoute(RouteConstants.ProblemWithService);

            return View(new DownloadHistoricOverallResultsViewModel { AvailableStartYearViewModels = startYears });
        }

        [HttpGet]
        [Route("download-tlevel-results-for/{startYear:int}", Name = RouteConstants.DownloadOverallResultsFor)]
        public async Task<IActionResult> DownloadOverallResultsForAsync(int startYear)
        {
            var startYears = await _downloadOverallResultsLoader.GetAvailableStartYearsAsync();
            if (startYears == null)
                return RedirectToRoute(RouteConstants.ProblemWithService);

            if (!ModelState.IsValid || !startYears.Any(year => year.Year == startYear))
                return RedirectToRoute(RouteConstants.PageNotFound);

            return View(new DownloadOverallResultsForViewModel { StartYear = startYear });
        }

        [HttpGet]
        [Route("download-tlevel-results-file/{startYear:int}", Name = RouteConstants.DownloadOverallResultsFile)]
        public async Task<IActionResult> DownloadOverallResultsFileAsync(int startYear)
        {
            if (!await IsStartYearAvailableAsync(startYear))
                return RedirectToRoute(RouteConstants.PageNotFound);

            var fileStream = await _downloadOverallResultsLoader.DownloadOverallResultsDataAsync(User.GetUkPrn(), User.GetUserEmail(), startYear);
            if (fileStream == null)
            {
                _logger.LogWarning(LogEvent.FileStreamNotFound, $"No FileStream found to download overall results. Method: DownloadOverallResultsDataAsync({User.GetUkPrn()}, {User.GetUserEmail()})");
                return RedirectToRoute(RouteConstants.PageNotFound);
            }

            fileStream.Position = 0;
            return new CsvFileStreamResult(fileStream, DownloadOverallResultContent.Download_Filename);
        }

        [HttpGet]
        [Route("download-tlevel-result-slips-file/{startYear:int}", Name = RouteConstants.DownloadOverallResultSlipsFile)]
        public async Task<IActionResult> DownloadOverallResultSlipsFileAsync(int startYear)
        {
            if (!await IsStartYearAvailableAsync(startYear))
                return RedirectToRoute(RouteConstants.PageNotFound);

            var fileStream = await _downloadOverallResultsLoader.DownloadOverallResultSlipsDataAsync(User.GetUkPrn(), User.GetUserEmail(), startYear);
            if (fileStream == null)
            {
                _logger.LogWarning(LogEvent.FileStreamNotFound, $"No FileStream found to download overall results. Method: DownloadOverallResultSlipsDataAsync({User.GetUkPrn()}, {User.GetUserEmail()})");
                return RedirectToRoute(RouteConstants.PageNotFound);
            }

            fileStream.Position = 0;
            return new PdfFileStreamResult(fileStream, DownloadOverallResultContent.Download_ResultSlips_Filename);
        }

        private async Task<bool> IsStartYearAvailableAsync(int startYear)
        {
            if (!ModelState.IsValid)
                return false;

            int? currentStartYear = await _downloadOverallResultsLoader.GetCurrentStartYearAsync();
            if (!currentStartYear.HasValue)
                return false;

            if (startYear == currentStartYear)
                return true;

            var startYears = await _downloadOverallResultsLoader.GetAvailableStartYearsAsync(currentStartYear.Value);
            return startYears != null && startYears.Any(year => year.Year == startYear);
        }

        [HttpGet]
        [Route("download-learner-tlevel-result-slips-file/{profileId}", Name = RouteConstants.DownloadLearnerOverallResultSlipsFile)]
        public async Task<IActionResult> DownloadLearnerOverallResultSlipsFileAsync(int profileId)
        {
            var fileStream = await _downloadOverallResultsLoader.DownloadLearnerOverallResultSlipsDataAsync(User.GetUkPrn(), profileId, User.GetUserEmail());
            if (fileStream == null)
            {
                _logger.LogWarning(LogEvent.FileStreamNotFound, $"No FileStream found to download overall results. Method: DownloadLearnerOverallResultSlipsDataAsync({User.GetUkPrn()}, {profileId} ,{User.GetUserEmail()})");
                return RedirectToRoute(RouteConstants.PageNotFound);
            }

            fileStream.Position = 0;
            return new PdfFileStreamResult(fileStream, DownloadOverallResultContent.Download_ResultSlips_Filename);
        }
    }
}
