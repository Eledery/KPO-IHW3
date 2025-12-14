using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;

namespace Commons.DTO
{
    public class AssignmentDTO
    {
        public IFormFile File { get; set; } = default!;
        public string StudentName { get; set; } = default!;
        public int TaskId { get; set; }

        public MultipartFormDataContent ToForm()
        {
            var form = new MultipartFormDataContent();
            var fileContent = new StreamContent(File.OpenReadStream());
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(File.ContentType);
            form.Add(fileContent, nameof(File), File.FileName);
            form.Add(new StringContent(StudentName), nameof(StudentName));
            form.Add(new StringContent(TaskId.ToString()), nameof(TaskId));
            return form;
        }
    }
}
