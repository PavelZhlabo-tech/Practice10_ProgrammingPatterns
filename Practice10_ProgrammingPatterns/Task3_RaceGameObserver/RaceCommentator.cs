using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_RaceGameObserver
{
    public class RaceCommentator : IPlayerObserver //Класс RaceCommentator реализует интерфейс IPlayerObserver. 
            //Интерфейс — это контракт, набор обязательных методов.
    {       //Класс, который реализует интерфейс, обязан реализовать все методы интерфейса:
        private string _name;

        //позволяет передать имя комментатора при вызове конструткора и созданиии объекта
        public RaceCommentator(string name)
        {
            _name = name;
        }

        public void Update(string message)
        {
            Console.WriteLine($"Комментатор {_name}: {message}");
        }
    }
}
