using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bunbarlang
{
    internal class Loverseny
    {
        private Data data;
        public Loverseny(Data data)
        {
            this.data = data;
        }
        internal Data Data { get => data; set => data = value; }
        public void LoversenyJatekInditasa()
        {
            Random r = new Random();
            int regiEgyenleg = data.Player.Egyenleg;
            List<string> loNevek = new List<string> { "Villámhágó", "Fénycsóva", "Éjvadász", "Felhőszilánk", "Aranypatkó", "Holdfutár", "Tűzlépő", "Kékörvény", "Hajnalsuhogás" };
            double alacsony() => Math.Round(r.NextDouble() * (2.0 - 1.2) + 1.2, 2);
            double kozepes() => Math.Round(r.NextDouble() * (4.0 - 2.1) + 2.1, 2);
            double magas() => Math.Round(r.NextDouble() * (8.0 - 4.1) + 4.1, 2);
            List<double> loSzorzok = new List<double> { };
            List<List<object>> loAdatok = new List<List<object>>();
            List<object> fogadas = new List<object>();
            List<List<object>> fogadasok = new List<List<object>>();
            loSzorzok.Add(alacsony());
            loSzorzok.Add(kozepes());
            loSzorzok.Add(kozepes());
            loSzorzok.Add(magas());
            loSzorzok.Add(magas());
            List<double> sulyok = new List<double>();
            double sulyokOsszeg = 0;
            for (int i = 0; i < 5; i++)
            {
                int loIndex = r.Next(loNevek.Count - 1);
                loAdatok.Add(new List<object> { i + 1, loNevek[loIndex], loSzorzok[i], 1 / loSzorzok[i] });
                loNevek.RemoveAt(loIndex);
                sulyokOsszeg += 1 / loSzorzok[i];
            }



            int tet = 0;
            int valasztottLo = 0;
            bool nyert = false;
            bool kilephet = false;
            Console.WriteLine(@"
                                ____________________________________________________
                              /    ___    ___     ___     _     ___      __   ___    \
                            /     | __|  / _ \   / __|   /_\   |   \    /_/  / __|     \
    <><><><><><><><><><>   |      | _|  | (_) | | (_ |  / _ \  | |) |  /--\  \__ \      |   <><><><><><><><><><>
                            \     |_|    \___/   \___| /_/ \_\ |___/  /_/\_\ |___/     /
                              \ ____________________________________________________ /");

            AnsiConsole.MarkupLine($@"
                                      __________________________________________ 
                                     │ +-----------------------------+--------+ │
                                     │ | Ló sorszáma, neve           | Szorzó | │
                                     │ +-----------------------------+--------+ │");
            foreach (List<object> i in loAdatok)
            {
                string loNev = (string)i[1];
                string szokoz = new string(' ', 25 - loNev.Length);
                AnsiConsole.MarkupLine($@"                                     │ | {i[0]}. {loNev}{szokoz}|  {i[2]:0.00}  | │");

            }
            AnsiConsole.MarkupLine(
$@"                                     │ +-----------------------------+--------+ │
                                      ‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾‾");

            while (!kilephet)
            {
                AnsiConsole.MarkupLine($"\nEgyenleg: [green]{data.Player.Egyenleg} Ft[/]");
                Console.Write("Add meg a fogadás összegét (min. 100 Ft): ");//a szabályokat nyugodtan írd át, vagy vedd ki ha gondolod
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
                    else if (tet <= data.Player.Egyenleg && tet >= 100)
                    {
                        data.Player.Egyenleg -= tet;
                        bool kilephetFogadas = false;




                        while (!kilephetFogadas)
                        {
                            fogadas = new List<object>();
                            Console.Write("Add meg a ló sorszámát: ");//a szabályokat nyugodtan írd át, vagy vedd ki ha gondolod
                            string inputFogadas = Console.ReadLine();

                            bool csakSzam = inputFogadas.All(char.IsDigit);
                            if (csakSzam && inputFogadas.Length > 0)
                            {
                                int szam = Convert.ToInt32(inputFogadas);
                                if (szam >= 1 && szam <= 5)
                                {
                                    fogadas.AddRange(loAdatok[szam - 1]);
                                    fogadas.Add(tet);
                                    fogadasok.Add(fogadas);
                                    kilephetFogadas = true;
                                }
                            }


                        }
                    }
                }
            }

            double randomSzorzo = r.NextDouble() * sulyokOsszeg;
            List<object> nyertesLo = new List<object>();
            foreach (List<object> i in loAdatok)
            {
                randomSzorzo -= (double)i[3];
                if (randomSzorzo <= 0)
                {
                    nyertesLo.AddRange(i);
                }
            }

            List<int> kotojelek = new List<int>();
            string celvonalSzokoz = new string(' ', 104);
            Console.WriteLine($"{celvonalSzokoz}| CÉL");
			Console.WriteLine("\n\n\n\n\n");
			Console.SetCursorPosition(0, Console.CursorTop - 6);
			int eredetiSorPozicio = Console.CursorTop;
            int oszlopPozicio = Console.CursorLeft + 4;
            for (int i = 0; i < loAdatok.Count; i++)
            {
                Console.WriteLine($" {i + 1}: ");
                if (i + 1 == (int)nyertesLo[0])
                {
                    kotojelek.Add(100);
                }
                else
                {
                    kotojelek.Add(r.Next(60, 100));
                }
            }
            Thread.Sleep(300);
            int sorPozicio = 0;
            for (int i = 0; i < 101; i++)
            {
                sorPozicio = eredetiSorPozicio;
                for (int j = 0; j < 5; j++)
                {
                    Console.SetCursorPosition(oszlopPozicio, sorPozicio);
                    if (kotojelek[j] > 0)
                    {
                        Console.Write("-");
                        kotojelek[j] -= 1;
                    }
                    else if (kotojelek[j] == 0)
                    {
                        Console.Write("|");
                        kotojelek[j] -= 1;
                    }
                    sorPozicio += 1;

                }
                Thread.Sleep(90);
                oszlopPozicio += 1;
            }

            Console.WriteLine($"\n\nA nyertes ló: {nyertesLo[1]}");

            foreach (List<object> i in fogadasok)
            {
                if (i[0] == nyertesLo[0])
                {
                    data.Player.Egyenleg += (int)((int)i[4] * (double)i[2]);
                }
            }

            data.GameTimeline.Add(new GameTimeline("Rulett", data.Player.Egyenleg - regiEgyenleg));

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
