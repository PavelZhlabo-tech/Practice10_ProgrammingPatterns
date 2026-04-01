using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3_RaceGameObserver
{
    public interface IPlayerObserver
    {
        void Update(string message);
    }
}
