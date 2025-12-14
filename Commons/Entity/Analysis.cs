using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commons.Entity
{
    public class Analysis
    {
        public Guid Id {  get; set; }
        public Guid Task { get; set; }
        public string StudentName { get; set; }
        public int TaskId { get; set; }
        public DateTime AnalysisDate { get; set; }
        public string FileHash { get; set; }
        public bool IsPlagiarized { get; set; }
    }
}
