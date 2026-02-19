using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bunbarlang
{
    internal class Player
    {
        private int egyenleg;

        public Player()
        {
            this.egyenleg = 0;
        }

        public int Egyenleg { get => egyenleg; set => egyenleg = value; }
    }
}
