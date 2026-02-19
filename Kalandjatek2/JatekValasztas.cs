using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bunbarlang
{
    internal class JatekValasztas
    {
        private Data data;
        private Rulett rulett;
        private Nyerogep nyerogep;
        private Loverseny loverseny;

        public JatekValasztas(Data data)
        {
            this.data = data;
            this.rulett = new Rulett(data);
            this.nyerogep = new Nyerogep(data);
            this.loverseny = new Loverseny(data);
        }

        internal Data Data { get => data; set => data = value; }
        internal Rulett Rulett { get => rulett; }
        internal Nyerogep Nyerogep { get => nyerogep; }
        internal Loverseny Loverseny { get => loverseny; }

        public void JatekKivalasztasa()
        {
            string valasz = "";
            bool kilephet = false;
            data.JatekSorszama += 1;
            AnsiConsole.MarkupLine($"\n\n[yellow]--- {data.JatekSorszama}. JÁTÉK ----- [/]");
            Console.WriteLine("\nKérlek válassz játékot: Rulett[1], Nyerőgép[2], Fogadás[3], Kilépés[4] ");

            do
            {
                Console.Write("Válasz: ");
                valasz = Console.ReadLine();
                if (valasz == "1")
                {
                    rulett.RulettJatekInditasa();
                    kilephet = true;
                }
                else if (valasz == "2")
                {
                    nyerogep.NyerogepJatekInditasa();
                    kilephet = true;
                }
                else if (valasz == "3")
                {
                    loverseny.LoversenyJatekInditasa();
                    kilephet = true;
                }
                else if (valasz == "4")
                {
                    data.Exit = true;
                    kilephet = true;
                }
            } while (!kilephet);
        }
    }
}
