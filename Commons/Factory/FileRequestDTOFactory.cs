using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commons.Factory
{
    public class FileRequestDTOFactory
    {
        public Commons.DTO.FileRequestDTO CreateRequestDTO(Guid task, string name, int taskId, string fileHash)
        {
            return new Commons.DTO.FileRequestDTO
            {
                Task = task,
                StudentName = name,
                TaskId = taskId,
                FileHash = fileHash
            };
        }
    }
}
