using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Pkms
{
    public class Team
    {
        public Pkmon[] party { get; set; } = new Pkmon[6];
        public int ivs { get; set; } = 31;
        public int evs { get; set; } = 0;
    }
}
