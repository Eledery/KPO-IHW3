using Microsoft.AspNetCore.Mvc;

namespace FileStoringService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileStoringController : ControllerBase
    {
        private AppDbContext _dbContext;
        private Commons.Factory.AssignmentFactory AssignmentFactory = new Commons.Factory.AssignmentFactory();
        private Commons.Factory.FileRequestDTOFactory RequestFactory = new Commons.Factory.FileRequestDTOFactory();
        private readonly HttpClient _client;
        private readonly IConfiguration _config;
        public FileStoringController(AppDbContext dbContext, HttpClient client, IConfiguration config)
        {
            _dbContext = dbContext;
            _client = client;
            _config = config;
        }
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(
            [FromForm] Commons.DTO.AssignmentDTO model
            )
        {
            if ((model.File == null) || (model.File.Length == 0))
            {
                return BadRequest("No file");
            }
            if (model.StudentName == "" || model.StudentName == null)
            {
                return BadRequest("No name");
            }
            var task = AssignmentFactory.CreateAssignment(model);
            await _dbContext.Assignments.AddAsync(task);
            await _dbContext.SaveChangesAsync();
            var request = RequestFactory.CreateRequestDTO(task.Id, task.StudentName, task.TaskId, task.FileHash);
            var response = await _client.PostAsync(_config["FAEndpoint"], request.ToForm());
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }
        [HttpGet("GetAssignment/{id}")]
        public async Task<IActionResult> GetAssignment(Guid id)
        {
            var task = await _dbContext.Assignments.FindAsync(id);
            if (task == null)
            {
                return NotFound();
            }
            return Ok(task);
        }
    }
}
