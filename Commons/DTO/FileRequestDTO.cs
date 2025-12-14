namespace Commons.DTO
{
    public class FileRequestDTO
    {
        public Guid Task { get; set; }
        public string StudentName { get; set; } = default!;
        public int TaskId { get; set; }
        public string FileHash { get; set; } = default!;
        public MultipartFormDataContent ToForm()
        {
            var form = new MultipartFormDataContent();
            form.Add(new StringContent(Task.ToString()), nameof(Task));
            form.Add(new StringContent(StudentName), nameof(StudentName));
            form.Add(new StringContent(TaskId.ToString()), nameof(TaskId));
            form.Add(new StringContent(FileHash), nameof(FileHash));
            return form;
        }
    }
}
