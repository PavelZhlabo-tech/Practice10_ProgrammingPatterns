using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2_ReportDirectorTest
{
        public class WordReportBuilder : IReportBuilder
        {
            private Report _report = new Report();

            public void BuildTitle()
            {
                _report.Title = "Заголовок отчёта в Ворде";
            }

            public void BuildContent()
            {
                _report.Content = "Материал отчёта в Ворде";
            }

            public void BuildFooter()
            {
                _report.Footer = "Футер отчёта в Ворде";
            }

            public Report GetReport()
            {
                return _report;
            }
        }
}
