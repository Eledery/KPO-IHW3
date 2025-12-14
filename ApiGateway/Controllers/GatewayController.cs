using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers
{
    [ApiController]
    [Route("api")]
    public class GatewayController(HttpClient client, IConfiguration configuration) : ControllerBase
    {
        private readonly HttpClient _client = client;
        private readonly IConfiguration _config = configuration;

        [HttpPost("FileStoring/upload")]
        public async Task<IActionResult> Upload([FromForm] Commons.DTO.AssignmentDTO model)
        {
            var form = model.ToForm();
            var response = await _client.PostAsync($"{_config["FSEndpoint"]}/upload", form);
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpGet("FileStoring/GetAssignment/{id}")]
        public async Task<IActionResult> GetTask(Guid id)
        {
            var response = await _client.GetAsync($"{_config["FSEndpoint"]}/GetAssignment/{id}");
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpGet("FileAnalysis/ReportByWorkId/{taskId}")]
        public async Task<IActionResult> GetAllByTaskId(int taskId)
        {
            var response = await _client.GetAsync($"{_config["FAEndpoint"]}/ReportByWorkId/{taskId}");
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpGet("FileAnalysis/ReportById/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var response = await _client.GetAsync($"{_config["FAEndpoint"]}/ReportById/{id}");
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpGet("FileAnalysis/ReportByStudent/{studentName}")]
        public async Task<IActionResult> GetStudentReport(string studentName)
        {
            var response = await _client.GetAsync($"{_config["FAEndpoint"]}/ReportByStudent/{studentName}");
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }
    }
}
