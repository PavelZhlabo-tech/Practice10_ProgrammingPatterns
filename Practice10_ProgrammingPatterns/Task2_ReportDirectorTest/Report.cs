using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2_ReportDirectorTest
{
    public class Report
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string Footer { get; set; }

        public override string ToString()
        {
            return $"=== {Title} ===\n{Content}\n---\n{Footer}";
        }
    }
}
