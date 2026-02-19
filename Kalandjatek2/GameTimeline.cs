using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bunbarlang
{
    internal class GameTimeline
    {
        private string jatekNeve;
        private int nyereseg;
        private DateTime dateTime;

        public GameTimeline(string jatekNeve, int nyereseg)
        {
            this.jatekNeve = jatekNeve;
            this.nyereseg = nyereseg;
            this.dateTime = DateTime.Now;
        }

        public string JatekNeve { get => jatekNeve; set => jatekNeve = value; }
        public int Nyereseg { get => nyereseg; set => nyereseg = value; }
        public DateTime DateTime { get => dateTime; set => dateTime = value; }
    }
}
