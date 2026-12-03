using Sfa.Tl.ResultsAndCertification.Common.Helpers;
using Sfa.Tl.ResultsAndCertification.Web.ViewComponents.Breadcrumb;
using System.Collections.Generic;
using BreadcrumbContent = Sfa.Tl.ResultsAndCertification.Web.Content.ViewComponents.Breadcrumb;

namespace Sfa.Tl.ResultsAndCertification.Web.ViewModel.DownloadResults
{
    public class DownloadOverallResultsForViewModel
    {
        public int StartYear { get; set; }

        public string DisplayStartYear => $"{StartYear} to {StartYear + 1}";

        public DownloadOverallResultsLinksViewModel DownloadLinks => new()
        {
            StartYear = StartYear
        };

        public BreadcrumbModel Breadcrumb => new BreadcrumbModel
        {
            BreadcrumbItems = new List<BreadcrumbItem>
            {
                new BreadcrumbItem { DisplayName = BreadcrumbContent.Home, RouteName = RouteConstants.Home },
                new BreadcrumbItem { DisplayName = BreadcrumbContent.Download_Learner_Results, RouteName = RouteConstants.DownloadOverallResultsPage },
                new BreadcrumbItem { DisplayName = BreadcrumbContent.Historic_Results, RouteName = RouteConstants.DownloadHistoricOverallResults },
                new BreadcrumbItem { DisplayName = string.Format(BreadcrumbContent.Download_Results_For, DisplayStartYear) }
            }
        };
    }
}
