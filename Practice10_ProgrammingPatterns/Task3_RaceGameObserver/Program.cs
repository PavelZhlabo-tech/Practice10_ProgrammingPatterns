using System;

namespace Task3_RaceGameObserver
{
    internal class Program
    {
        //Задание 3: Реализация паттерна "Наблюдатель" (Observer)
        //В каждой задаче должно быть минимум 3 класса:
        //Издатель(Subject) – хранит список подписчиков и уведомляет их об
        //изменениях.
        //Интерфейс подписчика (IObserver) – задает метод для получения
        //уведомлений.
        //Конкретные подписчики (ConcreteObserver) – реализуют логику
        //обработки уведомлений.

        //11. Гоночная игра с наблюдением за игроками
        //Классы:
        //RaceGame – издатель, следит за прогрессом гонки.
        //IPlayerObserver – интерфейс подписчика.
        //Spectator, RaceCommentator – подписчики, получают обновления о
        //гонке.
        //Как реализует  "Наблюдатель"

        //Комментаторы и зрители получают информацию о ходе гонки в реальном
        //времени.    

        static void Main(string[] args)
        {
            var game = new RaceGame();

            var spectator1 = new Spectator("Иван");
            var spectator2 = new Spectator("Екатерина");
            var spectator3 = new Spectator("Павел");

            var commentator = new RaceCommentator("Игорь Сергеев");
            //Здесь я подписываю объекты на получение уведомлений о гонке
            game.AddObserver(spectator1);  //Зритель 1 
            game.AddObserver(spectator2);  //Зритель 2
            game.AddObserver(commentator); //Комментатор

            //показывает что игрок 1 находится на 3 позиции
            game.PlayerProgress("Игрок 1", 3);
            ////показывает что игрок 2 находится на 1 позиции
            game.PlayerProgress("Игрок 2", 1);
            game.PlayerFinished("Игрок 2");

            Console.ReadLine();
        }
    }
}
