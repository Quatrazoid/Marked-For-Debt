using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Payback
{
    internal class Program
    {
        //  ACTIONS PER DAY LOGIC: \\
        /*
         When i want to increment actions (user can only do 4 things per day)
        just do Actions--; that will then activate this property and call EndOfDay() when the user is out of actions
         
         */
        public static int _actionsPerDay = 6;

        public static int Actions
        {
            get => _actionsPerDay;
            set
            {
                _actionsPerDay = value;
                if (_actionsPerDay <= 0)
                {
                    EndOfDay();
                }
            }
        }

        public static int _RouletteSpinsPerDay = 15;

        public static int RouletteActions
        {
            get => _RouletteSpinsPerDay;
            set
            {
                _RouletteSpinsPerDay = value;
                if (_RouletteSpinsPerDay <= 0)
                {
                    EndOfDay();
                }
            }
        }

        public static int _SlotsPerDay = 30;

        public static int SlotsActions
        {
            get => _SlotsPerDay;
            set
            {
                _SlotsPerDay = value;
                if (_SlotsPerDay <= 0)
                {
                    EndOfDay();
                }
            }
        }

        public static bool Explored = false;
        public static int DayStartedDOCUMENTS;
        public static int DayStartedID;
        public static bool CookingID = false;
        public static bool CookingDOCUMENTS = false;
        // Make inventory case-insensitive so player input matches stored keys regardless of casing
        public static Dictionary<string, int> inventory = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // Centralized dictionary of sell values for all game items (case-insensitive)
        public static Dictionary<string, int> itemSellValues = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            {"Gold Coin", 50},
            {"Sacrifical Dagger", 100},
            {"Zealot John's Pendant", 250},
            {"Radio", 20},
            {"Wristwatch", 30},
            {"Vase", 150},
            {"Scrap", 25},
            {"Sneakers", 45},
            {"Pistol", 15}
            // Add new items and prices here as you expand the game
        };

        public static Random slots = new Random();
        public static string CharName;
        public static int DaysLeft = 14;
        public static int Day = 7;// daycounter starts at -1 so that when DayCounter() is called at start of game it becomes Day 0 (first day)
        public static int weekDay = Day - 1;
        public static double Debt = 10000;
        public static double Money = 0;
        public static double BankBal = 25.45;
        public static string[] DayOfTheWeek =
        {
            "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
        };
        public static Dictionary<string, bool> JobsCompleted = new Dictionary<string, bool>
        {
            {"Hkeeper", false },
            {"Cashier", false },
            {"Cleaner", false },
            {"Planner", false }
        };
        public static bool HouseKeeperInterview = false;
        public static bool CashierInterview = false;
        public static bool BankCleanerInterview = false;
        public static bool PlannerInterview = false;

        public static int HousesCleaned = 0;
        // --------------------------- SCENE AT START OF GAME -------------------------------- \\
        static void StartScene()
        {
            Console.WriteLine("⠀⡐⢀⠀⠐⠄⢐⠐⡀⡂⢐⠀⢀⢂⠐⡀⠢⠐⡀⢂⠈⠀⠂⠐⠀⠐⠀⠂⠀⠂⠀⠂⠀⠂⠀⠂⠐⠀⠂⠐⠀⠂⠐⠀⠂⠐⠀⠐⠀⠐⠀⠂⠐⠀⠂⠐⠀⠂⠀⠂⠀⠂⠀⠀⠠⠀⠄⠠⠀⠄⢀⠠⠀⠠⠠⠐⠠⠀⠠⠀⠄⢐\r\n⠠⠐⡀⠠⢈⠂⠐⡀⢂⢐⠠⠀⢀⠂⡐⠠⠑⡐⢀⠂⠌⠠⠐⡀⢐⠠⠀⢂⠀⡂⢀⠂⡐⠠⠀⠂⠠⠐⡐⡐⠠⡀⢂⠠⠀⢂⠀⡂⠠⠀⠄⠠⠀⠄⠠⠀⠄⠂⠠⠐⠀⠂⢁⠐⠀⠂⢁⠠⠀⡐⠀⠂⠠⠈⢐⠀⠂⢁⠐⠠\r\n⢀⠐⡀⠀⠐⠄⠨⠀⡂⢐⠀⠂⠀⡂⠂⡁⠅⢐⠠⠈⡐⢈⢀⠂⡐⠀⠅⠂⡐⠀⠂⢐⠀⠊⠀⠡⢡⠡⠒⢈⠂⡐⠀⠀⠁⠐⢀⠂⡈⠄⠨⠀⠌⢀⠂⢈⠀⠅⠐⠈⡀⢁⠠⠀⡁⢈⠀⠠⠐⠀⠈⠄⠂⠨⢀⠀⢐⠀⢐⠈\r\n⠀⡐⢀⠈⠨⠀⠌⡐⢀⠂⠌⠀⠐⡀⠡⠐⠈⡀⠐⡀⢂⠠⠀⡂⠄⠡⠈⠄⠐⡈⢈⠀⠄⢅⣬⣪⣐⢀⠡⡀⠂⠀⡀⢐⢀⠡⠀⠐⠀⠄⢁⠐⢈⠀⠄⠠⠐⢀⠈⡀⠀⠄⠀⢂⠠⠀⠄⢁⠠⠈⠠⠈⡀⠅⠠⠀⠄⢈⠀⢐\r\n⢀⠐⡀⠀⠨⠀⢂⠂⡂⠨⠐⠀⠐⡀⠡⢀⠁⠄⢂⠐⠠⠀⡁⠠⠐⠈⠠⠈⠠⠐⠠⠀⡪⣣⢗⣷⣻⣗⣗⢬⢪⢢⠪⡐⢔⠀⠂⠈⠠⢈⠀⠄⠐⢀⠁⡐⢀⠂⠠⠀⠂⢈⠠⠀⠂⡀⠂⠠⠀⠐⢀⠁⠠⠐⠈⠀⡐⠀⠌⢀\r\n⠀⠄⠠⠐⠈⠄⢂⠐⠠⠁⡂⠐⠀⠂⡈⢀⠐⠠⠀⢂⠐⠀⠄⠂⠠⠁⠄⠁⠄⢁⠨⠐⣝⢼⡹⣕⢟⠮⡪⡪⡪⡪⠊⠄⠡⠀⠅⠀⠌⠀⠄⠐⠈⡀⠄⠄⡀⠂⡀⠂⠁⡀⠄⠈⠄⠠⠈⢀⠠⠁⠠⢈⠐⢀⠡⠀⠄⠈⠄⠂\r\n⠐⠈⡀⠀⠨⠀⡐⢈⠠⠁⠄⠠⠀⡁⠄⢀⠂⠐⠈⡀⠄⠂⠐⠀⠂⠐⠈⠠⠈⡀⠨⢌⢮⢪⡺⡮⣯⣫⣪⡪⣺⢪⠅⠕⢈⠠⢈⠀⠄⢁⠐⠀⡁⠀⠄⠂⠀⠂⡀⠐⠀⠠⠀⠡⠈⡀⠈⢀⠠⠐⠈⡀⠄⠠⢀⠀⠄⠁⠄⠡\r\n⠀⠂⡀⠈⢀⠁⠄⠂⠐⠈⠠⠀⠠⠀⡐⠀⠠⠁⠠⠀⠄⢐⢀⠡⢀⠅⠐⡀⠂⠠⠲⢕⢜⡕⠗⠓⠆⢇⠢⠑⠅⠡⠐⠈⠀⠐⠠⠀⠂⠠⠀⡁⢀⠂⡐⠈⡀⢁⠀⠠⠈⠠⠈⢀⠂⠠⠈⠀⡀⠄⠁⠠⠐⠀⠄⠀⠂⢁⠐⠐\r\n⡀⢁⠀⠠⠀⠄⠂⢈⢈⣠⢁⢀⢀⢁⠠⢈⠐⡈⢐⠁⠌⠠⠐⡈⡀⠂⡁⠠⠈⠄⢫⢣⢓⢆⡁⢌⠀⠀⢀⡶⠀⠀⢀⠀⠄⢈⠐⠈⠀⠅⢁⠀⠠⠀⠄⠂⠐⢀⠐⠀⠂⠁⠐⠀⠄⡁⠄⠂⢀⠐⠀⠂⠠⠁⠐⠀⠂⡀⠂⠁\r\n⠠⠀⠂⢀⠨⠀⡈⢐⠄⡯⡂⡂⠀⢀⠂⡇⣆⢎⢔⠠⡁⡂⢅⠔⡄⢅⢂⠌⠨⢀⠱⣫⡊⡳⢽⠢⡅⡮⡳⡏⠌⠐⡀⠄⠂⠐⡈⠀⠅⡈⠄⠨⢀⠈⠄⠅⡁⢂⠠⠈⠀⠀⢁⠅⢑⢹⠄⠐⠀⠄⢁⠐⢀⠁⡈⠀⡐⠀⠄⠡\r\n⠀⠠⠁⠀⢀⠂⡀⢌⢪⢚⡜⠄⠠⠀⠠⠑⡕⣽⣣⡇⡗⡜⡦⡳⡘⢌⢎⢎⢎⠂⠄⠃⣇⢣⠂⢮⠏⠢⠯⠏⡊⠀⠠⠨⠀⢂⠐⢈⢐⠠⠨⢐⠐⢈⠀⢂⠐⢀⠀⡀⠀⠀⡂⢌⠢⢸⠠⠁⠀⢐⠀⡐⠀⠄⠠⠀⠄⠂⠠⠁\r\n⠈⠐⡀⠈⡀⠄⢀⠰⣹⢨⢮⠡⠀⠂⠀⢁⠊⡪⡳⡡⠣⡑⢌⠎⢌⠢⡑⠌⠢⠡⢁⠂⢪⢪⢪⢎⡪⡺⠨⠀⠀⠈⠠⠀⠅⠂⢀⠂⢂⠨⠐⠠⢈⠠⠐⠀⢂⠐⠠⠀⠀⠐⢠⢱⠨⠰⠅⠂⠁⠠⠀⡐⠈⡀⠐⠀⠄⢈⠐⠈\r\n⠀⠁⠀⠁⠀⠄⠂⢨⡺⠬⡹⠀⠐⠀⠀⡀⡐⠈⢐⠈⡐⢈⠢⠑⠁⠂⠂⠁⠈⠀⠁⢀⠈⡆⡇⡇⠂⡠⠡⠑⠈⠀⠄⠐⢀⠡⠀⠌⠀⠄⠂⠂⠠⠀⠐⠈⢀⠠⠀⠀⠀⠐⢘⢜⠅⢅⢵⠁⠄⠀⡁⢀⠂⠠⠈⢀⠐⠀⠄⢈\r\n⠀⠐⠀⡀⠐⠀⠂⢸⠨⢱⠨⠐⠈⠀⠀⢀⠀⠁⠂⠀⠄⠀⡀⠠⠀⠂⠀⠄⠀⠈⠠⠀⠐⣿⡢⠪⡰⡱⣣⠳⡐⠅⡀⡂⠄⠂⠀⠀⠀⠀⠀⠀⠀⠀⠁⠈⠀⠀⠀⢀⠀⠈⠠⡃⡁⢐⠊⠄⢂⠠⠐⠀⠄⠁⠄⠀⡐⠀⠂⠠\r\n⠀⡈⠀⠀⢀⠁⡀⢸⠈⣐⠌⢀⠀⠁⢀⠐⢀⠁⢈⠀⠄⠂⠀⠄⠀⠀⠄⠀⠠⠈⡀⠄⠁⣿⣿⣮⡈⠏⠢⡁⢂⠅⠂⡠⢊⠄⠀⠀⠀⠀⠀⠀⡀⠄⠀⢀⠀⠄⠈⠀⠀⢀⠁⠆⠐⠨⠅⠁⠠⠀⠀⠂⢈⠀⠂⠀⠄⠂⠁⠐\r\n⠀⠠⠐⠈⠀⡀⠀⡐⡁⠔⠄⢀⠀⠀⠄⠐⠀⠄⠀⠄⠠⠐⠀⠄⠂⠀⢀⠀⠂⠠⠀⠠⢀⢹⣷⣿⣿⢶⠠⠠⠄⢄⢂⠢⠡⠀⠀⠀⠈⠀⠀⠁⠀⠀⠀⠀⠀⠀⡀⠀⠄⠀⠄⡃⠁⣐⠁⠀⠡⠀⢁⠈⠀⠄⠁⢀⠐⠀⡁⢈\r\n⠀⠄⠀⠀⠐⠀⠠⢐⠀⠭⠀⠀⠀⢀⠁⢈⠀⠂⠐⠀⠄⠀⠂⠠⠀⠀⡀⠀⠁⠀⠌⠀⠄⠨⣿⡗⠋⠀⠀⡂⠀⠀⠑⢌⠪⡀⠀⠄⠂⠀⠀⠀⠀⠀⠄⠈⠀⠂⠀⠀⡀⠀⡀⠨⠀⠢⠐⠈⠐⠈⢀⠀⠂⠐⠈⠀⠀⠄⠐⢀\r\n⠀⠠⠀⠁⢈⠀⠄⠐⡀⢨⠀⠀⡀⠂⠀⠄⠀⡁⠀⡁⢀⠈⢀⠂⠀⡀⠀⡈⢀⠁⠀⠂⡀⠂⢏⢠⡥⣌⡄⠄⠀⠠⠀⠌⡨⠂⠀⠀⠀⠀⠈⠀⠀⠁⠀⠠⠐⠀⠀⠄⠀⠀⠀⠀⠀⢍⠀⠀⠡⠐⠀⢀⠈⠄⠂⠈⠠⠐⠈⡀\r\n⠐⠀⠀⠄⠠⠀⠄⠐⠠⠐⡂⢀⠐⠈⠀⠄⠂⠀⠠⠀⡀⠄⠠⠐⠀⠀⠀⠄⢀⠀⡁⠠⠀⠐⣹⢿⠯⡳⠁⠀⡀⠈⠌⠨⡠⡁⢀⠐⠈⠀⠀⠁⠀⠈⢀⠠⠀⠐⠀⠀⠄⠁⠀⢀⠁⠀⠀⠠⠁⠐⠈⠀⠠⠐⢀⠐⢀⠐⠀⠐\r\n⢀⠐⠀⠀⠐⡀⠠⠀⠅⠨⠄⠄⠂⡀⠁⡀⠄⠈⠀⠄⠀⠠⠀⠂⠐⠈⠀⠀⠂⢀⠠⠀⠂⠀⢿⠝⡰⠁⠀⠂⠀⢀⠡⠡⣯⢇⠀⠀⢀⠠⠈⠀⠀⡈⠀⠀⠀⠄⠀⠄⠀⢀⠐⠀⠀⠀⠁⠀⡁⠐⠀⢁⠀⠠⠀⠠⠀⠄⠂⠁\r\n⠀⠀⢀⠈⠀⠄⠀⠠⢈⠠⠀⡀⠄⠀⠀⡀⠀⠐⠀⠀⠁⠄⠂⠈⠠⠐⠀⠁⡈⠀⡀⠄⠈⠀⠏⡢⣝⠀⡁⠄⠁⠀⠄⣹⣽⢅⠀⠐⠀⠀⡀⠄⠀⠀⣀⣐⠤⠀⠀⠀⢀⠀⠀⠀⠠⠈⠀⠄⠀⠄⠁⠠⠀⠅⢀⠂⠁⠠⠀⠐\r\n⠂⡀⠀⡀⠐⠀⡈⠄⠂⠀⠄⢀⠠⠀⠂⠀⠀⠀⢀⠈⢀⠠⠀⢁⠠⠀⠐⢀⠠⠀⠄⢀⠈⢀⢑⢮⡃⠠⠀⠄⠐⠀⠂⣷⣻⡠⠀⠀⠂⠁⠀⠀⢴⠹⢀⠂⠕⠀⠀⠂⠀⠀⠠⠈⢀⠐⠈⢀⠐⠀⡈⠠⠐⠈⠀⠈⠈⡀⠄⠀\r\n⡁⠄⠀⠀⠀⡁⠠⠐⠀⢁⠠⠀⢀⠠⠀⠀⡀⠂⠀⠀⠀⢀⠠⠀⠠⠀⠁⠀⡀⠄⠂⠀⡀⠄⢫⢳⡃⠀⠄⠀⠠⠀⢘⣾⡗⠕⡀⠁⡀⠐⠈⠀⠂⠀⠀⠀⠀⠀⠀⠀⠀⠐⠀⠂⠠⠐⠈⠀⠀⠄⠀⠀⠀⠐⠈⠀⢁⠀⠀⠀\r\n⠀⠄⢁⢀⠁⠄⠂⠐⠈⠀⠀⢀⠀⠀⠀⠄⠀⠀⠀⡀⠁⠀⠀⠠⠀⠐⠈⠀⠀⡀⠄⠂⠀⢀⢞⢹⠀⠁⠠⠈⢀⠠⢸⢷⢉⠄⣆⠀⢀⠀⠂⠀⠐⠈⠀⠀⠂⠀⠐⠀⠀⠂⠁⠐⢀⠐⢀⠈⠠⠀⠐⠈⠀⠂⠀⠂⠠⠈⠀⠐\r\n⠀⠀⠠⠀⠐⠀⠂⠐⠀⠈⠀⢀⠀⠀⠁⠀⠀⠀⠀⠀⢀⠈⠀⠠⠐⠀⠐⠈⠀⠀⡀⠠⠐⠐⡕⡷⠁⠈⠀⠄⢀⠀⣾⣻⢘⠌⡲⠀⠀⡀⠄⠀⠄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠂⠐⠀⠀⠀⡀⠄⠐⠀⠂⠀⠂⠐⠀⠐⠈⠀⠀\r\n⠈⠀⠂⠐⠈⢀⠂⠁⠠⠁⠐⠀⡀⠄⠂⠠⠀⣀⠄⠁⠀⢀⡰⣜⢽⠹⠹⠝⡝⡖⠠⢀⠀⠂⡀⠍⠀⠈⠀⠐⠀⠀⡃⢐⣀⢦⢫⠂⠁⠀⣀⢔⡴⡢⠠⡂⠈⠀⢀⣐⣀⣂⡠⠀⠂⠈⠀⡀⠠⠐⠀⠈⠀⠄⠂⠀⠀⠀⠐⠈\r\n⠐⠈⠀⠂⠁⡀⠄⠈⡀⠐⠈⠀⡀⠠⢠⣶⡟⠩⡉⢤⢲⢳⢙⠊⠙⠙⠝⡙⡒⠖⠈⡀⠌⡀⠄⣕⠠⠈⠀⠄⠂⢀⠐⠨⠠⠁⠄⣢⢺⠹⠘⢀⢦⢓⠙⡀⠡⠑⠑⡐⡨⡙⢽⡳⣄⠀⠁⠀⠀⢀⠀⠁⠀⠀⠀⠀⠐⠀⠠⠀\r\n⠂⠈⠀⠠⠀⢀⠀⠄⠀⢀⠁⠂⢀⠠⠀⡌⠠⢀⠠⠀⡁⠄⠠⠐⠈⢀⠀⡁⠄⠂⠂⠚⠒⠵⡓⡳⢝⢪⡋⡍⣊⠕⠗⡳⠲⠞⠦⠤⠬⡤⡭⣄⢁⠠⠐⠀⠠⠀⠄⠠⢀⠈⡀⠠⠀⠂⡀⠂⠐⡀⠄⠂⠁⠈⡀⠀⡁⠐⠈⠠\r\n⠀⡀⡀⡀⠠⠐⢀⢀⠀⢂⠠⠀⠄⠠⠱⣝⠔⠠⠀⠌⡐⡡⠨⠠⢈⠠⠀⠄⡀⠂⠐⢀⠁⠐⡀⠠⠀⠠⠀⠠⠀⠄⠄⠠⢀⠠⠀⡀⠁⡁⠅⠂⠢⠤⡢⡌⠄⠂⠐⠀⠄⠠⠐⢈⠈⢀⠀⠈⠀⠀⡀⠄⠈⠀⡀⠄⠀⡀⠂⠐\r\n⢢⡠⣠⡠⣐⢄⢄⢄⢄⢄⢄⢄⢄⢄⡑⡑⢌⢢⠠⡨⠠⡂⢅⠌⡄⢄⠌⡄⢄⠌⢄⠄⠄⠅⢎⢎⢂⠄⠄⢄⠠⣀⢌⣊⠢⡢⡑⠠⡐⠠⠠⡁⠅⡐⠠⠠⡐⢠⠠⠡⠠⡂⠌⢔⠨⡀⢄⠄⡅⢄⠄⡄⢄⠢⠠⡠⢠⠠⢄⠢\r\n⠁⠈⠐⠈⠈⠈⠈⠈⠈⠐⠁⠌⠐⠐⠈⠈⠄⠡⠈⠐⠁⠌⠠⠁⠌⠀⠁⠂⠁⠌⠐⠈⠌⠨⠐⠀⠂⠨⠈⠠⠁⠂⠁⠂⠁⠂⠈⠂⠂⠡⠁⠄⠡⠀⠅⠡⠐⠠⠈⠈⠐⠀⠑⠐⠐⠐⠐⠀⠂⠐⠐⠈⠠⠁⠅⠂⠁⠌⠐⠈\r\n⠀⠂⠀⠐⠀⠐⠀⠈⠀⠐⠀⠀⢀⠀⠠⠀⠀⠀⡀⠄⠀⠀⠀⠀⠀⠀⠂⠀⠀⠀⢀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠂⠀⠂⠀⠠⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠐⠀⠐⠀⠀⠀⠀⢀⠀⠠⠀⠀⢀⠀⠀⠀⠀⠀⠀⠀⢀\r\n⠀⠀⠈⠀⠀⠀⠂⠈⠀⠀⡀⠈⠀⠀⠀⠀⠀⠁⠀⠀⠀⠈⠀⠈⠀⠀⡀⠀⠁⠀⠀⠀⠀⠂⠀⠈⠀⠈⠀⠀⠁⠀⠁⠀⠀⡀⠀⡀⠀⠀⠀⠂⠈⠀⠀⠂⠀⠂⠀⠀⡀⠀⠀⠀⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠁⠀⠈⠀⠀");
            Console.WriteLine("\n\nYou wake up to hushed whispers and the faint sound of footsteps pacing nearby.\n" +
"The air is thick with cigar smoke and the sharp sting of expensive cologne fills your lungs.\n" +
"As your vision clears, a heavy shadow looms over you — the unmistakable silhouette of Don Corleone himself.\n\n" +
$"Don Corleone: *Ayy {CharName}, where’s the money, eh? I expected better of you...*\n\n" +
"You try to speak, to explain, but your throat feels like sandpaper. You cough — hard — and taste iron.\n" +
"A thin stream of blood trickles from the corner of your mouth as the Don’s men exchange glances, smirking.\n\n" +
"Before you can utter another word, the Don raises a hand, silencing you with that calm, deadly charm.\n" +
$"*C’mon, {CharName}, I’ll be forgiving this time. You only gotta pay back £10,000 of what you owe me — and we’ll call it even.*\n\n" +
"He pats you on the shoulder, the weight of his hand both comforting and terrifying.\n" +
"*Fourteen days,* he says softly, *don’t make me come looking for you again...*\n"
);
            Console.ReadKey();
            Console.WriteLine("Two of the Don's Goons Throw you out onto the street\nAs you scramble to your feet, you contemplate how you will ever make that much money in only two weeks");
            Console.ReadKey();
        }
        // --------------------------- GAME OVER SCREEN -------------------------------- \\
        static void GAMEOVER(string ending)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\r\n\r\n/██████╗//█████╗/███╗///███╗███████╗/////██████╗/██╗///██╗███████╗██████╗/\r\n██╔════╝/██╔══██╗████╗/████║██╔════╝////██╔═══██╗██║///██║██╔════╝██╔══██╗\r\n██║//███╗███████║██╔████╔██║█████╗//////██║///██║██║///██║█████╗//██████╔╝\r\n██║///██║██╔══██║██║╚██╔╝██║██╔══╝//////██║///██║╚██╗/██╔╝██╔══╝//██╔══██╗\r\n╚██████╔╝██║//██║██║/╚═╝/██║███████╗////╚██████╔╝/╚████╔╝/███████╗██║//██║\r\n/╚═════╝/╚═╝//╚═╝╚═╝/////╚═╝╚══════╝/////╚═════╝///╚═══╝//╚══════╝╚═╝//╚═╝\r\n//////////////////////////////////////////////////////////////////////////\r\n██╗///██╗/██████╗/██╗///██╗////██╗//////██████╗/███████╗███████╗////██╗///\r\n╚██╗/██╔╝██╔═══██╗██║///██║////██║/////██╔═══██╗██╔════╝██╔════╝////██║///\r\n/╚████╔╝/██║///██║██║///██║////██║/////██║///██║███████╗█████╗//////██║///\r\n//╚██╔╝//██║///██║██║///██║////██║/////██║///██║╚════██║██╔══╝//////╚═╝///\r\n///██║///╚██████╔╝╚██████╔╝////███████╗╚██████╔╝███████║███████╗////██╗///\r\n///╚═╝////╚═════╝//╚═════╝/////╚══════╝/╚═════╝/╚══════╝╚══════╝////╚═╝///\r\n\r\n");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\n\n" + ending + "\n\n");
            Console.WriteLine($"It was Day {Day} and you still had £{Debt} to pay off");
            Console.ReadKey();
        }
        // --------------------------- GAME TITLE SCREEN -------------------------------- \\
        static void StartMenu()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\r\n\r\n███╗///███╗/█████╗/██████╗/██╗//██╗███████╗██████╗////////////\r\n████╗/████║██╔══██╗██╔══██╗██║/██╔╝██╔════╝██╔══██╗///////////\r\n██╔████╔██║███████║██████╔╝█████╔╝/█████╗//██║//██║///////////\r\n██║╚██╔╝██║██╔══██║██╔══██╗██╔═██╗/██╔══╝//██║//██║///////////\r\n██║/╚═╝/██║██║//██║██║//██║██║//██╗███████╗██████╔╝///////////\r\n╚═╝/////╚═╝╚═╝//╚═╝╚═╝//╚═╝╚═╝//╚═╝╚══════╝╚═════╝////////////\r\n//////////////////////////////////////////////////////////////\r\n███████╗/██████╗/██████╗/////██████╗/███████╗██████╗/████████╗\r\n██╔════╝██╔═══██╗██╔══██╗////██╔══██╗██╔════╝██╔══██╗╚══██╔══╝\r\n█████╗//██║///██║██████╔╝////██║//██║█████╗//██████╔╝///██║///\r\n██╔══╝//██║///██║██╔══██╗////██║//██║██╔══╝//██╔══██╗///██║///\r\n██║/////╚██████╔╝██║//██║////██████╔╝███████╗██████╔╝///██║///\r\n╚═╝//////╚═════╝/╚═╝//╚═╝////╚═════╝/╚══════╝╚═════╝////╚═╝///\r\n\r\n");
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\n\n                Press any key to begin.");
            Console.ReadKey();

        }
        // --------------------------- INVENTORY SCRIPT -------------------------------- \\
        static void Inventory(string readwrite, int amount = 1)
        {
            if (readwrite == "listinv")
            {
                foreach (var item in inventory)
                {
                    Console.WriteLine($"{item.Value}x {item.Key}");
                }
            }
            else
            {
                if (inventory.ContainsKey(readwrite))
                {
                    inventory[readwrite] += amount;
                    Console.WriteLine($"added {amount}x {readwrite} to inventory\nyou now have {inventory[readwrite]}x {readwrite}");
                }
                else
                {
                    inventory[readwrite] = amount;
                    Console.WriteLine($"added {amount}x {readwrite} to inventory");
                }
            }
        }
        // --------------------------- CHARACTER NAME INPUT -------------------------------- \\
        static void CharacterCreator()
        {
            Console.Clear();
            Console.WriteLine("input the name of your character:");
            CharName = Console.ReadLine();
            Console.WriteLine();

        }
        // --------------------------- DAYS LEFT, DAY OF WEEK, DEBT TO EARN & END OF DAY SCRIPT -------------------------------- \\
        static void DayCounter()
        {
            Day += 1;
            weekDay = Day - 1;
            Console.WriteLine($"Day {Day}\n{DayOfTheWeek[weekDay]}\nyou have {DaysLeft} Days left to earn £{Debt}");

            Console.ReadKey();
        }
        static void EndOfDay()
        {
            Console.Clear();
            Console.WriteLine("Youre out of actions for today.");
            DaysLeft--;
            Actions = 6;
            SlotsActions = 30;
            RouletteActions = 15;
            DayCounter();
            Console.ReadKey();
            MainChoiceMenu();
        }
        // --------------------------- EMPLOYMENT AGENCY SELECTION -------------------------------- \\
        static void Employment()
        {
            Console.WriteLine("You walk over to the employment agency, you look at the job of currently available jobs and thier requirements, the available jobs are:");
            if (!JobsCompleted["Hkeeper"])
            {
                Console.WriteLine("  (a) Housekeeper - no requirements - £50 per House cleaned");
                JobsCompleted["Hkeeper"] = true;
                Console.Clear();
                HKeeper();
            }
            if (!JobsCompleted["Cashier"])
            {
                Console.WriteLine("  (b) Bank Cashier - Need people skills; interview required - £100/h 9h working day");
                JobsCompleted["Cashier"] = true;
                Console.Clear();
            }
            if (!JobsCompleted["Cleaner"])
            {
                Console.WriteLine("  (c) Bank Cleaner - Night work - Need prior employment details and Cleaning experience - £60/h");
                JobsCompleted["Cleaner"] = true;
                Console.Clear();
            }
            if (!JobsCompleted["Planner"])
            {
                Console.WriteLine("  (d) Planning Office worker - requires prior office employment");
                JobsCompleted["Planner"] = true;
                Console.Clear();

            }
            //--------------------------------------------- NEED TO FINISH EMPLOYMENT AGENCY
            Console.ReadKey();
        }
        // --------------------------- HOUSEKEEPER JOB -------------------------------- \\
        static void HKeeper()
        {
            if (!HouseKeeperInterview)
            {
                Console.WriteLine("Welcome to your new job!\nIt is a very simple one, all you need to do is clean peoples houses, you can start now!\n\ncome back once you have cleaned 5 houses");
            }
            if (HousesCleaned < 5)
            {
                Console.WriteLine("come back once you have cleaned 5 houses");
            }

        }
        // --------------------------- SLOT MACHINE -------------------------------- \\
        static void Slots()
        {
            Console.WriteLine("Welcome to the slot machine, how much would you like to spend?");
            int bet = int.Parse(Console.ReadLine());
            if (bet > Money || SlotsActions <= 0)
            {
                Console.WriteLine("sorry you cannot bet what you dont have! OR you are out of spins today, Come back tomorrow");
                Console.ReadKey();
                MainChoiceMenu();
            }
            else if (bet <= Money && SlotsActions > 0)
            {
                bool playingSlots = true;
                string[] s = { "🍒", "💎", "7" };
                var val = new double[] { 2, 5, 20 }; // payout multipliers
                var r = new Random();

                while (playingSlots)
                {
                    string a = s[r.Next(s.Length)], b = s[r.Next(s.Length)], c = s[r.Next(s.Length)];
                    Console.WriteLine($"| {a} | {b} | {c} |");
                    if (a == b && b == c) { Money += bet * val[Array.IndexOf(s, a)]; Console.WriteLine("🎉 JACKPOT!"); }
                    else Money -= bet;
                    SlotsActions--;
                    if (bet > Money || SlotsActions <= 0)
                    {
                        Console.WriteLine("Looks like you are out of luck, try again soon!");
                        Console.ReadKey();
                        playingSlots = false;


                    }
                    Console.WriteLine($"Balance: £{Money}");
                    Console.WriteLine("would you like to contimue or exit? (enter to continue, x to exit)");
                    string cont = Console.ReadLine().ToLower();
                    if (cont == "x")
                    {
                        playingSlots = false;
                    }
                }
                MainChoiceMenu();


            }
        }
        // --------------------------- ROULETTE WHEEL -------------------------------- \\
        static void Roulette()
        {
            Console.WriteLine("Welcome to Roulette! How much would you like to bet?");
            int bet = int.Parse(Console.ReadLine());
            if (bet > Money || RouletteActions <= 0)
            {
                Console.WriteLine("Sorry, you cannot bet what you don't have!");
                return;
            }

            bool playingRoulette = true;
            Random roulette = new Random();
            string[] colors = { "red", "black" };

            while (playingRoulette)
            {
                Console.WriteLine("Would you like to bet on a number (0-36) or a colour (red/black)?");
                string choice = Console.ReadLine().ToLower();

                int winningNumber = roulette.Next(37); // 0–36
                string winningColor = colors[roulette.Next(colors.Length)];

                Console.WriteLine($"The wheel spins... and lands on {winningColor} {winningNumber}!");
                RouletteActions--;

                if (int.TryParse(choice, out int chosenNum)) // Number bet
                {
                    if (chosenNum == winningNumber)
                    {
                        Money += bet * 35; // Standard roulette payout
                        Console.WriteLine("🎯 You hit the exact number! 35x payout!");
                    }
                    else Money -= bet;
                }
                else if (choice == "red" || choice == "black") // Color bet
                {
                    if (choice == winningColor)
                    {
                        Money += bet; // Double money (even payout)
                        Console.WriteLine("🟢 You guessed the colour!");
                    }
                    else Money -= bet;
                }
                else
                {
                    Console.WriteLine("Invalid choice, please bet on a number (0–36) or colour (red/black).");
                    continue;
                }

                if (Money <= 0)
                {
                    Console.WriteLine("Looks like you’re out of money. Better luck next time!");
                    Console.ReadKey();
                    playingRoulette = false;
                    break;
                }

                Console.WriteLine($"Balance: £{Money}");
                Console.WriteLine("Would you like to continue? (enter to spin again, x to exit)");
                string cont = Console.ReadLine().ToLower();
                if (cont == "x") playingRoulette = false;
            }
            MainChoiceMenu();
        }
        // --------------------------- ALLEYWAY INTERACTIONS -------------------------------- \\
        static void Alley()
        {
            Console.WriteLine("you walk down the alleyway, you hit a junction and there are 3 ways:\n(a) left\n(b) forward\n(c) right\n(d) exit the alleyway");
            string alleychoice = Console.ReadLine();
            switch (alleychoice)
            {
                case "a":
                    Console.Clear();
                    Console.WriteLine("as you venture to the left of the alleyway you bump into a strange man wearing a tattered robe, in a hushed tone he whispers to you *Hey, want to join our cult?*\n\n(a) What the hell!?!\n(b) Whats it about?\n(c) Sure\n(d) No thanks im fine");
                    string joincult = Console.ReadLine();
                    switch (joincult)
                    {
                        case "a":
                            Console.Clear();
                            Console.WriteLine("WHAT THE HELL!?!\n Zealot John: Keep your voice down!\nGet Out of here!");
                            Console.Clear();
                            Console.WriteLine("You run out of the alleyway");
                            Console.Clear();
                            Alley();
                            break;
                        case "b":
                            Console.Clear();
                            Console.WriteLine("in the church of the lost saint Jurd, We worship Our supreme leader Thomas Jurd!\n(a) sure, ill join\n(b) No thanks im fine\n(c) You notice a shiny pendant around Zealot John's neck, Engage in fight?");
                            string robJohn = Console.ReadLine();
                            switch (robJohn)
                            {
                                case "a":
                                    Console.Clear();
                                    Console.WriteLine("Zealot John: I am so pleased to hear that!\n Lets get you initiated right away");
                                    CultInintation();
                                    break;
                                case "b":
                                    Console.Clear();
                                    Console.WriteLine("Zealot John: Thats a shame, you are really missing out\nNow go away before i get caught!");
                                    Console.Clear();
                                    Alley();
                                    break;
                                case "c":
                                    Random PunchJohn = new Random();
                                    int PunchStr = PunchJohn.Next(0, 3);
                                    if (PunchStr == 0)
                                    {
                                        Console.WriteLine("you throw a feeble punch at Zealot John, He swiftly pulls out a sacrificial dagger and slices you across the neck.");
                                        Console.ReadKey();
                                        GAMEOVER("You got sliced by Zealot john");
                                    }
                                    if (PunchStr == 1)
                                    {
                                        Console.WriteLine("You throw a strong punch at Zealot John, He looks surprised and sprints away before you can land a second hit\n you walk out of the alleyway dissatisfied");
                                        Console.ReadKey();
                                        Console.Clear();
                                        Alley();
                                    }
                                    if (PunchStr == 2)
                                    {
                                        Console.WriteLine("You throw a Mean Right hook at zealot john, Slamming into the side of his face\n you grab the pendant from around his neck and empty his robe, he had 3 gold coins and a sacrificial dagger in his pockets");
                                        Inventory("Gold Coin", 3);
                                        Inventory("Sacrifical Dagger");
                                        Inventory("Zealot John's Pendant");
                                        Console.ReadKey();
                                        Alley();
                                    }
                                    break;

                            }
                            break;
                        case "c":
                            Console.WriteLine("Sure!\nZealot John: I am so pleased to hear that!\n Lets get you initiated right away");
                            CultInintation();
                            break;
                        case "d":
                            Console.WriteLine("No thanks, Im fine!\nZealot John: Thats a shame, you are really missing out\nNow go away before i get caught!");
                            Console.Clear();
                            Alley();
                            break;
                    }
                    break;
                case "b":
                    Console.WriteLine("You walk straight down the alleyway, when you reach the end there is a shady guy \n(a) Interract \n(b) Leave");
                    string shadyguy = Console.ReadLine();
                    switch (shadyguy)
                    {
                        case "a":
                            if (!CookingDOCUMENTS || !CookingID)
                            {
                                Console.WriteLine($"Hello?\nShady Guy: *Hey Who are you*\n{CharName}..\nShady Guy: Oh youre the guy Don was talking about,\nMy names Jason, im a forger How can i help?");
                                Console.WriteLine("(a) I need some employment documents (b) I need an ID");
                                string Forger = Console.ReadLine();
                                switch (Forger)
                                {
                                    case "a":
                                        Console.WriteLine("Those are easy, thatll be £50");
                                        if (Money < 50)
                                        {
                                            Console.WriteLine("You dont have that much though.");
                                        }
                                        else
                                        {
                                            Money -= 50;
                                            Console.WriteLine("- £50");
                                            Console.WriteLine("Come back Tomorrow and they'll be done.");
                                            DayStartedDOCUMENTS = 14 - DaysLeft + 1;
                                            CookingDOCUMENTS = true;
                                        }
                                        break;
                                    case "b":
                                        Console.WriteLine("I can get you an all access ID for the bank, But itll cost £200, Itll also double as an ID you can use as your legal ID");
                                        Console.ReadKey();
                                        if (Money < 200)
                                        {
                                            Console.WriteLine("You dont Have that much though.");
                                        }
                                        else
                                        {
                                            Money -= 200;
                                            Console.WriteLine("- £200");
                                            Console.WriteLine("Come back in 2 days and that'll be ready for you");
                                            Console.ReadKey();
                                            DayStartedID = 14 - DaysLeft + 1;
                                            CookingID = true;
                                            Alley();
                                        }
                                        break;

                                }
                            }
                            else
                            {
                                if (CookingDOCUMENTS == true && 14 - DaysLeft + 1 == DayStartedDOCUMENTS + 1)
                                {
                                    Console.WriteLine("I have your employment Documents for you");
                                    Inventory("Forged Employment Documents");
                                }
                                if (CookingID == true && 14 - DaysLeft + 1 == DayStartedID + 2)
                                {
                                    Console.WriteLine("I have your Bank ID for you");
                                    Inventory("Forged Bank ID");
                                }
                            }
                            break;

                    }
                    break;
                case "c":
                    Console.WriteLine("You walk Right down the alleyway and come to a door guarded by 2 Beefy men, who you recognise as the Don's Goons\nGoon 1: *Do you have the money?* \n(a) Yes \n(b) Some of it \n(c) No");
                    string GiveDonHisMoney = Console.ReadLine();
                    switch (GiveDonHisMoney)
                    {
                        case "a":
                            if (Money < 10000)
                            {
                                Console.WriteLine($"Goon 2: *Nice Try Buddy, You only have £{Money}*");
                            }
                            else
                            {
                                Console.WriteLine("Goon 2: Good, The Don will be happy.");
                                Ending1PayDon();
                            }
                            break;
                        case "b":
                            Console.WriteLine("Goon 2: Come back when you have it all");
                            break;
                        case "c":
                            Console.WriteLine("Goon 2: Come back when you have it");
                            break;
                    }
                    break;
                case "d":
                    MainChoiceMenu();
                    break;
            }
        }
        // --------------------------- BANK INTERACTIONS -------------------------------- \\
        static void Bank()
        {
            Console.WriteLine("You walk over to the bank and you get greeted by a very drowsy cashier, it seems like there is noone else about\n(a) balance check\n(b) withdrawl\n(c) deposit");
            string BankActions = Console.ReadLine();
            switch (BankActions)
            {
                case "a":
                    Console.WriteLine($"Bank balance: £{BankBal}");
                    Console.ReadKey();
                    break;
                case "b":
                    Console.WriteLine($"How much would you like to withdraw, you have £{BankBal}:");
                    double withdraw = double.Parse(Console.ReadLine());
                    if (withdraw > BankBal)
                    {
                        Console.WriteLine("You cant withdraw what you dont have");
                        Console.ReadKey();
                    }
                    else
                    {
                        Money += withdraw;
                        BankBal -= withdraw;
                        Console.WriteLine($"Withdrawn £{withdraw}, you now have £{BankBal} in your account");
                        Console.ReadKey();

                    }
                    break;
                case "c":
                    Console.WriteLine("How much would you like to deposit");
                    double deposit = double.Parse(Console.ReadLine());
                    if (deposit > Money)
                    {
                        Console.WriteLine("You cant deposit what you dont have");
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine($"Deposited £{deposit}");
                        Money -= deposit;
                        BankBal += deposit;
                        Console.ReadKey();
                    }
                    break;


            }
            Actions--;
            MainChoiceMenu();
        }
        // --------------------------- CULT INITIATION -------------------------------- \\
        // ---------------------------  NOT FINISHED   -------------------------------- \\
        static void CultInintation()
        {

        }
        // --------------------------- PAWN SHOP INTERACTIONS -------------------------------- \\
        static void PawnShop()
        {
            Console.WriteLine("You walk into the pawn shop, the owner greets you warmly\n(a) Sell items\n(b) Buy items\n(c) Leave");
            string pawnchoice = Console.ReadLine().ToLower();
            switch (pawnchoice)
            {
                case "a":
                    Console.WriteLine("What would you like to sell? (type 'list' to see your inventory or 'all' to sell everything)");
                    string sellitem = Console.ReadLine();
                    if (sellitem == "list")
                    {
                        Inventory("listinv");
                        Console.ReadKey();
                        PawnShop();
                    }
                    if (sellitem == "all")
                    {
                        List<string> itemsToRemove = new List<string>();
                        foreach (var item in inventory)
                        {
                            if (itemSellValues.TryGetValue(item.Key, out int unitPrice))
                            {
                                int sellprice = item.Value * unitPrice;
                                Money += sellprice;
                                Console.WriteLine($"Sold {item.Value}x {item.Key} for £{sellprice}.");
                                itemsToRemove.Add(item.Key); // Mark item for removal
                            }
                            else
                            {
                                Console.WriteLine($"The pawn shop doesn't recognize \"{item.Key}\" and won't buy it.");
                            }
                        }
                        // Remove sold items from inventory
                        foreach (var itemName in itemsToRemove)
                        {
                            inventory.Remove(itemName);
                        }
                        Console.WriteLine($"You now have £{Money}.");
                        Console.ReadKey();
                        PawnShop();
                    }
                    else
                    {
                        // inventory is case-insensitive now, so this check will match input regardless of case
                        if (inventory.ContainsKey(sellitem) && inventory[sellitem] > 0)
                        {
                            Console.WriteLine($"How many {sellitem} would you like to sell?");
                            int quantity = int.Parse(Console.ReadLine());
                            if (quantity <= inventory[sellitem])
                            {
                                // Look up the unit price from the centralized itemSellValues dictionary
                                if (!itemSellValues.TryGetValue(sellitem, out int unitPrice))
                                {
                                    Console.WriteLine($"The pawn shop doesn't recognize \"{sellitem}\" and won't buy it.");
                                    Console.ReadKey();
                                    PawnShop();
                                }
                                else
                                {
                                    int sellprice = quantity * unitPrice;
                                    Money += sellprice;
                                    inventory[sellitem] -= quantity;
                                    if (inventory[sellitem] <= 0) inventory.Remove(sellitem);
                                    Console.WriteLine($"Sold {quantity}x {sellitem} for £{sellprice}. You now have £{Money}.");
                                    Console.ReadKey();
                                    PawnShop();
                                }
                            }
                            else
                            {
                                Console.WriteLine("You don't have that many to sell.");
                                Console.ReadKey();
                                PawnShop();
                            }
                        }
                        else
                        {
                            Console.WriteLine("You don't have that item.");
                            Console.ReadKey();
                            PawnShop();
                        }
                    }
                    break;
                case "b":
                    Console.WriteLine("The shop is currently out of items to buy.");
                    Console.ReadKey();
                    PawnShop();
                    break;
                case "c":
                    MainChoiceMenu();
                    break;
            }
        }

        // --------------------------- ENDING 1 PAY THE DON -------------------------------- \\
        // ---------------------------     NOT FINISHED     -------------------------------- \\
        static void Ending1PayDon()
        {
            Console.WriteLine($"You are ushered inside by the Don's Goons.\nOnce again, you sit infront of the Don\nDon Corleone: *So {CharName}, I hear you have the money, i must say i am pleasantly surprised, i didn't think you'd do it*");
            Console.WriteLine("-£10000");
            Money -= 10000;
            Console.WriteLine($"You Beat the game with: £{Money} and {DaysLeft} Days left.");
            Console.ReadKey();

        }

        static void Ending2EscapeToScotland()
        {
            Console.WriteLine("You arrive in Scotland, the air is fresh and crisp compared to the smoggy city you left behind.\nAs you step off the train, you feel a weight lift off your shoulders.\nYou made it out, you are free from the Don's grasp.\nYou look around at the rolling hills and serene lochs, a small smile forms on your face as you contemplate your new life ahead.\nCongratulations, you have successfully escaped to Scotland!");
            Console.WriteLine($"You Beat the game with: £{Money} and {DaysLeft} Days left.");
            Console.ReadKey();
        }
        // --------------------------- JUNKYARD INTERACTIONS -------------------------------- \\
        static void JunkYard()
        {
            Console.WriteLine("You walk into the junkyard, its filled with old cars and scrap metal\n  (a) Scavange for scrap\n  (b) leave");
            string junkchoice = Console.ReadLine().ToLower();
            switch (junkchoice)
            {
                case "a":
                    Random scrapfind = new Random();
                    int whatyoufind = scrapfind.Next(1, 9);
                    switch (whatyoufind)
                    {
                        case 1: // radio found
                            Console.WriteLine("You scavenge the junkyard and find an old radio");
                            Inventory("Radio");
                            break;
                        case 2: // vase found
                            Console.WriteLine("You scavenge the junkyard and find an old vase");
                            Inventory("Vase");
                            break;
                        case 3: // old watch found
                            Console.WriteLine("You scavenge the junkyard and find an old wristwatch");
                            Inventory("Wristwatch");
                            break;
                        case 4: // gold coin found
                            Console.WriteLine("You scavenge the junkyard and find a shiny gold coin");
                            Inventory("Gold Coin" ,scrapfind.Next(1,3));
                            break;
                        case 5: // gun found
                            Console.WriteLine("You scavenge the junkyard and find an old pistol");
                            Inventory("Pistol");
                            break;
                        case 6: // Sneakers found
                            Console.WriteLine("You scavenge the junkyard and find an old pair of sneakers");
                            Inventory("Sneakers");
                            break;
                        case 7: // scrap found
                            Console.WriteLine("You scavenge the junkyard and find some scrap metal");
                            Inventory("Scrap", scrapfind.Next(1,10));
                            break;
                        case 8: // nothing found
                            Console.WriteLine("You scavenge the junkyard but find nothing of value");
                            Console.ReadKey();
                            JunkYard();
                            break;
                    }
                    if (whatyoufind != 8)
                    {
                        Console.WriteLine("You had a very productive time at the junk yard");
                    }
                    Actions--;
                    Console.ReadKey();
                    JunkYard();
                    break;
                case "b":
                    MainChoiceMenu();
                    break;
            }
        }
        static void DumbChoice()
        {
            Money -= 258;
            Console.WriteLine("- £258");
            Console.WriteLine("*You insert your ID*");
            Console.WriteLine("You pull out your ticket and swiftly board the train...");
            System.Threading.Thread.Sleep(20);
            Console.WriteLine("the train departs..");
            System.Threading.Thread.Sleep(200);
            Console.WriteLine($"after a long journey you arrive in scotland\nas you step off the train you hear a familiar voice *ayy {CharName} forget about our little deal?*");
            GAMEOVER("You Really tried to escape with your own ID?\nThe mafia have eyes everywhere...");
        }
        static void GoodChoice()
        {
            Money -= 258;
            Console.WriteLine("- £258");
            Console.WriteLine("*You insert the forged ID*");
            Console.WriteLine("You pull out your ticket and swiftly board the train...");
            System.Threading.Thread.Sleep(20);
            Console.WriteLine("the train departs..");
            System.Threading.Thread.Sleep(200);
            Ending2EscapeToScotland();
        }


        // --------------------------- MAIN CHOICE MENU (WHERE TO GO) -------------------------------- \\
        static void MainChoiceMenu()
        {
            Console.WriteLine("You look around to see whats' in your surroundings, you see:\n  (a) The Employment agency\n  (b) The Casino\n  (c) Some sketchy alleyways \n  (d) The Bank");
            if (Explored)
            {
                Console.WriteLine("  (e) Pawn shop\n  (f) Junkyard\n  (g) train station\nWhere would you like to go?");
            }
            else
            {
                Console.WriteLine("Or(e) would you like to explore the town ?\n Where would you like to go?"); ;
            }
            string Where2Go = Console.ReadLine().ToLower();
            switch (Where2Go)
            {
                case "a":
                    if (DayOfTheWeek[weekDay] == "Saturday" || DayOfTheWeek[weekDay] == "Sunday")
                    {
                        Console.WriteLine("You walk over to the employment agency only to see that it is closed on Weekends");
                        Console.ReadKey();
                    }
                    else
                    {
                        Employment();
                    }
                    break;
                case "b":
                    Console.WriteLine("You walk over to the casino and inside you see two main games:\n  (a) Slots\n  (b) Roulette\n\nWhat would you like to play?");
                    string GametoPlay = Console.ReadLine();
                    if (GametoPlay == "a")
                    {
                        Console.Clear();
                        Slots();
                    }
                    if (GametoPlay == "b")
                    {
                        Console.Clear();
                        Roulette();
                    }
                    break;
                case "c":
                    Alley();
                    break;
                case "d":
                    Bank();
                    break;
                case "e":
                    if (Explored)
                    {
                        PawnShop();
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("You decide to explore the town, walking down a few side streets and alleys you come across a small pawn shop, a junkyard and a train station");
                        Explored = true;
                        Console.ReadKey();
                        MainChoiceMenu();
                    }
                    break;
                case "f":
                    JunkYard();
                    break;
                case "g":
                    if (DayOfTheWeek[weekDay] == "wednesday")
                    {
                        Console.WriteLine("You walk over to the train station, *Purchase express ticket to scotland (Y/N)*");
                        string trainchoice = Console.ReadLine().ToLower();
                        if (trainchoice == "y")
                        {
                            if (Money < 258)
                            {
                                Console.WriteLine("You dont have enough money to buy the ticket");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("Insert ID:");
                                Console.ReadKey();
                                if (inventory.ContainsKey("Forged Bank ID"))
                                {
                                    Console.WriteLine("(a) your ID\n(b) Forged ID");
                                    string idchoice = Console.ReadLine().ToLower();
                                    if (idchoice == "a")
                                    {
                                        DumbChoice();
                                    }
                                    else if (idchoice == "b")
                                    {
                                        GoodChoice();
                                    }
                                }
                                else
                                {
                                    DumbChoice();
                                }
                            }
                        }
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("you walk over to the train station, you see the only train running this week is the wednesday train to scotland.\nFor £258 you can get an express ticket, \n*Maybe you can escape your debt in scotland*");
                        Console.ReadKey();
                    }

                    break;

            }
        }


        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // begin gameloop
            bool playing = true;
            while (playing)
            {
                StartMenu();
                Console.Clear();
                CharacterCreator();
                Console.Clear();
                StartScene();
                Console.Clear();
                DayCounter();
                MainChoiceMenu();
                Console.Clear();

            }
        }
    }
}