using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commons.Factory
{
    public class AnalysisFactory
    {
        public Commons.Entity.Analysis CreateAnalysis(Commons.DTO.FileRequestDTO request)
        {
            return new Commons.Entity.Analysis
            {
                Id = Guid.NewGuid(),
                Task = request.Task,
                StudentName = request.StudentName,
                TaskId = request.TaskId,
                AnalysisDate = DateTime.UtcNow,
                FileHash = request.FileHash,
                IsPlagiarized = false
            };
        }
    }
}
