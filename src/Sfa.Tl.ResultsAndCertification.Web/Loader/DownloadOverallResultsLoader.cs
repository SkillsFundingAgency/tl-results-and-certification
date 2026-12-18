using Microsoft.Extensions.Logging;
using Sfa.Tl.ResultsAndCertification.Api.Client.Interfaces;
using Sfa.Tl.ResultsAndCertification.Common.Enum;
using Sfa.Tl.ResultsAndCertification.Common.Helpers;
using Sfa.Tl.ResultsAndCertification.Common.Services.BlobStorage.Interface;
using Sfa.Tl.ResultsAndCertification.Models.BlobStorage;
using Sfa.Tl.ResultsAndCertification.Models.Contracts.DataExport;
using Sfa.Tl.ResultsAndCertification.Web.Loader.Interfaces;
using Sfa.Tl.ResultsAndCertification.Web.ViewModel.ProviderRegistrations;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Sfa.Tl.ResultsAndCertification.Web.Loader
{
    public class DownloadOverallResultsLoader : IDownloadOverallResultsLoader
    {
        private readonly IResultsAndCertificationInternalApiClient _internalApiClient;
        private readonly IBlobStorageService _blobStorageService;
        private readonly ILogger<DownloadOverallResultsLoader> _logger;


        public DownloadOverallResultsLoader(IResultsAndCertificationInternalApiClient internalApiClient,
            IBlobStorageService blobStorageService,
            ILogger<DownloadOverallResultsLoader> logger)
        {
            _internalApiClient = internalApiClient;
            _blobStorageService = blobStorageService;
            _logger = logger;
        }

        public async Task<int?> GetCurrentStartYearAsync()
        {
            var assessment = await _internalApiClient.GetResultCalculationAssessmentAsync();
            return assessment?.ResultCalculationYear > 0 ? assessment.ResultCalculationYear : null;
        }

        public async Task<IList<AvailableStartYearViewModel>> GetAvailableStartYearsAsync()
        {
            int? currentStartYear = await GetCurrentStartYearAsync();
            return currentStartYear.HasValue ? await GetAvailableStartYearsAsync(currentStartYear.Value) : null;
        }

        public async Task<IList<AvailableStartYearViewModel>> GetAvailableStartYearsAsync(int currentStartYear)
        {
            var startYears = await _internalApiClient.GetProviderRegistrationsAvailableStartYearsAsync();
            return startYears?.Where(year => year >= currentStartYear - 2 && year < currentStartYear)
                .OrderBy(year => year)
                .Select(year => new AvailableStartYearViewModel { Year = year, DisplayYear = $"{year} to {year + 1}" })
                .ToList();
        }

        public async Task<Stream> DownloadOverallResultsDataAsync(long providerUkprn, string requestedBy)
        {
            var response = await _internalApiClient.DownloadOverallResultsDataAsync(providerUkprn, requestedBy);
            return await DownloadFileAsync(providerUkprn, response, DocumentType.OverallResults, FileType.Csv);
        }

        public async Task<Stream> DownloadOverallResultsDataAsync(long providerUkprn, string requestedBy, int startYear)
        {
            var response = await _internalApiClient.DownloadOverallResultsDataAsync(providerUkprn, requestedBy, startYear);
            return await DownloadFileAsync(providerUkprn, response, DocumentType.OverallResults, FileType.Csv);
        }

        public async Task<Stream> DownloadOverallResultSlipsDataAsync(long providerUkprn, string requestedBy)
        {
            var response = await _internalApiClient.DownloadOverallResultSlipsDataAsync(providerUkprn, requestedBy);
            return await DownloadFileAsync(providerUkprn, response, DocumentType.ResultSlips, FileType.Pdf);
        }

        public async Task<Stream> DownloadOverallResultSlipsDataAsync(long providerUkprn, string requestedBy, int startYear)
        {
            var response = await _internalApiClient.DownloadOverallResultSlipsDataAsync(providerUkprn, requestedBy, startYear);
            return await DownloadFileAsync(providerUkprn, response, DocumentType.ResultSlips, FileType.Pdf);
        }

        private async Task<Stream> DownloadFileAsync(long providerUkprn, DataExportResponse response, DocumentType documentType, FileType fileType)
        {
            if (response == null || response.BlobUniqueReference == Guid.Empty)
                return null;

            var fileStream = await _blobStorageService.DownloadFileAsync(new BlobStorageData
            {
                ContainerName = documentType.ToString(),
                SourceFilePath = $"{providerUkprn}",
                BlobFileName = $"{response.BlobUniqueReference}.{fileType}"
            });

            if (fileStream == null)
            {
                _logger.LogWarning(LogEvent.FileStreamNotFound,
                    $"No FileStream found to download results data. Method: {nameof(DownloadFileAsync)}(ContainerName: {documentType}, BlobFileName = {response.BlobUniqueReference}, SourceFilePath = {providerUkprn})");
            }
            return fileStream;
        }

        public async Task<Stream> DownloadLearnerOverallResultSlipsDataAsync(long providerUkprn, int profileId, string requestedBy)
        {
            var apiResponse = await _internalApiClient.DownloadLearnerOverallResultSlipsDataAsync(providerUkprn, profileId, requestedBy);
            if (apiResponse == null || apiResponse.BlobUniqueReference == Guid.Empty)
                return null;

            var fileStream = await _blobStorageService.DownloadFileAsync(new BlobStorageData
            {
                ContainerName = DocumentType.ResultSlips.ToString(),
                SourceFilePath = $"{providerUkprn}",
                BlobFileName = $"{apiResponse.BlobUniqueReference}.{FileType.Pdf}"
            });

            if (fileStream == null)
            {
                var blobReadError = $"No FileStream found to download overallresults data. Method: DownloadOverallResultsDataAsync(ContainerName: {DocumentType.OverallResults}, BlobFileName = {apiResponse.BlobUniqueReference}, SourceFilePath = {providerUkprn})";
                _logger.LogWarning(LogEvent.FileStreamNotFound, blobReadError);
            }
            return fileStream;
        }
    }
}
