namespace Sfa.Tl.ResultsAndCertification.Web.ViewModel.DownloadResults
{
    public class DownloadOverallResultsLinksViewModel
    {
        public int StartYear { get; set; }

        public string DisplayStartYear => $"{StartYear} to {StartYear + 1}";

        public bool ShowPdfDescription { get; set; }
    }
}
