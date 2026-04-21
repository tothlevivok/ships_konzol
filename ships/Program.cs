using System.Threading.Tasks;

namespace ships
{
    public class Program
    {
        private static ServerConnection _connection;
        private static string _command = "loggedOut";
        private static List<Ship> ships;
        static async Task Main(string[] args)
        {
            _connection = new ServerConnection("http://localhost:3000");
            ships = await _connection.GetShips();
            while (_command != "exit")
            {
                Console.Clear();
                if(_command == "loggedOut")
                {
                    _command = await DoStg(_command, WriteLoggedOutMenu());
                }
                else
                {
                    _command = await DoStg(_command, WriteLoggedInMenu());
                }
            }
        }

        static async Task<string> DoStg(string command, int number)
        {
            if(command == "loggedOut")
            {
                switch (number)
                {
                    case 1:
                        await LoadShips();
                        break;
                    case 2:
                        await FilterShips();
                        break;
                    case 3:
                        await SearchShip();
                        break;
                    case 4:
                        await GroupShips();
                        break;
                    case 5:
                        return await Login();
                    case 6:
                        return "exit";
                }
            }
            else
            {
                switch (number)
                {
                    case 1:
                        await LoadMyShips();
                        break;
                    case 2:
                        await AddMyShip();
                        break;
                    case 3:
                        return LogOut();
                }
            }
            return command;
        }

        private static async Task<string> Login()
        {
            Console.Write("Felhasználónév: ");
            string username = Console.ReadLine();
            Console.Write("Jelszó: ");
            string password = Console.ReadLine();
            bool loggedIn = await _connection.Login(username, password);
            return loggedIn ? "loggedIn" : "loggedOut";
        }

        private static async Task GroupShips()
        {
            int first = ships.Where(ship => ship.length < 10).ToList().Count;
            int second = ships.Where(ship => ship.length <= 20 && ship.length >= 10).ToList().Count;
            int third = ships.Where(ship => ship.length > 20).ToList().Count;
            Console.WriteLine($"10m alatt: {first}");
            Console.WriteLine($"10-20m között: {second}");
            Console.WriteLine($"20m felett: {third}");
            Console.ReadKey();
        }

        private static async Task SearchShip()
        {
            Console.WriteLine("Adj megy egy számot");
            string num = Console.ReadLine().Trim();
            ships.Where(ship => ship.name.Contains(num)).ToList().ForEach(ship => Console.WriteLine(ship));
        }

        private static async Task FilterShips()
        {
            string num = Console.ReadLine().Trim();
            if(double.TryParse(num, out double number))
            {
                ships.Where(ship => ship.length > number).ToList().ForEach(ship => Console.WriteLine(ship));
            }
            else
            {
                Console.WriteLine("Helytelen szám");
            }
        }

        private static async Task LoadShips()
        {
            ships.ForEach(ship => Console.WriteLine(ship));
        }

        private static string LogOut()
        {
            _connection.Logout();
            Console.WriteLine("Sikeres kijelentkezés!");
            Console.ReadKey();
            return "loggedOut";
        }

        private static async Task AddMyShip()
        {
            Console.Write("Hajó neve: ");
            string name = Console.ReadLine().Trim();
            Console.Write("Hajó hossza: ");
            string length = Console.ReadLine().Trim();
            if(double.TryParse(length, out double number))
            {
                await _connection.PostShip(name, number);
            }
            else
            {
                Console.WriteLine("A hajó hossza csak valós szám lehet");
            }
        }

        private static async Task LoadMyShips()
        {
            List<Ship> ships = await _connection.GetMyShips();
            ships.ForEach(ship => Console.WriteLine(ship));
        }

        static int WriteLoggedInMenu()
        {
            Console.WriteLine("\n[--------------------------------------------------------| Hajók |-------------------------------------- Bejelentkezve ]\n");
            Console.WriteLine("[1] - Saját hajók listázása");
            Console.WriteLine("[2] - Új hajó felvétele");
            Console.WriteLine("[3] - Kijelentkezés");
            return ValidateNumber(1,3);
        }

        static int WriteLoggedOutMenu()
        {
            Console.WriteLine("\n[--------------------------------------------------------| Hajók |-----------------------------------------------------]\n");
            Console.WriteLine("[1] - Hajók listázása");
            Console.WriteLine("[2] - Szűrés megadott hossz felett");
            Console.WriteLine("[3] - Név szerinti keresés");
            Console.WriteLine("[4] - Csoportosítás hossz alapján");
            Console.WriteLine("[5] - Bejelentkezés");
            Console.WriteLine("[6] - Kilépés");
            return ValidateNumber(1,6);
        }

        static int ValidateNumber(int min, int max)
        {
            while (true)
            {
                Console.Write($"Add meg az egyik opciót ({min}-{max}): ");
                string answer = Console.ReadLine().Trim();
                if (int.TryParse(answer, out int number))
                {
                    if (number >= min && number <= max)
                    {
                        return number;
                    }
                    Console.WriteLine("A megadott határon belül kell lennie");
                }
                else
                {
                    Console.WriteLine("Számnak kell lennie");
                }
                Console.ReadKey();
            } 
        }
    }
}
