namespace Commons.Entity
{
    public class Assignment
    {
        public Guid Id { get; set; }
        public string SubmissionName { get; set; }
        public string StudentName { get; set; }
        public int TaskId { get; set; }
        public string FilePath { get; set; }
        public string FileHash { get; set; }
        //public bool IsPlagiarized { get; set; }
        public DateTime UploadTime { get; set; }
    }
}
