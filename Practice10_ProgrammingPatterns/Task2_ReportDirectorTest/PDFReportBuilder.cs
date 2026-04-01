using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2_ReportDirectorTest
{
    public class PDFReportBuilder : IReportBuilder
    {
        //Это объект, который мы постепенно «строим».
        //Каждый метод добавляет в него часть данных.
        private Report _report = new Report();

        public void BuildTitle()
        {
            _report.Title = "PDF Report Title";
        }

        public void BuildContent()
        {
            _report.Content = "PDF Report Content";
        }

        public void BuildFooter()
        {
            _report.Footer = "PDF Footer";
        }

        public Report GetReport()
        {
            return _report;
        }
    }
}
