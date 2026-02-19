using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Bunbarlang
{
    internal class Rulett
    {
        private Data data;

        public Rulett(Data data)
        {
            this.data = data;
        }

        internal Data Data { get => data; set => data = value; }

        public void RulettJatekInditasa()
        {
            string rulettTabla = @"
                    +----+----+----+----+----+----+----+----+----+----+----+----+----+-------+
                    |[white on #006000]    [/]|[white on #b9312f]  3 [/]|  6 |[white on #b9312f]  9 [/]|[white on #b9312f] 12 [/]| 15 |[white on #b9312f] 18 [/]|[white on #b9312f] 21 [/]| 24 |[white on #b9312f] 27 [/]|[white on #b9312f] 30 [/]| 33 |[white on #b9312f] 36 [/]|  1st  |
                    |[white on #006000]    [/]+----+----+----+----+----+----+----+----+----+----+----+----+-------+
                    |[white on #006000]  0 [/]|  2 |[white on #b9312f]  5 [/]|  8 | 11 |[white on #b9312f] 14 [/]| 17 | 20 |[white on #b9312f] 23 [/]| 26 | 29 |[white on #b9312f] 32 [/]| 35 |  2nd  |
                    |[white on #006000]    [/]+----+----+----+----+----+----+----+----+----+----+----+----+-------+
                    |[white on #006000]    [/]|[white on #b9312f]  1 [/]|  4 |[white on #b9312f]  7 [/]| 10 | 13 |[white on #b9312f] 16 [/]|[white on #b9312f] 19 [/]| 22 |[white on #b9312f] 25 [/]| 28 | 31 |[white on #b9312f] 34 [/]|  3rd  |
                    +----+----+----+----+----+----+----+----+----+----+----+----+----+-------+
                         |        1-12       |       13-24       |       25-36       |
                         +---------+---------+---------+---------+---------+---------+
                         |   1-18  |   Even  |[white on #b9312f]   Red   [/]|  Black  |   Odd   |  19-36  |
                         +---------+---------+---------+---------+---------+---------+
                ";
            Console.WriteLine(@"
                                ____________________________________________________
                              /       ___   _   _   _      ___   _____   _____       \
                            /        | _ \ | | | | | |    | __| |_   _| |_   _|        \
    <><><><><><><><><><>   |         |   / | |_| | | |__  | _|    | |     | |           |   <><><><><><><><><><>
                            \        |_|_\  \___/  |____| |___|   |_|     |_|          /
                              \ ____________________________________________________ /");
            AnsiConsole.MarkupLine(rulettTabla);
            int regiEgyenleg = data.Player.Egyenleg;
            List<int> red = new List<int> { 1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36 };
            List<int> black = new List<int> { 2, 4, 6, 8, 10, 11, 13, 15, 17, 20, 22, 24, 26, 28, 29, 31, 33, 35 };
            List<int> fogadas = new List<int>();
            List<List<int>> fogadasok = new List<List<int>>();

            int tet;
            int szorzo = 1;
            bool kilephet = false;

            while (!kilephet)
            {
                AnsiConsole.MarkupLine($"\nEgyenleg: [green]{data.Player.Egyenleg} Ft[/]");
                Console.Write("Add meg a tétet: ");
                string input = Console.ReadLine();
                bool csakSzamTetInput = input.All(char.IsDigit);

                if (csakSzamTetInput && input.Length > 0)
                {
                    tet = Convert.ToInt32(input);
                    if (tet == 0)
                    {
                        Console.WriteLine();
                        kilephet = true;
                    }
                    // Fogadás megadása
                    else if (tet <= data.Player.Egyenleg)
                    {
                        data.Player.Egyenleg -= tet;
                        bool kilephetFogadas = false;




                        while (!kilephetFogadas)
                        {
                            fogadas = new List<int>();
                            Console.Write("Mire akarsz fogadni? ");
                            int inputUtasitasHossz = Console.CursorLeft;
                            string inputFogadas = Console.ReadLine();
                            Console.SetCursorPosition(inputUtasitasHossz + inputFogadas.Length, Console.CursorTop - 1);
                            bool csakSzam = inputFogadas.All(char.IsDigit);
                            bool csakBetu = inputFogadas.All(char.IsLetter);
                            bool vanBenneSzam = inputFogadas.Any(char.IsDigit);
                            bool vanBenneBetu = inputFogadas.Any(char.IsLetter);
                            bool vanBenneKotojel = inputFogadas.Contains("-");

                            if (csakSzam && inputFogadas.Length > 0)
                            {
                                int fogadottSzam = Convert.ToInt32(inputFogadas);
                                if (fogadottSzam >= 0 && fogadottSzam <= 36)
                                {
                                    szorzo = 36;
                                    Console.WriteLine($" ({szorzo}x)");
                                    fogadas.AddRange(new List<int> { fogadottSzam, szorzo, tet });
                                    fogadasok.Add(fogadas);
                                    kilephetFogadas = true;
                                }
                            }

                            else if (csakBetu)
                            {
                                List<int> fogadottSzamok = new List<int>();
                                if (inputFogadas.ToLower() == "red")
                                {
                                    fogadottSzamok.AddRange(red);
                                }
                                else if (inputFogadas.ToLower() == "black")
                                {
                                    fogadottSzamok.AddRange(black);
                                }
                                else if (inputFogadas.ToLower() == "even")
                                {
                                    for (int i = 2; i < 37; i += 2)
                                    {
                                        fogadottSzamok.Add(i);
                                    }
                                }
                                else if (inputFogadas.ToLower() == "odd")
                                {
                                    for (int i = 1; i < 36; i += 2)
                                    {
                                        fogadottSzamok.Add(i);
                                    }
                                }
                                if (fogadottSzamok.Count > 0)
                                {
                                    szorzo = 2;
                                    Console.WriteLine($" ({szorzo}x)");
                                    fogadas.AddRange(fogadottSzamok);
                                    fogadas.Add(szorzo);
                                    fogadas.Add(tet);
                                    fogadasok.Add(fogadas);
                                    kilephetFogadas = true;
                                }
                            }

                            else if (vanBenneSzam && vanBenneBetu)
                            {
                                List<int> fogadottSzamok = new List<int>();
                                if (inputFogadas.ToLower() == "1st")
                                {
                                    for (int i = 3; i <= 36; i += 3)
                                    {
                                        fogadottSzamok.Add(i);
                                    }
                                }
                                else if (inputFogadas.ToLower() == "2nd")
                                {
                                    for (int i = 2; i <= 36; i += 3)
                                    {
                                        fogadottSzamok.Add(i);
                                    }
                                }
                                else if (inputFogadas.ToLower() == "3rd")
                                {
                                    for (int i = 1; i <= 36; i += 3)
                                    {
                                        fogadottSzamok.Add(i);
                                    }
                                }
                                if (fogadottSzamok.Count > 0)
                                {
                                    szorzo = 3;
                                    Console.WriteLine($" ({szorzo}x)");
                                    fogadas.AddRange(fogadottSzamok);
                                    fogadas.Add(szorzo);
                                    fogadas.Add(tet);
                                    fogadasok.Add(fogadas);
                                    kilephetFogadas = true;
                                }
                            }

                            else if (vanBenneSzam && vanBenneKotojel)
                            {
                                List<int> fogadottSzamok = new List<int>();
                                if (inputFogadas == "1-12")
                                {
                                    szorzo = 3;
                                    Console.WriteLine($" ({szorzo}x)");
                                    for (int i = 1; i <= 12; i++)
                                    {
                                        fogadottSzamok.Add(i);
                                    }
                                }
                                else if (inputFogadas == "13-24")
                                {
                                    szorzo = 3;
                                    Console.WriteLine($" ({szorzo}x)");
                                    for (int i = 13; i <= 24; i++)
                                    {
                                        fogadottSzamok.Add(i);
                                    }
                                }
                                else if (inputFogadas == "25-36")
                                {
                                    szorzo = 3;
                                    Console.WriteLine($" ({szorzo}x)");
                                    for (int i = 25; i <= 36; i++)
                                    {
                                        fogadottSzamok.Add(i);
                                    }
                                }
                                else if (inputFogadas == "1-18")
                                {
                                    szorzo = 2;
                                    Console.WriteLine($" ({szorzo}x Low)");
                                    for (int i = 1; i <= 18; i++)
                                    {
                                        fogadottSzamok.Add(i);
                                    }
                                }
                                else if (inputFogadas == "19-36")
                                {
                                    szorzo = 2;
                                    Console.WriteLine($" ({szorzo}x High)");
                                    for (int i = 19; i <= 36; i++)
                                    {
                                        fogadottSzamok.Add(i);
                                    }
                                }
                                else
                                {
                                    string[] felosztas = inputFogadas.Split('-');
                                    if (felosztas.Length == 2
                                        && felosztas[0].All(char.IsDigit)
                                        && felosztas[1].All(char.IsDigit))
                                    {
                                        int start = Convert.ToInt32(felosztas[0]);
                                        int end = Convert.ToInt32(felosztas[1]);
                                        if (start > 0 && start < 36 && end > 1 && end <= 36 && start < end)
                                        {
                                            if (end - start == 1 || end - start == 3)
                                            {
                                                szorzo = 18;
                                                Console.WriteLine($" ({szorzo}x Split)");
                                                fogadottSzamok.AddRange(new List<int> { start, end });
                                            }
                                            else if (end - start == 2 && end % 3 == 0)
                                            {
                                                szorzo = 12;
                                                Console.WriteLine($" ({szorzo}x Street)");
                                                fogadottSzamok.AddRange(new List<int> { start, start + 1, end });

                                            }
                                            else if (end - start == 4 && start % 3 != 0)
                                            {
                                                szorzo = 9;
                                                Console.WriteLine($" ({szorzo}x Corner)");
                                                fogadottSzamok.AddRange(new List<int> { start, start + 1, end - 1, end });
                                            }
                                            else if (end - start == 5 && end % 3 == 0)
                                            {
                                                szorzo = 6;
                                                Console.WriteLine($" ({szorzo}x Line)");
                                                for (int i = start; i <= end; i++)
                                                {
                                                    fogadottSzamok.Add(i);
                                                }
                                            }
                                        }
                                    }
                                }



                                if (fogadottSzamok.Count > 0)
                                {
                                    fogadas.AddRange(fogadottSzamok);
                                    fogadas.Add(szorzo);
                                    fogadas.Add(tet);
                                    fogadasok.Add(fogadas);
                                    kilephetFogadas = true;
                                }
                            }
                            Console.WriteLine();
                        }
                    }
                }
            }

            Random random = new Random();

            int nyeroszam = 0;
            for (int i = 0; i < 16; i++)
            {
                int randomSzam = random.Next(0, 36);
                string szokoz = new string(' ', (i % 5) * 2);
                nyeroszam = randomSzam;
                Console.Write("\r                                                           ");
                Console.Write($"\rPörög a rulettkerék... {szokoz}{nyeroszam}");
                Thread.Sleep(150 + i * 20);
            }
            Console.Write("\r                                                           ");
            Console.WriteLine($"\rA nyerőszám a(z) {nyeroszam}");

            foreach (var i in fogadasok)
            {
                int limit = Math.Max(0, i.Count - 2);
                for (int j = 0; j < limit; j++)
                {
                    if (nyeroszam == i[j])
                    {
                        data.Player.Egyenleg += i[^1] * i[^2];
                    }
                }

            }

            data.GameTimeline.Add(new GameTimeline("Rulett", data.Player.Egyenleg - regiEgyenleg));

            if (regiEgyenleg < data.Player.Egyenleg)
            {
                AnsiConsole.MarkupLine($"\n[green]NYERTÉL[/]");
                AnsiConsole.MarkupLine($"Egyenleg: [green]{data.Player.Egyenleg} Ft[/] ([green]+{data.Player.Egyenleg - regiEgyenleg} Ft[/])");
            }
            else if (regiEgyenleg > data.Player.Egyenleg && data.Player.Egyenleg != 0)
            {
                AnsiConsole.MarkupLine($"\n[red]VESZTETTÉL[/]");
                AnsiConsole.MarkupLine($"Egyenleg: [green]{data.Player.Egyenleg} Ft[/] ([red]{data.Player.Egyenleg - regiEgyenleg} Ft[/])");
            }
            else if (data.Player.Egyenleg == 0)
            {
                AnsiConsole.MarkupLine($"\n[red]VESZTETTÉL[/]");
                AnsiConsole.MarkupLine($"Egyenleg: [red]{data.Player.Egyenleg} Ft[/] ([red]{data.Player.Egyenleg - regiEgyenleg} Ft[/])");

            }
            else
            {
                AnsiConsole.MarkupLine($"\n[green]NULLSZALDÓ[/]");
                AnsiConsole.MarkupLine($"Egyenleg: [green]{data.Player.Egyenleg} Ft[/] ([green]+{data.Player.Egyenleg - regiEgyenleg} Ft[/])");

            }
        }
    }
}
