using Sfa.Tl.ResultsAndCertification.Common.Helpers;
using Sfa.Tl.ResultsAndCertification.Web.ViewComponents.Breadcrumb;
using Sfa.Tl.ResultsAndCertification.Web.ViewModel.ProviderRegistrations;
using System.Collections.Generic;
using BreadcrumbContent = Sfa.Tl.ResultsAndCertification.Web.Content.ViewComponents.Breadcrumb;

namespace Sfa.Tl.ResultsAndCertification.Web.ViewModel.DownloadResults
{
    public class DownloadHistoricOverallResultsViewModel
    {
        public IList<AvailableStartYearViewModel> AvailableStartYearViewModels { get; set; }

        public BreadcrumbModel Breadcrumb => new BreadcrumbModel
        {
            BreadcrumbItems = new List<BreadcrumbItem>
            {
                new BreadcrumbItem { DisplayName = BreadcrumbContent.Home, RouteName = RouteConstants.Home },
                new BreadcrumbItem { DisplayName = BreadcrumbContent.Download_Learner_Results, RouteName = RouteConstants.DownloadOverallResultsPage },
                new BreadcrumbItem { DisplayName = BreadcrumbContent.Historic_Results }
            }
        };
    }
}
