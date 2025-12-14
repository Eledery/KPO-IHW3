using Commons.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Commons.Factory
{
    public class AssignmentFactory
    {
        public Assignment CreateAssignment(Commons.DTO.AssignmentDTO received)
        {
            Guid id = Guid.NewGuid();
            var folder = Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "uploads"));
            var fileName = received.File.FileName;
            var filePath = Path.Combine(folder.FullName, fileName);
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                received.File.CopyTo(fs);
            }
            string hash;
            using (var md5 = MD5.Create())
            {
                using (var stream = System.IO.File.OpenRead(filePath))
                {
                    var tempHash = md5.ComputeHash(stream);
                    var sb = new StringBuilder();
                    foreach (byte bit in tempHash)
                    {
                        sb.Append(bit.ToString("x2"));
                    }
                    hash = sb.ToString();
                }
            }
            var assignment = new Commons.Entity.Assignment
            {
                Id = id,
                SubmissionName = fileName,
                StudentName = received.StudentName,
                TaskId = received.TaskId,
                FileHash = hash,
                FilePath = filePath,
                UploadTime = DateTime.UtcNow
            };
            return assignment;
        }
    }
}
