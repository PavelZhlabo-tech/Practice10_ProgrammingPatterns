using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_RaceGameObserver
{
    public class Spectator : IPlayerObserver
    {
        private string _name;

        public Spectator(string name)
        {
            _name = name;
        }

        public void Update(string message)
        {
            Console.WriteLine($"Зритель {_name}: получил обновление — {message}");
        }
    }
}
