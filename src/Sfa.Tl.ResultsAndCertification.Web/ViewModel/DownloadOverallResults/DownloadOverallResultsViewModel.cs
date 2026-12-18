using Sfa.Tl.ResultsAndCertification.Common.Helpers;
using Sfa.Tl.ResultsAndCertification.Web.ViewComponents.Breadcrumb;
using System.Collections.Generic;

using BreadcrumbContent = Sfa.Tl.ResultsAndCertification.Web.Content.ViewComponents.Breadcrumb;

namespace Sfa.Tl.ResultsAndCertification.Web.ViewModel.DownloadResults
{
    public class DownloadOverallResultsViewModel
    {
        public int StartYear { get; set; }

        public string DisplayStartYear => $"{StartYear} to {StartYear + 1}";

        public bool IsOverallResultsAvailable { get; set; }

        public DownloadOverallResultsLinksViewModel DownloadLinks => new()
        {
            StartYear = StartYear,
            ShowPdfDescription = true
        };

        public BreadcrumbModel Breadcrumb
        {
            get
            {
                return new BreadcrumbModel
                {
                    BreadcrumbItems = new List<BreadcrumbItem>
                    {
                        new BreadcrumbItem { DisplayName = BreadcrumbContent.Home, RouteName = RouteConstants.Home },
                        new BreadcrumbItem { DisplayName = BreadcrumbContent.Download_Learner_Results }
                    }
                };
            }
        }
    }
}
