using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bunbarlang
{
    internal class Nyerogep
    {
        private Data data;
        public Nyerogep(Data data)
        {
            this.data = data;
        }
        internal Data Data { get => data; set => data = value; }

        public void NyerogepJatekInditasa()
        {
            static void NyerogepKirajzolasa(string s1, string s2, string s3, string szin1 = "white", string szin2 = "white", string szin3 = "white")
            {
                AnsiConsole.MarkupLine($@"
                                            ___________________________ 
                                           |   _____   _____   _____   | __
                                           || |     | |     | |     | ||(__)
                                           || |  [{szin1}]{s1}[/]  | |  [{szin2}]{s2}[/]  | |  [{szin3}]{s3}[/]  | || ||
                                           || |_____| |_____| |_____| || ||
                                           |                           | ||
                                           | ===== FÉLKARÚ RABLÓ ===== |_//
                                           |  /_____________________\  |_/
                                           |   |                   |   |
                                          _|    \_________________/    |_
                                         (_______________________________)");
                Console.WriteLine("\n");
            }



            Console.WriteLine(@"
                                _____________________________________________________
                              /   _  _  __   __  ___   ___   __ __   ___    __  ___   \
                            /    | \| | \ \ / / | __| | _ \ /_//_/  / __|  /_/ | _ \    \
    <><><><><><><><><><>   |     | .` |  \ V /  | _|  |   / / __ \ | (_ | | -< |  _/     |   <><><><><><><><><><>
                            \    |_|\_|   |_|   |___| |_|_\ \____/  \___| |__< |_|      /
                              \ _____________________________________________________ /");
            int nyerogepPozicio = Console.CursorTop;
            NyerogepKirajzolasa(" ", " ", " ");
            List<string> szinek = new List<string> { "yellow", "green", "red", "blue" };
            int regiEgyenleg = data.Player.Egyenleg;
            Random r = new Random();
            int tet = 0;
            bool tovabbMehet = false;
            do
            {
                AnsiConsole.MarkupLine($"\nEgyenleg: [green]{data.Player.Egyenleg} Ft[/]");
                Console.Write("Hány forintot szeretnél feltenni a félkarú rablóra?: ");
                string input = Console.ReadLine();
                bool csakSzamTetInput = input.All(char.IsDigit);
                if (csakSzamTetInput && input.Length > 0)
                {
                    tet = Convert.ToInt32(input);
                    if (tet <= data.Player.Egyenleg)
                    {
                        data.Player.Egyenleg -= tet;
                        tovabbMehet = true;
                    }
                }

            } while (!tovabbMehet);


            for (int i = 0; i < 10; i++)
            {
                Console.SetCursorPosition(0, nyerogepPozicio);
                NyerogepKirajzolasa(
                    r.Next(0, 10).ToString(),
                    r.Next(0, 10).ToString(),
                    r.Next(0, 10).ToString(),
                    szinek[r.Next(szinek.Count)],
                    szinek[r.Next(szinek.Count)],
                    szinek[r.Next(szinek.Count)]
                );
                Thread.Sleep(100 + i % 10 * 30);
            }

            int szam1 = r.Next(0, 9);
            int szam2 = r.Next(0, 9);
            int szam3 = r.Next(0, 9);

            Console.SetCursorPosition(0, nyerogepPozicio);
            NyerogepKirajzolasa(szam1.ToString(), szam2.ToString(), szam3.ToString());

            if (szam1 == 7 && szam2 == 7 && szam3 == 7)
            {
                data.Player.Egyenleg += tet * 50;
                Console.WriteLine("\n\nJACKPOT (50x)");
            }
            else if (szam1 == szam2 && szam1 == szam3)
            {
                data.Player.Egyenleg += tet * 10;
                Console.WriteLine("\n\nGratulálok, ugyanaz a szám volt minden helyen (10x)");
            }
            else if (szam1 == szam2 - 1 && szam2 == szam3 - 1)
            {
                data.Player.Egyenleg += tet * 5;
                Console.WriteLine("\n\nEgymást követő számok (5x)");
            }
            else if (szam1 == szam2 || szam1 == szam3 || szam2 == szam3)
            {
                data.Player.Egyenleg += tet * 3;
                Console.WriteLine("\n\nKét szám egyenlő egymással (3x)");
            }
            else if (szam1 % 2 == 0 && szam2 % 2 == 0 && szam3 % 2 == 0)
            {
                data.Player.Egyenleg += tet * 2;
                Console.WriteLine("\n\nMinden szám páros (2x)");
            }
            else if (szam1 % 2 != 0 && szam2 % 2 != 0 && szam3 % 2 != 0)
            {
                data.Player.Egyenleg += tet * 2;
                Console.WriteLine("\n\nMinden szám páratlan (2x)");
            }

            data.GameTimeline.Add(new GameTimeline("Nyerőgép", data.Player.Egyenleg - regiEgyenleg));

            if (regiEgyenleg < data.Player.Egyenleg)
            {
                AnsiConsole.MarkupLine($"[green]\nNYERTÉL[/]");
                AnsiConsole.MarkupLine($"Egyenleg: [green]{data.Player.Egyenleg} Ft[/] ([green]+{data.Player.Egyenleg - regiEgyenleg} Ft[/])");
            }
            else if (regiEgyenleg > data.Player.Egyenleg && data.Player.Egyenleg != 0)
            {
                AnsiConsole.MarkupLine($"\n\n[red]VESZTETTÉL[/]");
                AnsiConsole.MarkupLine($"Egyenleg: [green]{data.Player.Egyenleg} Ft[/] ([red]{data.Player.Egyenleg - regiEgyenleg} Ft[/])");
            }
            else if (data.Player.Egyenleg == 0)
            {
                AnsiConsole.MarkupLine($"\n\n[red]VESZTETTÉL[/]");
                AnsiConsole.MarkupLine($"Egyenleg: [red]{data.Player.Egyenleg} Ft[/] ([red]{data.Player.Egyenleg - regiEgyenleg} Ft[/])");

            }
            else
            {
                AnsiConsole.MarkupLine($"\n\n[green]NULLSZALDÓ[/]");
                AnsiConsole.MarkupLine($"Egyenleg: [green]{data.Player.Egyenleg} Ft[/] ([green]+{data.Player.Egyenleg - regiEgyenleg} Ft[/])");

            }
        }
    }
}
