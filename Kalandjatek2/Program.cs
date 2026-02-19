using Spectre.Console;

namespace Bunbarlang




{
    internal class Program
    {
        static Player player = new Player();
        static Data data = new Data(player);
        static JatekValasztas jatekValasztas = new JatekValasztas(data);

        static void Main(string[] args)
        {
            bool kilephet = false;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine(@"                                                                                           
         _____                                                                                                              _____ 
        ( ___ )------------------------------------------------------------------------------------------------------------( ___ )
         |   |                                                                                                              |   | 
         |   |                                                                                                              |   | 
         |   |          _   _   ___   __   __  _  _   ____  _  _   _      _      ___   _  __      _                         |   | 
         |   |         (_) (_) |   \  \ \ / / (_)(_) |_  / (_)(_) | |    | |    | __| | |/ /     /_\                        |   | 
         |   |         | |_| | | |) |  \ V /  / __ \  / /  / __ \ | |__  | |__  | _|  | ' <     / _ \                       |   | 
         |   |          \___/  |___/    \_/   \____/ /___| \____/ |____| |____| |___| |_|\_\   /_/ \_\                      |   | 
         |   |                                                                                                              |   | 
         |   |          ___   __  __  _  _   ___     _     ___   _        _     _  _    ___   ___     _     _  _   _        |   | 
         |   |         | _ ) /_/ /_/ | \| | | _ )   /_\   | _ \ | |      /_\   | \| |  / __| | _ )   /_\   | \| | | |       |   | 
         |   |         | _ \ | |_| | | .` | | _ \  / _ \  |   / | |__   / _ \  | .` | | (_ | | _ \  / _ \  | .` | |_|       |   | 
         |   |         |___/  \___/  |_|\_| |___/ /_/ \_\ |_|_\ |____| /_/ \_\ |_|\_|  \___| |___/ /_/ \_\ |_|\_| (_)       |   | 
         |   |                                                                                                              |   | 
         |___|                                                                                                              |___| 
        (_____)------------------------------------------------------------------------------------------------------------(_____)");




            Console.WriteLine("\n");
            Console.WriteLine("A bűnbarlangban 3 módon szerezhetsz nyereményt: rulettel, blackjackkel és lóverseny fogadással. Ha nullára csökken az egyenleged, el kell hagynod a kaszinót és elveszíted a játékot. Ha összegyűlik a kívánt összeg, akkor távozhatsz vele a bűnbarlangból..\n");
            Console.WriteLine($"\nAz összes játékban meg kell majd adnod, hogy mennyi tétet szeretnél felrakni. Ezt többször egymás után is megteheted, ha nem szeretnél több tétet felrakni és indulhat az adott játék, akkor a tét megadásának helyére írd be, hogy '0'.");
            Console.WriteLine($"\nAhhoz, hogy megadd, hogy mire szeretnél fogadni, lóverseny esetén add meg a ló sorszámát, rulettnél pedig a fogadni kívánt mezőn található értéket, úgy, ahogy ki van írva. Split/Street/Corner/Line fogadás estén add meg a két értéket kötőjellel elválasztva (pl. '1-3' vagy '1-6').");
            
            do
            {
                Console.Write("\nAdd meg a kívánt kezdő egyenleget: ");
                string valasz = Console.ReadLine();
                bool csakSzamValasz = valasz.All(char.IsDigit) && valasz != "";
                if (csakSzamValasz)
                {
                    int egyenleg = Convert.ToInt32(valasz);
                    if (egyenleg > 0)
                    {
                        data.Player.Egyenleg = egyenleg;
                        kilephet = true;
                    }
                }

            } while (!kilephet);

            kilephet = false;

            do
            {
                jatekValasztas.JatekKivalasztasa();
            } while (data.Player.Egyenleg > 0 && !data.Exit);

            if (data.Player.Egyenleg <= 0)
            {
                AnsiConsole.MarkupLine("\n[red]Sajnálom, elvesztetted a játékot. Az egyenleged lenullázódott és kiküldtek a bűnbarlangból.[/]");
            }
            else if (data.Exit)
            {
                Console.WriteLine("\nKilépés a játékból. Viszont látásra!");
                Environment.Exit(0);
            }
        }
    }     
}
