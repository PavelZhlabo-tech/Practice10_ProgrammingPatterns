namespace Task1_ModeControllerSingleton
{
    internal class Program
    {
        //Тема: «Паттерны проектирования»

        //Задание 1: Реализация паттерна Singleton
        //Условие: В каждой задаче необходимо создать один единственный
        //экземпляр класса, ограничив его создание через приватный конструктор и
        //предоставляя доступ через статический метод.

        //11. Контроллер режима работы программы(ModeController)
        //Реализовать ModeController, который управляет режимами работы(например,
        //"обычный", "отладочный").
        //Метод SetMode(string mode): устанавливает режим.
        //Метод GetMode(): получает текущий режим.
        //Режим должен управляться одним объектом.
        static void Main(string[] args)
        {
            var controller = ModeController.Instance;

            controller.SetMode("отладочный");

            Console.WriteLine("Текущий режим: " + controller.GetMode());
        }
    }
}
