using Commons.DTO;
using Microsoft.AspNetCore.Mvc;

namespace FileAnalysisService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileAnalysisController : ControllerBase
    {
        private FADbContext _dbContext;
        private Commons.Factory.AnalysisFactory _factory = new Commons.Factory.AnalysisFactory();
        public FileAnalysisController(FADbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [HttpPost("analyze")]
        public IActionResult Analyze([FromForm] FileRequestDTO request)
        {
            var currentReport = _factory.CreateAnalysis(request);
            try
            {
                var reports = _dbContext.Analyzed.Where(item => item.FileHash == currentReport.FileHash).ToList();
                if (reports.Any())
                {
                    currentReport.IsPlagiarized = true;
                }
            }
            catch (Exception e)
            {
                return BadRequest();
            }
            _dbContext.Analyzed.Add(currentReport);
            _dbContext.SaveChanges();
            return Ok(currentReport);
        }
        [HttpGet("ReportByWorkId/{taskId}")]
        public IActionResult ReportByTask(int taskId)
        {
            var reports = _dbContext.Analyzed.Where(x => x.TaskId == taskId).ToList();
            if (!reports.Any())
            {
                return NotFound();
            }
            return Ok(reports);
        }
        [HttpGet("ReportById/{id}")]
        public IActionResult GetReport(Guid id)
        {
            var report = _dbContext.Analyzed.Find(id);
            if (report == null)
            {
                return NotFound();
            }
            return Ok(report);
        }
        [HttpGet("ReportByStudent/{studentName}")]
        public IActionResult GetStudentReport(string studentName)
        {
            var reports = _dbContext.Analyzed.Where(x => x.StudentName == studentName).ToList();
            if (!reports.Any())
            {
                return NotFound();
            }
            return Ok(reports);
        }
    }
}
