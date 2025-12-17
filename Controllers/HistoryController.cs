// using LogViewerApi.Data;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using System.Threading.Tasks;
// using HistoryApi.Models;


// namespace HistoryApi.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class HistoryController : ControllerBase
//     {
//         private readonly LogDbContext _context;

//         public HistoryController(LogDbContext context)
//         {
//             _context = context;
//         }

//         [HttpGet]
//         public async Task<IActionResult> GetHistory()
//         {
//             var history = await _context.HistoryLogs
//             .OrderByDescending(h=> h.VisitedAt).Take(50).ToListAsync();

//             return Ok(history);
//         }

//         [HttpPost]
//         public async Task<IActionResult> AddHistory([FromBody] LogHistory entry)
//         {
//             if(entry == null) return BadRequest("Entry is null");

//             if(string.IsNullOrEmpty(entry.FileName) || string.IsNullOrEmpty(entry.FilePath))
//             {
//                 return BadRequest("FileName or FilePath cant be empty");
//             }

//             try
//             {
//                 var lastEntry = await _context.HistoryLogs.OrderByDescending(h=> h.VisitedAt).FirstOrDefaultAsync();

//                 if(lastEntry != null && lastEntry.FilePath == entry.FilePath)
//                 {
//                     lastEntry.VisitedAt = DateTime.UtcNow;
//                 }
//                 else
//                 {
//                     entry.VisitedAt = DateTime.UtcNow;
//                     _context.HistoryLogs.Add(entry);
//                 }

//                 await _context.SaveChangesAsync();
//                 return Ok(entry);

//             } catch (Exception ex)
//             {
//                 Console.Write("DB Error", ex);
//                 return StatusCode(500, "DB save failed ");
//             }
//         }

//         [HttpDelete]
//         public async Task<IActionResult> DeleteHistory()
//         {
//             var all = _context.HistoryLogs;
//             _context.HistoryLogs.RemoveRange(all);

//             await _context.SaveChangesAsync();
//             return Ok();
//         }
//     }
// }