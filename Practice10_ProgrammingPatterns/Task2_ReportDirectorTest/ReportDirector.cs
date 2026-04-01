using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2_ReportDirectorTest
{
        public class ReportDirector
        {
            public Report Build(IReportBuilder builder)
            {
                
                builder.BuildTitle();
                builder.BuildContent();
                builder.BuildFooter();
                //То есть он определяет:

                //что строить

                //в каком порядке

                //какие шаги обязательны

                //Строитель — это «повар»,
                //Директор — это «шеф, который говорит: сначала суп, потом салат, потом десерт».
                return builder.GetReport();
            }
            //данный метод позволяет менять строителя не меняя сам алгоритм 

            //директор делает код чище а так я могу вызвать сам метод, а так пришлось бы вручную всё писать бы
        }
}
