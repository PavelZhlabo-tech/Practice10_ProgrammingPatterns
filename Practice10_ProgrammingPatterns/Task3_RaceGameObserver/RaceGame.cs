using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_RaceGameObserver
{
    public class RaceGame
    {
        private List<IPlayerObserver> _observers = new List<IPlayerObserver>();

        //Этот метод добавляет подписчика в список наблюдателей
        public void AddObserver(IPlayerObserver observer)
        {
            _observers.Add(observer);
        }
        //Этот метод удаляет подписчика из списка наблюдателей
        public void RemoveObserver(IPlayerObserver observer)
        {
            _observers.Remove(observer);
        }
        //Отправляет сообщение всем подписчикам, которые наблюдают за гонкой.
        private void Notify(string message)
        {
            foreach (var observer in _observers)
            {
                observer.Update(message);
            }
        }
        
        // Данный метод показывает каждого игрока на позиции
        public void PlayerProgress(string playerName, int position)
        {
            Notify($"Игрок {playerName} сейчас на позиции {position}");
        }

        //Этот метод показывает игроков, которые финишировали
        public void PlayerFinished(string playerName)
        {
            Notify($"Игрок {playerName} финишировал!");
        }
    }
}
