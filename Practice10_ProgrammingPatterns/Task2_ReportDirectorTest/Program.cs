
namespace Task2_ReportDirectorTest
{
    internal class Program
    {
        //Задание 2.2: Реализация паттерна "Строитель"
        //Каждая задача включает классы: продукт, интерфейс строителя,
        //конкретный строитель, директор(по необходимости).

        //11. Создание сложного отчета
        //Report(продукт).
        //IReportBuilder(интерфейс).
        //PDFReportBuilder, WordReportBuilder, ExcelReportBuilder
        //(строители).
        //ReportDirector управляет процессом.
        static void Main(string[] args)
        {
            var director = new ReportDirector();

            IReportBuilder builder = new PDFReportBuilder();
            Report pdf = director.Build(builder);

            Console.WriteLine("PDF отчёт:");
            Console.WriteLine(pdf);

            builder = new WordReportBuilder();
            Report word = director.Build(builder);
            //вызывает builder.BuildTitle()

            //вызывает builder.BuildContent()

            //вызывает builder.BuildFooter()

            //получает готовый объект Report

            //То есть директор управляет процессом, а строитель создаёт детали.
            Console.WriteLine("\nWord отчёт:");
            Console.WriteLine(word);

            builder = new ExcelReportBuilder();
            Report excel = director.Build(builder);

            Console.WriteLine("\nExcel отчёт:");
            Console.WriteLine(excel);
        }
    }
}
