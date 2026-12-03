using Sfa.Tl.ResultsAndCertification.Web.ViewModel.ProviderRegistrations;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Sfa.Tl.ResultsAndCertification.Web.Loader.Interfaces
{
    public interface IDownloadOverallResultsLoader
    {
        Task<int?> GetCurrentStartYearAsync();
        Task<IList<AvailableStartYearViewModel>> GetAvailableStartYearsAsync();
        Task<IList<AvailableStartYearViewModel>> GetAvailableStartYearsAsync(int currentStartYear);
        Task<Stream> DownloadOverallResultsDataAsync(long providerUkprn, string performedBy);
        Task<Stream> DownloadOverallResultsDataAsync(long providerUkprn, string performedBy, int startYear);
        Task<Stream> DownloadOverallResultSlipsDataAsync(long providerUkprn, string performedBy);
        Task<Stream> DownloadOverallResultSlipsDataAsync(long providerUkprn, string performedBy, int startYear);
        Task<Stream> DownloadLearnerOverallResultSlipsDataAsync(long providerUkprn, int profileId, string performedBy);
    }
}
