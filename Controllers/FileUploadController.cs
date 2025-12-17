// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using LogViewerApi.Models;
// using LogViewerApi.Services;
// using LogViewerApi.Data;


// namespace LogViewerApi.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class FileUploadController : ControllerBase
//     {
//         private readonly LogParserService _parserService;
//         private readonly LogDbContext _context;
//         private readonly string _tempPath;

//         public FileUploadController(LogParserService parserService, LogDbContext context)
//         {
//             _parserService = parserService;
//             _context = context;

//             _tempPath = Path.Combine(Directory.GetCurrentDirectory(), "TempUploads");
//             if(!Directory.Exists(_tempPath)) { Directory.CreateDirectory(_tempPath); }
//         }
//     }
// }