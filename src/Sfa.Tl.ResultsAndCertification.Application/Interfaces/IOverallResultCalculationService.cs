using Sfa.Tl.ResultsAndCertification.Domain.Models;
using Sfa.Tl.ResultsAndCertification.Models.DownloadOverallResults;
using Sfa.Tl.ResultsAndCertification.Models.Functions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sfa.Tl.ResultsAndCertification.Application.Interfaces
{
    public interface IOverallResultCalculationService
    {
        Task<AssessmentSeries> GetResultCalculationAssessmentAsync(DateTime runDate);
        Task<List<OverallResultResponse>> CalculateOverallResultsAsync(DateTime runDate);
        Task<bool> SaveOverallResultsAsync(IList<OverallResult> overallResults);
        Task<IList<DownloadOverallResultsData>> DownloadOverallResultsDataAsync(long providerUkprn, DateTime now);
        Task<IList<DownloadOverallResultsData>> DownloadOverallResultsDataAsync(long providerUkprn, int startYear, DateTime now);
        Task<IList<DownloadOverallResultSlipsData>> DownloadOverallResultSlipsDataAsync(long providerUkprn, DateTime now);
        Task<IList<DownloadOverallResultSlipsData>> DownloadOverallResultSlipsDataAsync(long providerUkprn, int startYear, DateTime now);
        Task<DownloadOverallResultSlipsData> DownloadLearnerOverallResultSlipsDataAsync(long providerUkprn, long profileId);
    }
}