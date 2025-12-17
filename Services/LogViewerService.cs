using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FolderApi.Models;
using LogViewerApi.Models;

namespace LogViewerApi.Services
{
    public interface ILogParsingService
    {
        IAsyncEnumerable<LogEntry> ParseLogStreamAsync(Stream fileStream, CancellationToken cancellationToken, int skip, int take);
    }

    public class LogParserService : ILogParsingService
    {
        private const int MaxLogSizeChars = 5 * 1024 * 1024;
        
        private static readonly Regex HeaderRegex = new Regex(
            @"^\uFEFF?(\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2},\d{3}) \[(\d+|\s*|[^\]]+)\]\s+(INFO|WARN|ERROR|DEBUG|FATAL)\s+(\S+)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex StackTraceStartRegex = new Regex(
            @"^\s*at\s+|^\s*[\w\.]*Exception:|^\s*Stack Trace:", 
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public async IAsyncEnumerable<LogEntry> ParseLogStreamAsync(
            Stream fileStream, 
            [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken,
            int skip = 0,
            int take = 50)
        {
            using var reader = new StreamReader(fileStream, Encoding.UTF8, true, 65536);
            
            LogEntry? currentLog = null;
            int lineIdCounter = 1;
            
            int logsFoundCount = 0; 
            int logsYieldedCount = 0; 

            var detailsBuffer = new StringBuilder();
            var stackTraceBuffer = new StringBuilder();

            bool foundStackTrace = false; 

            string? line;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                if(cancellationToken.IsCancellationRequested) yield break;

                var match = HeaderRegex.Match(line);

                // --- NEW LOG HEADER ---
                if (match.Success)
                {
                    if (currentLog != null)
                    {
                        if (logsFoundCount > skip) 
                        {
                            FinalizeLogEntry(currentLog, detailsBuffer, stackTraceBuffer);
                            yield return currentLog;
                            logsYieldedCount++;
                        }
                        if (logsYieldedCount >= take) yield break;
                    }

                    logsFoundCount++;
                    detailsBuffer.Clear();
                    stackTraceBuffer.Clear();
                    
                    foundStackTrace = false;

                    currentLog = new LogEntry
                    {
                        UploadId = "LiveView",
                        OriginalLineId = lineIdCounter++,
                        Timestamp = match.Groups[1].Value,
                        Thread = match.Groups[2].Value.Trim(),
                        Level = match.Groups[3].Value,
                        Logger = match.Groups[4].Value,
                        MetaData = "{}" 
                    };

                    string summary = line.Substring(match.Length).Trim();
                    if (!string.IsNullOrEmpty(summary))
                    {
                        currentLog.Summary = summary;
                        detailsBuffer.AppendLine(summary);
                    }
                    
                    continue;
                }

                // --- CONTINUATION LINES ---
                if (currentLog != null)
                {
                    if (logsFoundCount <= skip) continue;

                    if (detailsBuffer.Length > MaxLogSizeChars)
                    {
                        if (!detailsBuffer.ToString().EndsWith("[TRUNCATED]")) detailsBuffer.AppendLine("--- [TRUNCATED] ---");
                        continue; 
                    }

                    string trimmedLine = line.Trim();
                    if (!string.IsNullOrEmpty(trimmedLine))
                    {
                        if (string.IsNullOrEmpty(currentLog.Summary)) 
                        {
                            currentLog.Summary = trimmedLine;
                        }

                        if (foundStackTrace)
                        {
                            stackTraceBuffer.AppendLine(line);
                        }
                        else
                        {
                            // If we haven't found it yet, check if THIS line starts it
                            if (StackTraceStartRegex.IsMatch(line))
                            {
                                foundStackTrace = true; // Flip the switch
                                stackTraceBuffer.AppendLine(line);
                            }
                            else
                            {
                                // Otherwise, it's just details (XML, text, etc.)
                                detailsBuffer.AppendLine(line);
                            }
                        }
                    }
                }
            }

            if (currentLog != null && logsFoundCount > skip && logsYieldedCount < take)
            {
                FinalizeLogEntry(currentLog, detailsBuffer, stackTraceBuffer);
                yield return currentLog;
            }
        }

        private void FinalizeLogEntry(LogEntry log, StringBuilder detailsBuf, StringBuilder stackBuf)
        {
            log.Details = detailsBuf.ToString().Trim();
            log.StackTrace = stackBuf.ToString().Trim();
            
            if (string.IsNullOrEmpty(log.Summary)) 
            {
                if (!string.IsNullOrEmpty(log.Details))
                {
                    var idx = log.Details.IndexOf('\n');
                    log.Summary = idx > -1 ? log.Details.Substring(0, idx) : log.Details;
                }
                else if (!string.IsNullOrEmpty(log.StackTrace))
                {
                    var idx = log.StackTrace.IndexOf('\n');
                    log.Summary = idx > -1 ? log.StackTrace.Substring(0, idx) : log.StackTrace;
                }
            }
        }
    }
}