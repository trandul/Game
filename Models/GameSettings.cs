using Game.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game.Models
{
    //SRP
    public class GameSettings : IGameSettings
    {
        public int MinNumber { get; } = 1;
        public int MaxNumber { get; } = 100;
        public int MaxAttempts { get; } = 10;

        public GameSettings() { }

        public GameSettings(int min, int max, int attempts)
        {
            MinNumber = min;
            MaxNumber = max;
            MaxAttempts = attempts;
        }
    }
}
