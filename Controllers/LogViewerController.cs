// // using System;
// // using System.Collections.Generic;
// // using System.IO;
// // using System.Threading.Tasks;
// // using LogViewerApi.Services;
// // using LogViewerApi.Models;
// // using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using LogViewerApi.Data;
// using Microsoft.EntityFrameworkCore;

// namespace LogViewerApi.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class LogsController : ControllerBase
//     {
//         private readonly LogDbContext _context;

//         public LogsController(LogDbContext context)
//         {
//             _context = context;
//         }

//         [HttpGet("{uploadId}")]
//         public async Task<IActionResult> GetLogs(
//             string uploadId,
//             [FromQuery] int page = 1,
//             [FromQuery] int pageSize = 50,
//             [FromQuery] string? level = null,
//             [FromQuery] string? search = null
//         )
//         {
//             if (string.IsNullOrEmpty(uploadId))
//             {
//                 return BadRequest("Upload ID is required");
//             }

//             var query = _context.Logs.AsNoTracking().Where(i=> i.UploadId == uploadId); //no trackig sirf readonly ki waja say use kiya hai to make fast

//             if (!string.IsNullOrEmpty(level))
//             {
//                 query = query.Where(i=> i.Level == level);
//             }

//             if (!string.IsNullOrEmpty(search))
//             {
//                 string lowerSearch = search.ToLower();
//                 query = query.Where(i=> 
//                     i.Summary.ToLower().Contains(lowerSearch) ||
//                     i.Details.ToLower().Contains(lowerSearch) ||
//                     i.RequestPayload.ToLower().Contains(lowerSearch) ||
//                     i.ResponsePayload.ToLower().Contains(lowerSearch)
//                 );
//             }

//             var totalRecords = await query.CountAsync();

//             var logs = await query
//                 .OrderBy(i=> i.OriginalLineId)
//                 .Skip((page - 1)* pageSize)
//                 .Take(pageSize)
//                 .ToListAsync();


//                 return Ok(new
//                 {
//                     totalRecords = totalRecords,
//                     Page = page,
//                     PageSize = pageSize,
//                     Data = logs,
//                     TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
//                 });
//         }


//         [HttpGet("{uploadId}/levels")]
//         public async Task<IActionResult> GetLevels(string uploadId)
//         {
//             if(string.IsNullOrEmpty(uploadId)){ return BadRequest("Upload Id is required");}

//             var levels = _context.Logs.AsNoTracking()
//                 .Where(i=> i.UploadId == uploadId)
//                 .Select(i=> i.Level)
//                 .Distinct()
//                 .ToListAsync();

//             return Ok(levels);
//         }

//         [HttpDelete("{uploadId}")]

//         public async Task<IActionResult> DeleteLogs(string uploadId)
//         {
//             if(!string.IsNullOrEmpty(uploadId)) { return BadRequest("Upload ID is required");}

//             var deleteLogs = _context.Logs.Where(i=> i.UploadId == uploadId);
//             _context.RemoveRange(deleteLogs);

//             await _context.SaveChangesAsync();

//             return Ok(new { Message = $"Deleted logs for session: {uploadId}" });
//         }
//     }
// }