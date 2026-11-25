using System;
using System.Collections.Generic;

namespace BasicShowdownSim
{
    public class Move
    {
        public string Name { get; set; }
        public int Power { get; set; }
        public int Accuracy { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public int Priority { get; set; }

        public Move(string name, int power, int accuracy = 100)
        {
            Name = name;
            Power = power;
            Accuracy = accuracy;
        }
    }

}