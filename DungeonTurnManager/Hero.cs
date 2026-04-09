using System;
using System.Collections.Generic;
using System.Text;

namespace DungeonTurnManager
{
    internal class Hero
    {
        public string Name { get; set; }
        public string Class { get; set; }
        public int Health { get; set; }

        public Hero(string name, string heroClass)
        {
            Name = name;
            Class = heroClass;
            Health = 100;
        }
    }
}
