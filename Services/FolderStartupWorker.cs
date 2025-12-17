using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace FolderApi.Services
{
    public class FolderStartupWorker : BackgroundService
    {
        private readonly IFolderService _folderService;
        private readonly ILogger<FolderStartupWorker> _logger;

        public FolderStartupWorker(IFolderService folderService, ILogger<FolderStartupWorker> logger)
        {
            _folderService =folderService;
            _logger = logger;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(" Background Worker Started: Folder Structuring Triggering...");

            return Task.Run(()=>
            {
                _folderService.LoadFolderStructure();
            }, stoppingToken);
        }
    }

   
}