using FolderApi.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.IO;
using System;
using System.Collections.Generic;

namespace FolderApi.Services
{
public class FolderService : IFolderService
    {
        private readonly FolderState _folderState;
        private readonly IConfiguration _configuration;
        private readonly ILogger<FolderService>  _logger;

        public FolderService(FolderState folderState, IConfiguration configuration, ILogger<FolderService> logger)
        {
            _folderState = folderState;
            _configuration = configuration;
            _logger = logger;
        }


        public FolderNode GetFolderStructure()
        {
            var rootPaths = _configuration.GetSection("FileSystemSettings:RootPaths").Get<string[]>() ?? Array.Empty<string>();

            _logger.LogInformation($"Starting scan for {rootPaths.Length} configured paths.");

            var virtualMasterNode = new FolderNode
            {
                Name = "Log Repositories",
                FullPath = "ROOT",
                isFile = false,
                Children = new List<FolderNode>()
            };

            foreach (var path in rootPaths)
            {
                if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
                {
                    _logger.LogError($"Configured path does not exist or is invalid: {path}");
                    continue;
                }

                try
                {
                    var dirInfo = new DirectoryInfo(path);

                    string displayName = dirInfo.Name;

                    if(dirInfo.Parent != null)
                    {
                        displayName = $"{dirInfo.Name} ({dirInfo.Parent.Name})";
                    }

                    var rootNode = new FolderNode
                    {
                        Name = displayName,
                        FullPath = dirInfo.FullName,
                        isFile = false,
                        Children = GetFileSystemEntries(dirInfo.FullName)
                    };

                    virtualMasterNode.Children.Add(rootNode);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error processing root path: {path}");
                }
            }

            _folderState.RootNode = virtualMasterNode;
            _folderState.isInitialized = true;

            _logger.LogInformation("Multi-folder scan completed.");
            return virtualMasterNode;
        }

        private List<FolderNode> GetFileSystemEntries(string path)
        {
            var nodes = new List<FolderNode>();

            try
            {
                var directories = Directory.GetDirectories(path);
                foreach(var dir in directories)
                {
                    var dirInfo = new DirectoryInfo(dir);
                    var node = new FolderNode
                    {
                        Name = dirInfo.Name,
                        FullPath = dir,
                        Size = 0,
                        isFile = false,
                        Children = GetFileSystemEntries(dir)
                    };
                    nodes.Add(node);
                }

                var files = Directory.GetFiles(path);
                foreach(var file in files)
                {
                    var fileInfo = new FileInfo(file);
                    var node = new FolderNode
                    {
                        Name = fileInfo.Name,
                        FullPath =  file,
                        isFile = true,
                        Size = fileInfo.Length,
                        Children = new List<FolderNode>()
                    };
                    nodes.Add(node);
                }
            }
            catch(UnauthorizedAccessException)
            {
                _logger.LogWarning($" Access denied to folder: {path}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error scanning Folder: {path}");
            }
            return nodes;
        }
    }

}