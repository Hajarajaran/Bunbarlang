using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bunbarlang
{
    internal class Data
    {
        private int jatekSorszama;
        private Player player;
        private List<GameTimeline> gameTimeline;
        private bool exit;

        public Data(Player player)
        {
            this.jatekSorszama = 0;
            this.player = player;
            this.gameTimeline = new List<GameTimeline>();
            this.exit = false;

        }

        public int JatekSorszama { get => jatekSorszama; set => jatekSorszama = value; }
        public Player Player { get => player; set => player = value; }
        internal List<GameTimeline> GameTimeline { get => gameTimeline; set => gameTimeline = value; }
        public bool Exit { get => exit; set => exit = value; }
    }
}
