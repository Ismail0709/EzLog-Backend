using FolderApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Threading.Tasks;
using LogViewerApi.Services;
using LogViewerApi.Models;
using Microsoft.AspNetCore.Http.Features;
using System.IO.Compression;
using System.Runtime.CompilerServices;

namespace FolderApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class FolderController: ControllerBase
    {
        private readonly IFolderService _folderService;
        private readonly FolderState _folderState;
        private readonly IConfiguration _configuration;
        private readonly ILogParsingService _logParsingService;

        public FolderController(IFolderService folderService, FolderState folderState, IConfiguration configuration, ILogParsingService logParsingService)
        {
            _folderService = folderService;
            _folderState = folderState;
            _configuration = configuration;
            _logParsingService = logParsingService;
        }

        [HttpGet]
        public IActionResult getTree()
        {
            // if (!_folderState.isInitialized)
            // {
            //     return StatusCode(503, "Server is initializing! Please Wait ");
            // }
            // if(_folderState.RootNode == null)
            // {
            //     return NotFound("Root folder cannot be located");
            // }
            // return Ok(_folderState.RootNode);


            try
            {
                var tree = _folderService.GetFolderStructure();
                return Ok(tree);
                
            }
            catch (Exception ex)
            {
                
                return StatusCode(500, $"Error Scanning folders:  {ex.Message}");
            }
        }

        [HttpGet("file")]
        public async Task<IActionResult> GetFileContent(
            [FromQuery] string path, 
            [FromQuery] int page = 1, 
            [FromQuery] int pageSize = 50,
            [FromQuery] bool tail = false,
            [EnumeratorCancellation] CancellationToken ct = default)
            
        {

            int skip = (page - 1) * pageSize;

            if (!IsPathAllowed(path)) 
            { 
                return StatusCode(403, "Access to this path is denied."); 
            }

            if (!System.IO.File.Exists(path))
            {
                return NotFound("File not found");
            }

            try
            {
                using var fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

                var logs = new List<LogEntry>();
                // ******** This is for non tail logic ********
                // await foreach (var log in _logParsingService.ParseLogStreamAsync(fileStream, ct, skip, pageSize))
                // {
                //     logs.Add(log);
                // }

                // return Ok(logs);

                if (tail)
                {
                    long avgLogSize = 1024;
                    int bufferMultiplier = 2; // Read 2x what we think we need to be safe

                    long bytesNeeded = page * pageSize * avgLogSize * bufferMultiplier;

                    long bytesToRead = Math.Max(bytesNeeded, 100 * 1024);

                    long startPosition = Math.Max(0, fileStream.Length - bytesToRead);
                    fileStream.Seek(startPosition, SeekOrigin.Begin);

                    await foreach (var log in _logParsingService.ParseLogStreamAsync(fileStream, default, 0, int.MaxValue))
                    {
                        logs.Add(log);
                    }

                    int skipFromEnd = (page - 1) * pageSize;

                    if(logs.Count() > skipFromEnd)
                    {
                        logs = logs.SkipLast(skipFromEnd).TakeLast(pageSize).Reverse().ToList();
                    }
                    else
                    {
                        logs.Clear();
                    }

                }
                else 
                {
                    int skipCount = (page - 1) * pageSize;
                    int currentCount = 0;

                    await foreach (var log in _logParsingService.ParseLogStreamAsync(fileStream, default, 0, int.MaxValue))
                    {
                        if (currentCount < skipCount)
                        {
                            currentCount++;
                            continue;
                        }
                        logs.Add(log);
                        if (logs.Count >= pageSize) break;
                        currentCount++;
                    }
                }

                return Ok(logs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        [HttpGet("download")]
        [RequestSizeLimit(2147483648)] // Set max request size to 2GB
        [RequestFormLimits(MultipartBodyLengthLimit = 2147483648)]
        public async Task<IActionResult> DownloadZip([FromQuery] string path)
        {
            if (string.IsNullOrEmpty(path)) return BadRequest("Path is required");
            if (!IsPathAllowed(path)) return StatusCode(403, "Access denied.");
            if (!System.IO.File.Exists(path)) return NotFound("File not found");

            var syncIOFeature = HttpContext.Features.Get<IHttpBodyControlFeature>();
            if (syncIOFeature != null)
            {
                syncIOFeature.AllowSynchronousIO = true;
            }

            var fileName = Path.GetFileName(path);
            var zipFileName = $"{fileName}.zip";

            Response.ContentType = "application/octet-stream";
            Response.Headers.Append("Content-Disposition", $"attachment; filename=\"{zipFileName}\"");

            try 
            {
                using (var archive = new ZipArchive(Response.Body, ZipArchiveMode.Create, leaveOpen: true))
                {
                    var entry = archive.CreateEntry(fileName, CompressionLevel.Optimal);

                    using (var entryStream = entry.Open())
                    // 5. Use FileShare.ReadWrite to bypass locking issues
                    using (var fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        await fileStream.CopyToAsync(entryStream);
                    }
                } 

                await Response.Body.FlushAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Streaming error: {ex.Message}");
                // We throw so the client gets a network error instead of a "success" with empty file
                throw;
            }

            return new EmptyResult(); 
        }

        private bool IsPathAllowed(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return false;

            var allowedRoots = _configuration.GetSection("FileSystemSettings:RootPaths").Get<string[]>() 
                               ?? Array.Empty<string>();
            
            string fullRequestedPath = Path.GetFullPath(path);

            return allowedRoots.Any(root => 
            {
                string fullRoot = Path.GetFullPath(root);
                return fullRequestedPath.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase);
            });
        }
    }
}