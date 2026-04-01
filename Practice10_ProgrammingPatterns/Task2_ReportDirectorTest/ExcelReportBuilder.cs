using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2_ReportDirectorTest
{
        public class ExcelReportBuilder : IReportBuilder
        {
            private Report _report = new Report();

            public void BuildTitle()
            {
                _report.Title = "Данные по продажам за апрель";
            }

            public void BuildContent()
            {
                _report.Content = "Полный отчёт по продажам(общая информация, продажи по категориям, продажи по менеджерам)";
            }

            public void BuildFooter()
            {
                _report.Footer = "Отчёт сформирован автоматически командой аналитиков.";
            }

            public Report GetReport()
            {
                return _report;
            }
        }
}
