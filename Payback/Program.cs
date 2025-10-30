using System;
using System.Collections.Generic;
using System.Linq;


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
        public static int Day = 0;// daycounter starts at -1 so that when DayCounter() is called at start of game it becomes Day 0 (first day)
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

        // new cult membership flag
        public static bool CultMember = false;

        public static int HousesCleaned = 0;
        // --------------------------- SCENE AT START OF GAME -------------------------------- \\
        static void StartScene()
        {
            Console.WriteLine("⠀⡐⢀⠀⠐⠄⢐⠐⡀⡂⢐⠀⢀⢂⠐⡀⠢⠐⡀⢂⠈⠀⠂⠐⠀⠐⠀⠂⠀⠂⠀⠂⠀⠂⠀⠂⠀⠂⠐⠀⠂⠐⠀⠂⠐⠀⠂⠐⠀⠐⠀⠐⠀⠂⠐⠀⠂⠐⠀⠂⠀⠂⠀⠂⠀⠀⠠⠀⠄⠠⠀⠄⢀⠠⠀⠠⠠⠐⠠⠀⠠⠀⠄⢐\r\n⠠⠐⡀⠠⢈⠂⠐⡀⢂⢐⠠⠀⢀⠂⡐⠠⠑⡐⢀⠂⠌⠠⠐⡀⢐⠠⠀⢂⠀⡂⢀⠂⡐⠠⠀⠂⠠⠐⡐⡐⠠⡀⢂⠠⠀⢂⠀⡂⠠⠀⠄⠠⠀⠄⠠⠀⠄⠂⠠⠐⠀⠂⢁⠐⠀⠂⢁⠠⠀⡐⠀⠂⠠⠈⢐⠀⠂⢁⠐⠠\r\n⢀⠐⡀⠀⠐⠄⠨⠀⡂⢐⠀⠂⠀⡂⠂⡁⠅⢐⠠⠈⡐⢈⢀⠂⡐⠀⠅⠂⡐⠀⠂⢐⠀⠊⠀⠡⢡⠡⠒⢈⠂⡐⠀⠀⠁⠐⢀⠂⡈⠄⠨⠀⠌⢀⠂⢈⠀⠅⠐⠈⡀⢁⠠⠀⡁⢈⠀⠠⠐⠀⠈⠄⠂⠨⢀⠀⢐⠀⢐⠈\r\n⠀⡐⢀⠈⠨⠀⠌⡐⢀⠂⠌⠀⠐⡀⠡⠐⠈⡀⠐⡀⢂⠠⠀⡂⠄⠡⠈⠄⠐⡈⢈⠀⠄⢅⣬⣪⣐⢀⠡⡀⠂⠀⡀⢐⢀⠡⠀⠐⠀⠄⢁⠐⢈⠀⠄⠠⠐⢀⠈⡀⠀⠄⠀⢂⠠⠀⠄⢁⠠⠈⠠⠈⡀⠅⠠⠀⠄⢈⠀⢐\r\n⢀⠐⡀⠀⠨⠀⢂⠂⡂⠨⠐⠀⠐⡀⠡⢀⠁⠄⢂⠐⠠⠀⡁⠠⠐⠈⠠⠈⠠⠐⠠⠀⡪⣣⢗⣷⣻⣗⣗⢬⢪⢢⠪⡐⢔⠀⠂⠈⠠⢈⠀⠄⠐⢀⠁⡐⢀⠂⠠⠀⠂⢈⠠⠀⠂⡀⠂⠠⠀⠐⢀⠁⠠⠐⠈⠀⡐⠀⠌⢀\r\n⠀⠄⠠⠐⠈⠄⢂⠐⠠⠁⡂⠐⠀⠂⡈⢀⠐⠠⠀⢂⠐⠀⠄⠂⠠⠁⠄⠁⠄⢁⠨⠐⣝⢼⡹⣕⢟⠮⡪⡪⡪⡪⠊⠄⠡⠀⠅⠀⠌⠀⠄⠐⠈⡀⠄⠄⡀⠂⡀⠂⠁⡀⠄⠈⠄⠠⠈⢀⠠⠁⠠⢈⠐⢀⠡⠀⠄⠈⠄⠂\r\n⠐⠈⡀⠀⠨⠀⡐⢈⠠⠁⠄⠠⠀⡁⠄⢀⠂⠐⠈⡀⠄⠂⠐⠀⠂⠐⠈⠠⠈⡀⠨⢌⢮⢪⡺⡮⣯⣫⣪⡪⣺⢪⠅⠕⢈⠠⢈⠀⠄⢁⠐⠀⡁⠀⠄⠂⠀⠂⡀⠐⠀⠠⠀⠡⠈⡀⠈⢀⠠⠐⠈⡀⠄⠠⢀⠀⠄⠁⠄⠡\r\n⠀⠂⡀⠈⢀⠁⠄⠂⠐⠈⠠⠀⠠⠀⡐⠀⠠⠁⠠⠀⠄⢐⢀⠡⢀⠅⠐⡀⠂⠠⠲⢕⢜⡕⠗⠓⠆⢇⠢⠑⠅⠡⠐⠈⠀⠐⠠⠀⠂⠠⠀⡁⢀⠂⡐⠈⡀⢁⠀⠠⠈⠠⠈⢀⠂⠠⠈⠀⡀⠄⠁⠠⠐⠀⠄⠀⠂⢁⠐⠐\r\n⡀⢁⠀⠠⠀⠄⠂⢈⢈⣠⢁⢀⢀⢁⠠⢈⠐⡈⢐⠁⠌⠠⠐⡈⡀⠂⡁⠠⠈⠄⢫⢣⢓⢆⡁⢌⠀⠀⢀⡶⠀⠀⢀⠀⠄⢈⠐⠈⠀⠅⢁⠀⠠⠀⠄⠂⠐⢀⠐⠀⠂⠁⠐⠀⠄⡁⠄⠂⢀⠐⠀⠂⠠⠁⠐⠀⠂⡀⠂⠁\r\n⠠⠀⠂⢀⠨⠀⡈⢐⠄⡯⡂⡂⠀⢀⠂⡇⣆⢎⢔⠠⡁⡂⢅⠔⡄⢅⢂⠌⠨⢀⠱⣫⡊⡳⢽⠢⡅⡮⡳⡏⠌⠐⡀⠄⠂⠐⡈⠀⠅⡈⠄⠨⢀⠈⠄⠅⡁⢂⠠⠈⠀⠀⢁⠅⢑⢹⠄⠐⠀⠄⢁⠐⢀⠁⡈⠀⡐⠀⠄⠡\r\n⠀⠠⠁⠀⢀⠂⡀⢌⢪⢚⡜⠄⠠⠀⠠⠑⡕⣽⣣⡇⡗⡜⡦⡳⡘⢌⢎⢎⢎⠂⠄⠃⣇⢣⠂⢮⠏⠢⠯⠏⡊⠀⠠⠨⠀⢂⠐⢈⢐⠠⠨⢐⠐⢈⠀⢂⠐⢀⠀⡀⠀⠀⡂⢌⠢⢸⠠⠁⠀⢐⠀⡐⠀⠄⠠⠀⠄⠂⠠⠁\r\n⠈⠐⡀⠈⡀⠄⢀⠰⣹⢨⢮⠡⠀⠂⠀⢁⠊⡪⡳⡡⠣⡑⢌⠎⢌⠢⡑⠌⠢⠡⢁⠂⢪⢪⢪⢎⡪⡺⠨⠀⠀⠈⠠⠀⠅⠂⢀⠂⢂⠨⠐⠠⢈⠠⠐⠀⢂⠐⠠⠀⠀⠐⢠⢱⠨⠰⠅⠂⠁⠠⠀⡐⠈⡀⠐⠀⠄⢈⠐⠈\r\n⠀⠁⠀⠁⠀⠄⠂⢨⡺⠬⡹⠀⠐⠀⠀⡀⡐⠈⢐⠈⡐⢈⠢⠑⠁⠂⠂⠁⠈⠀⠁⢀⠈⡆⡇⡇⠂⡠⠡⠑⠈⠀⠄⠐⢀⠡⠀⠌⠀⠄⠂⠂⠠⠀⠐⠈⢀⠠⠀⠀⠀⠐⢘⢜⠅⢅⢵⠁⠄⠀⡁⢀⠂⠠⠈⢀⠐⠀⠄⢈\r\n⠀⠐⠀⡀⠐⠀⠂⢸⠨⢱⠨⠐⠈⠀⠀⢀⠀⠁⠂⠀⠄⠀⡀⠠⠀⠂⠀⠄⠀⠈⠠⠀⠐⣿⡢⠪⡰⡱⣣⠳⡐⠅⡀⡂⠄⠂⠀⠀⠀⠀⠀⠀⠀⠀⠁⠈⠀⠀⠀⢀⠀⠈⠠⡃⡁⢐⠊⠄⢂⠠⠐⠀⠄⠁⠄⠀⡐⠀⠂⠠\r\n⠀⡈⠀⠀⢀⠁⡀⢸⠈⣐⠌⢀⠀⠁⢀⠐⢀⠁⢈⠀⠄⠂⠀⠄⠀⠀⠄⠀⠠⠈⡀⠄⠁⣿⣿⣮⡈⠏⠢⡁⢂⠅⠂⡠⢊⠄⠀⠀⠀⠀⠀⠀⡀⠄⠀⢀⠀⠄⠈⠀⠀⢀⠁⠆⠐⠨⠅⠁⠠⠀⠀⠂⢈⠀⠂⠀⠄⠂⠁⠐\r\n⠀⠠⠐⠈⠀⡀⠀⡐⡁⠔⠄⢀⠀⠀⠄⠐⠀⠄⠀⠄⠠⠐⠀⠄⠂⠀⢀⠀⠂⠠⠀⠠⢀⢹⣷⣿⣿⢶⠠⠠⠄⢄⢂⠢⠡⠀⠀⠀⠈⠀⠀⠁⠀⠀⠀⠀⠀⠀⡀⠀⠄⠀⠄⡃⠁⣐⠁⠀⠡⠀⢁⠈⠀⠄⠁⢀⠐⠀⡁⢈\r\n⠀⠄⠀⠀⠐⠀⠠⢐⠀⠭⠀⠀⠀⢀⠁⢈⠀⠂⠐⠀⠄⠀⠂⠠⠀⠀⡀⠀⠁⠀⠌⠀⠄⠨⣿⡗⠋⠀⠀⡂⠀⠀⠑⢌⠪⡀⠀⠄⠂⠀⠀⠀⠀⠀⠄⠈⠀⠂⠀⠀⡀⠀⡀⠨⠀⠢⠐⠈⠐⠈⢀⠀⠂⠐⠈⠀⠀⠄⠐⢀\r\n⠀⠠⠀⠁⢈⠀⠄⠐⡀⢨⠀⠀⡀⠂⠀⠄⠀⡁⠀⡁⢀⠈⢀⠂⠀⡀⠀⡈⢀⠁⠀⠂⡀⠂⢏⢠⡥⣌⡄⠄⠀⠠⠀⠌⡨⠂⠀⠀⠀⠀⠈⠀⠀⠁⠀⠠⠐⠀⠀⠄⠀⠀⠀⠀⠀⢍⠀⠀⠡⠐⠀⢀⠈⠄⠂⠈⠠⠐⠈⡀\r\n⠐⠀⠀⠄⠠⠀⠄⠐⠠⠐⡂⢀⠐⠈⠀⠄⠂⠀⠠⠀⡀⠄⠠⠐⠀⠀⠀⠄⢀⠀⡁⠠⠀⠐⣹⢿⠯⡳⠁⠀⡀⠈⠌⠨⡠⡁⢀⠐⠈⠀⠀⠁⠀⠈⢀⠠⠀⠐⠀⠀⠄⠁⠀⢀⠁⠀⠀⠠⠁⠐⠈⠀⠠⠐⢀⠐⢀⠐⠀⠐\r\n⢀⠐⠀⠀⠐⡀⠠⠀⠅⠨⠄⠄⠂⡀⠁⡀⠄⠈⠀⠄⠀⠠⠀⠂⠐⠈⠀⠀⠂⢀⠠⠀⠂⠀⢿⠝⡰⠁⠀⠂⠀⢀⠡⠡⣯⢇⠀⠀⢀⠠⠈⠀⠀⡈⠀⠀⠀⠄⠀⠄⠀⢀⠐⠀⠀⠀⠁⠀⡁⠐⠀⢁⠀⠠⠀⠠⠀⠄⠂⠁\r\n⠀⠀⢀⠈⠀⠄⠀⠠⢈⠠⠀⡀⠄⠀⠀⡀⠀⠐⠀⠀⠁⠄⠂⠈⠠⠐⠀⠁⡈⠀⡀⠄⠈⠀⠏⡢⣝⠀⡁⠄⠁⠀⠄⣹⣽⢅⠀⠐⠀⠀⡀⠄⠀⠀⣀⣐⠤⠀⠀⠀⢀⠀⠀⠀⠠⠈⠀⠄⠀⠄⠁⠠⠀⠅⢀⠂⠁⠠⠀⠐\r\n⠂⡀⠀⡀⠐⠀⡈⠄⠂⠀⠄⢀⠠⠀⠂⠀⠀⠀⢀⠈⢀⠠⠀⢁⠠⠀⠐⢀⠠⠀⠄⢀⠈⢀⢑⢮⡃⠠⠀⠄⠐⠀⠂⣷⣻⡠⠀⠀⠂⠁⠀⠀⢴⠹⢀⠂⠕⠀⠀⠂⠀⠀⠠⠈⢀⠐⠈⢀⠐⠀⡈⠠⠐⠈⠀⠈⠈⡀⠄⠀\r\n⡁⠄⠀⠀⠀⡁⠠⠐⠀⢁⠠⠀⢀⠠⠀⠀⡀⠂⠀⠀⠀⢀⠠⠀⠠⠀⠁⠀⡀⠄⠂⠀⡀⠄⢫⢳⡃⠀⠄⠀⠠⠀⢘⣾⡗⠕⡀⠁⡀⠐⠈⠀⠂⠀⠀⠀⠀⠀⠀⠀⠀⠐⠀⠂⠠⠐⠈⠀⠀⠄⠀⠀⠀⠐⠈⠀⢁⠀⠀⠀\r\n⠀⠄⢁⢀⠁⠄⠂⠐⠈⠀⠀⢀⠀⠀⠀⠄⠀⠀⠀⡀⠁⠀⠀⠠⠀⠐⠈⠀⠀⡀⠄⠂⠀⢀⢞⢹⠀⠁⠠⠈⢀⠠⢸⢷⢉⠄⣆⠀⢀⠀⠂⠀⠐⠈⠀⠀⠂⠀⠐⠀⠀⠂⠁⠐⢀⠐⢀⠈⠠⠀⠐⠈⠀⠂⠀⠂⠠⠈⠀⠐\r\n⠀⠀⠠⠀⠐⠀⠂⠐⠀⠈⠀⢀⠀⠀⠁⠀⠀⠀⠀⠀⢀⠈⠀⠠⠐⠀⠐⠈⠀⠀⡀⠠⠐⠐⡕⡷⠁⠈⠀⠄⢀⠀⣾⣻⢘⠌⡲⠀⠀⡀⠄⠀⠄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠂⠐⠀⠀⠀⡀⠄⠐⠀⠂⠀⠂⠐⠀⠐⠈⠀⠀\r\n⠈⠀⠂⠐⠈⢀⠂⠁⠠⠁⠐⠀⡀⠄⠂⠠⠀⣀⠄⠁⠀⢀⡰⣜⢽⠹⠹⠝⡝⡖⠠⢀⠀⠂⡀⠍⠀⠈⠀⠐⠀⠀⡃⢐⣀⢦⢫⠂⠁⠀⣀⢔⡴⡢⠠⡂⠈⠀⢀⣐⣀⣂⡠⠀⠂⠈⠀⡀⠠⠐⠀⠈⠀⠄⠂⠀⠀⠀⠐⠈\r\n⠐⠈⠀⠂⠁⡀⠄⠈⡀⠐⠈⠀⡀⠠⢠⣶⡟⠩⡉⢤⢲⢳⢙⠊⠙⠙⠝⡙⡒⠖⠈⡀⠌⡀⠄⣕⠠⠈⠀⠄⠂⢀⠐⠨⠠⠁⠄⣢⢺⠹⠘⢀⢦⢓⠙⡀⠡⠑⠑⡐⡨⡙⢽⡳⣄⠀⠁⠀⠀⢀⠀⠁⠀⠀⠀⠀⠐⠀⠠⠀\r\n⠂⠈⠀⠠⠀⢀⠀⠄⠀⢀⠁⠂⢀⠠⠀⡌⠠⢀⠠⠀⡁⠄⠠⠐⠈⢀⠀⡁⠄⠂⠂⠚⠒⠵⡓⡳⢝⢪⡋⡍⣊⠕⠗⡳⠲⠞⠦⠤⠬⡤⡭⣄⢁⠠⠐⠀⠠⠀⠄⠠⢀⠈⡀⠠⠀⠂⡀⠂⠐⡀⠄⠂⠁⠈⡀⠀⡁⠐⠈⠠\r\n⠀⡀⡀⡀⠠⠐⢀⢀⠀⢂⠠⠀⠄⠠⠱⣝⠔⠠⠀⠌⡐⡡⠨⠠⢈⠠⠀⠄⡀⠂⠐⢀⠁⠐⡀⠠⠀⠠⠀⠠⠀⠄⠄⠠⢀⠠⠀⡀⠁⡁⠅⠂⠢⠤⡢⡌⠄⠂⠐⠀⠄⠠⠐⢈⠈⢀⠀⠈⠀⠀⡀⠄⠈⠀⡀⠄⠀⡀⠂⠐\r\n⢢⡠⣠⡠⣐⢄⢄⢄⢄⢄⢄⢄⢄⢄⡑⡑⢌⢢⠠⡨⠠⡂⢅⠌⡄⢄⠌⡄⢄⠌⢄⠄⠄⠅⢎⢎⢂⠄⠄⢄⠠⣀⢌⣊⠢⡢⡑⠠⡐⠠⠠⡁⠅⡐⠠⠠⡐⢠⠠⠡⠠⡂⠌⢔⠨⡀⢄⠄⡅⢄⠄⡄⢄⠢⠠⡠⢠⠠⢄⠢\r\n⠁⠈⠐⠈⠈⠈⠈⠈⠈⠐⠁⠌⠐⠐⠈⠈⠄⠡⠈⠐⠁⠌⠠⠁⠌⠀⠁⠂⠁⠌⠐⠈⠌⠨⠐⠀⠂⠨⠈⠠⠁⠂⠁⠂⠁⠂⠈⠂⠂⠡⠁⠄⠡⠀⠅⠡⠐⠠⠈⠈⠐⠀⠑⠐⠐⠐⠐⠀⠂⠐⠐⠈⠠⠁⠅⠂⠁⠌⠐⠈\r\n⠀⠂⠀⠐⠀⠐⠀⠈⠀⠐⠀⠀⢀⠀⠠⠀⠀⠀⡀⠄⠀⠀⠀⠀⠀⠀⠂⠀⠀⠀⢀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠂⠀⠂⠀⠠⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠐⠀⠐⠀⠀⠀⠀⢀⠀⠠⠀⠀⢀⠀⠀⠀⠀⠀⠀⠀⢀\r\n⠀⠀⠈⠀⠀⠀⠂⠈⠀⠀⡀⠈⠀⠀⠀⠀⠀⠁⠀⠀⠀⠈⠀⠈⠀⠀⡀⠀⠁⠀⠀⠀⠀⠂⠀⠈⠀⠈⠀⠀⠁⠀⠁⠀⠀⡀⠀⡀⠀⠀⠀⠂⠈⠀⠀⠂⠀⠂⠀⠀⡀⠀⠀⠀⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠁⠀⠈⠀⠀");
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
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            Environment.Exit(0); // ensure the game stops after game over
        }
        // --------------------------- GAME TITLE SCREEN -------------------------------- \\
        static void StartMenu()
        {
            Console.Clear();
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
            // return to main choice menu (don't restart the title screen)
            MainChoiceMenu();
        }
        // --------------------------- EMPLOYMENT AGENCY SELECTION -------------------------------- \\
        static void Employment()
        {
            Console.Clear();
            Console.WriteLine("You walk over to the employment agency, you look at the currently available jobs and their requirements, the available jobs are:");
            Console.WriteLine("  (a) Housekeeper - no requirements - £50 per House cleaned");
            Console.WriteLine("  (b) Bank Cashier - Need people skills; interview required - £100/h 9h working day (requires forged employment documents)");
            Console.WriteLine("  (c) Bank Cleaner - Night work - Need prior employment details and Cleaning experience (requires forged bank ID and prior housekeeper experience)");
            Console.WriteLine("  (d) Planning Office worker - requires prior office employment (requires forged employment documents)");
            Console.WriteLine("\nWhich job would you like to view/apply for? (a/b/c/d) or (x) to exit");
            string jobChoice = Console.ReadLine().ToLower();

            switch (jobChoice)
            {
                case "a":
                    Console.Clear();
                    HKeeper();
                    break;
                case "b":
                    Console.Clear();
                    Cashier();
                    break;
                case "c":
                    Console.Clear();
                    BankCleaner();
                    break;
                case "d":
                    Console.Clear();
                    Planner();
                    break;
                default:
                    Console.WriteLine("You leave the employment agency.");
                    Console.ReadKey();
                    break;
            }
        }
        // --------------------------- HOUSEKEEPER JOB -------------------------------- \\
        static void HKeeper()
        {
            Console.Clear();
            if (!HouseKeeperInterview)
            {
                Console.WriteLine("Welcome to the housekeeper position!\nIt is a simple job — you clean people's houses for £50 each.\nThere is a small minigame to simulate cleaning: find and remove all dirty spots on a 3x3 grid before you run out of actions.");
                Console.WriteLine("Rules:");
                Console.WriteLine("- Starting the house clean consumes 1 Action.");
                Console.WriteLine("- Inside the minigame you have a local amount of cleaning attempts (separate from daily Actions).");
                Console.WriteLine("- Successful clean removes a dirty tile; some attempts can fail.");
                Console.WriteLine("- Finish the house to earn £50.");
                HouseKeeperInterview = true;
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Housekeeper Menu:\n(a) Clean a house\n(b) Check houses cleaned / progress\n(c) Exit");
                string input = Console.ReadLine().ToLower();
                switch (input)
                {
                    case "a":
                        if (Actions <= 0)
                        {
                            Console.WriteLine("You are out of actions for today. Come back tomorrow.");
                            Console.ReadKey();
                            return;
                        }

                        // start minigame (minigame will use its own local attempts).
                        CleanHouseMinigame();
                        return; // after cleaning return to where HKeeper was called from (Employment or main menu)
                    case "b":
                        Console.WriteLine($"Houses cleaned so far: {HousesCleaned}");
                        Console.WriteLine($"Money: £{Money}");
                        Console.WriteLine($"Actions left today: {Actions}");
                        Console.ReadKey();
                        break;
                    case "c":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        // Minigame for cleaning a house.
        // Starting the minigame consumes 1 global Action (applied after the minigame finishes).
        // The minigame itself uses localActions for attempt management, and does NOT touch global Actions during play.
        static void CleanHouseMinigame()
        {
            Console.Clear();
            var rnd = new Random();
            int dirtCount = rnd.Next(3, 7); // 3..6 dirty spots
            bool[] dirty = new bool[9];
            // place dirtCount random dirty tiles
            var indices = Enumerable.Range(0, 9).OrderBy(x => rnd.Next()).Take(dirtCount).ToArray();
            foreach (var i in indices) dirty[i] = true;

            // local actions for the minigame (the player can attempt multiple scrubs per house)
            int localActions = Math.Max(3, dirtCount + 1); // flexible internal attempts

            Console.WriteLine("You arrive at a house. Time to clean!");
            Console.WriteLine($"There are {dirtCount} dirty spots. You have {localActions} cleaning attempts to finish the job.");
            Console.WriteLine("Starting this job will consume 1 global Action when the job ends (or if you quit).");
            Console.WriteLine("Press any key to begin...");
            Console.ReadKey();

            while (dirty.Any(d => d) && localActions > 0)
            {
                // show grid (1-9), D = dirty, . = clean
                Console.Clear();
                Console.WriteLine("House grid (select tile to clean, 1-9). D = dirty, . = clean");
                for (int i = 0; i < 9; i++)
                {
                    string display = dirty[i] ? "D" : ".";
                    Console.Write($"[{i + 1}:{display}]");
                    if ((i + 1) % 3 == 0) Console.WriteLine();
                }

                Console.WriteLine($"\nLocal cleaning attempts left: {localActions} | Global Actions remaining: {Actions} | Money: £{Money}");
                Console.Write("Choose a tile to clean (1-9) or (q) to stop: ");
                string choice = Console.ReadLine().ToLower();
                if (choice == "q")
                {
                    Console.WriteLine("You stop cleaning and leave the house.");
                    Console.ReadKey();
                    break;
                }

                if (!int.TryParse(choice, out int tile) || tile < 1 || tile > 9)
                {
                    Console.WriteLine("Invalid tile. Try again.");
                    Console.ReadKey();
                    continue;
                }

                int idx = tile - 1;

                if (!dirty[idx])
                {
                    Console.WriteLine("That spot is already clean. You wasted some energy.");
                    localActions--;
                    Console.ReadKey();
                    continue;
                }

                // perform cleaning attempt using localActions only
                localActions--;

                int roll = rnd.Next(100);
                if (roll < 70) // 70% success
                {
                    dirty[idx] = false;
                    Console.WriteLine("You scrub hard and the dirt comes off! Spot cleaned.");
                }
                else
                {
                    Console.WriteLine("You struggle with that stain. It won't come off this time.");
                    // cosmetic: on fail, 20% chance the stain spreads (turn another clean tile dirty)
                    int spread = rnd.Next(100);
                    if (spread < 20)
                    {
                        var cleanIndices = Enumerable.Range(0, 9).Where(i => !dirty[i]).ToArray();
                        if (cleanIndices.Length > 0)
                        {
                            int pick = cleanIndices[rnd.Next(cleanIndices.Length)];
                            dirty[pick] = true;
                            Console.WriteLine("Oh no — the dirt spread to another spot!");
                        }
                    }
                }

                Console.ReadKey();
            }

            // apply cost of starting the job: consume one global action now
            Actions--;

            // evaluate results
            if (!dirty.Any(d => d))
            {
                // house cleaned!
                HousesCleaned++;
                Money += 50;
                Console.WriteLine($"You finished the house! +£50\nYou have cleaned {HousesCleaned} house(s).");
            }
            else
            {
                Console.WriteLine("You couldn't clean the whole house this time. Come back and try again.");
            }
            Console.ReadKey();

            // reward/bonus when reaching milestones
            if (HousesCleaned >= 5 && !JobsCompleted["Hkeeper"])
            {
                JobsCompleted["Hkeeper"] = true;
                Console.WriteLine("Great job — you've proven your reliability! The employment agency will now consider you for more stable opportunities.");
                Console.ReadKey();
            }
        }

        // --------------------------- CASHIER (improved with minigame and documents requirement) -------------------------------- \\
        static void Cashier()
        {
            Console.Clear();
            Console.WriteLine("Bank Cashier - £100 per hour (9h working day). Interview required.");
            Console.WriteLine("(Requires forged employment documents to apply/work.)");

            if (!inventory.ContainsKey("Forged Employment Documents"))
            {
                Console.WriteLine("You need forged employment documents to apply for this job. Visit the forger in the alleyway.");
                Console.ReadKey();
                return;
            }

            if (!CashierInterview)
            {
                Console.WriteLine("Would you like to take the interview now? (y/n)");
                string ans = Console.ReadLine().ToLower();
                if (ans == "y")
                {
                    // simple interview: random pass chance
                    var rnd = new Random();
                    int passChance = 75; // with forged documents you have a better chance
                    int roll = rnd.Next(100);
                    if (roll < passChance)
                    {
                        CashierInterview = true;
                        Console.WriteLine("You passed the interview! You can now work as a cashier.");
                    }
                    else
                    {
                        Console.WriteLine("You failed the interview. Try again later.");
                    }
                    Console.ReadKey();
                }
                else return;
            }

            if (CashierInterview)
            {
                Console.WriteLine("Do you want to work a cashier shift now? (Consumes 1 Action, runs a quick minigame for pay) (y/n)");
                string work = Console.ReadLine().ToLower();
                if (work == "y")
                {
                    if (Actions <= 0)
                    {
                        Console.WriteLine("You're out of actions for today.");
                        Console.ReadKey();
                        return;
                    }

                    // run minigame which uses local attempts internally; consume one global Action after it finishes
                    CashierMinigame();
                    // mark job completed if they ever earn some money from it
                    if (!JobsCompleted["Cashier"] && Money > 0)
                    {
                        JobsCompleted["Cashier"] = true;
                    }
                }
            }
        }

        // Cashier minigame: serve 3 customers, give correct change.
        // Minigame uses localAttempts (customers) and does NOT decrement global Actions per customer.
        // A single global Action is consumed once the minigame completes (inside this function).
        static void CashierMinigame()
        {
            var rnd = new Random();
            int customers = 3;
            int correct = 0;
            int earned = 0;

            Console.Clear();
            Console.WriteLine("Cashier Shift: Serve 3 customers by entering the correct change when prompted.");
            Console.WriteLine("You have a local set of attempts for this shift (3 customers). Starting this shift will consume 1 global Action when the shift ends.");
            Console.WriteLine("Press any key to start...");
            Console.ReadKey();

            int localAttempts = customers;
            for (int c = 0; c < customers; c++)
            {
                if (localAttempts <= 0) break;

                int cost = rnd.Next(5, 51); // £5..£50
                int paid = cost + rnd.Next(1, 51); // paid > cost
                Console.Clear();
                Console.WriteLine($"Customer {c + 1}: Cost £{cost}. Customer hands you £{paid}.");
                Console.Write("Enter the change to give back: £");
                string input = Console.ReadLine();
                int changeGiven;
                if (!int.TryParse(input, out changeGiven))
                {
                    Console.WriteLine("Invalid input — customer leaves upset.");
                }
                else
                {
                    if (changeGiven == (paid - cost))
                    {
                        Console.WriteLine("Correct change. Good service!");
                        correct++;
                    }
                    else
                    {
                        Console.WriteLine($"Wrong. Correct change was £{paid - cost}.");
                    }
                }

                localAttempts--;
                Console.WriteLine($"Local attempts left: {localAttempts}");
                Console.ReadKey();
            }

            // compute pay
            if (correct >= 2)
            {
                earned = 100;
            }
            else
            {
                // partial pay per correct customer
                earned = (int)Math.Round(100.0 * (correct / (double)customers));
            }

            Money += earned;

            // consume exactly 1 global Action for this shift (now that the minigame finished)
            Actions--;

            Console.WriteLine($"Shift finished. Correct answers: {correct}/{customers}. You earned £{earned}.");
            Console.ReadKey();
        }

        // --------------------------- BANK CLEANER (requires forged bank ID and prior housekeeper experience) -------------------------------- \\
        static void BankCleaner()
        {
            Console.Clear();
            Console.WriteLine("Bank Cleaner - Night shifts - £60/h. Requires prior experience and forged bank ID.");

            if (!inventory.ContainsKey("Forged Bank ID"))
            {
                Console.WriteLine("You need a forged bank ID to be hired as a bank cleaner. Visit the forger in the alleyway.");
                Console.ReadKey();
                return;
            }

            // require prior housekeeper experience (HousesCleaned > 0 or Hkeeper job completed)
            if (HousesCleaned <= 0 && !JobsCompleted["Hkeeper"])
            {
                Console.WriteLine("You need prior cleaning experience. Do some housekeeper jobs first.");
                Console.ReadKey();
                return;
            }

            if (!BankCleanerInterview)
            {
                Console.WriteLine("You meet with the night supervisor. Quick question: are you okay working nights and following instructions? (y/n)");
                string ans = Console.ReadLine().ToLower();
                if (ans == "y")
                {
                    BankCleanerInterview = true;
                    Console.WriteLine("Supervisor: Alright, you're hired for night shifts.");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("Supervisor: We need reliable workers. Come back if you change your mind.");
                    Console.ReadKey();
                    return;
                }
            }

            Console.WriteLine("Do you want to take a night shift now? (Consumes 1 Action, pays £60) (y/n)");
            string takeShift = Console.ReadLine().ToLower();
            if (takeShift == "y")
            {
                if (Actions <= 0)
                {
                    Console.WriteLine("You're out of actions for today.");
                    Console.ReadKey();
                    return;
                }

                BankCleanerMinigame();
            }
        }

        // Bank cleaner minigame: 3 quick decisions. Choose the quietest cleaning tool for each situation.
        // If player picks >=2 correct, full pay; otherwise partial.
        // Minigame uses local attempts and consumes 1 global Action at the end (handled here).
        static void BankCleanerMinigame()
        {
            var rnd = new Random();
            var scenarios = new[]
            {
                new {Text = "A marble floor that's noisy when mopped - which tool is quiet and effective? (a) Bucket & Mop (b) Vacuum (c) Dry rag", Correct = 'a'},
                new {Text = "A metallic grate that clanks when hit - which approach is least noisy? (a) Hammer (b) Soft brush (c) Drain snake", Correct = 'b'},
                new {Text = "A hallway with echo — best way to clean without making noise? (a) Loud floor scrubber (b) Microfiber cloth (c) Drumming on rail)", Correct = 'b'}
            };

            int correct = 0;
            int required = 3;
            Console.Clear();
            Console.WriteLine("Night shift: Make quiet choices to avoid waking security.");
            Console.WriteLine("You have 3 local checks to pass. Starting the shift will consume 1 global Action when it finishes.");
            Console.WriteLine("Press any key to begin...");
            Console.ReadKey();

            foreach (var s in scenarios.OrderBy(x => rnd.Next()))
            {
                Console.Clear();
                Console.WriteLine(s.Text);
                Console.Write("Your choice: ");
                var ans = Console.ReadLine();
                char picked = string.IsNullOrEmpty(ans) ? ' ' : ans.ToLower()[0];
                if (picked == s.Correct)
                {
                    Console.WriteLine("Good quiet choice.");
                    correct++;
                }
                else
                {
                    Console.WriteLine("That was noisy...");
                }
                Console.ReadKey();
            }

            // determine pay
            int earned;
            if (correct >= 2) earned = 60;
            else earned = (int)Math.Round(60.0 * (correct / (double)required));

            Money += earned;

            // consume exactly 1 global Action for this shift (minigame finished)
            Actions--;

            Console.WriteLine($"Night shift ended. Quiet choices: {correct}/{required}. Earned £{earned}.");
            Console.ReadKey();

            if (!JobsCompleted["Cleaner"] && earned > 0) JobsCompleted["Cleaner"] = true;
        }

        // --------------------------- PLANNER (requires forged employment documents) -------------------------------- \\
        static void Planner()
        {
            Console.Clear();
            Console.WriteLine("Planning Office worker - requires prior office employment.");
            Console.WriteLine("(Requires forged employment documents to be considered.)");

            if (!inventory.ContainsKey("Forged Employment Documents"))
            {
                Console.WriteLine("You need forged employment documents to apply for this role. Visit the forger in the alleyway.");
                Console.ReadKey();
                return;
            }

            if (!PlannerInterview)
            {
                Console.WriteLine("Would you like to take the planner evaluation now? (y/n)");
                string ans = Console.ReadLine().ToLower();
                if (ans == "y")
                {
                    // simple evaluation with a small minigame
                    var passed = PlannerEvaluation();
                    if (passed)
                    {
                        PlannerInterview = true;
                        Console.WriteLine("You completed the evaluation successfully. You're eligible to do planning tasks.");
                    }
                    else
                    {
                        Console.WriteLine("You didn't pass the evaluation. Practice and try again later.");
                    }
                    Console.ReadKey();
                }
                else return;
            }

            if (PlannerInterview)
            {
                Console.WriteLine("Do you want to do some planning work now? (Consumes 1 Action, runs a short minigame that pays £80 on success) (y/n)");
                string doWork = Console.ReadLine().ToLower();
                if (doWork == "y")
                {
                    if (Actions <= 0)
                    {
                        Console.WriteLine("You're out of actions for today.");
                        Console.ReadKey();
                        return;
                    }

                    bool success = PlannerMinigame();
                    // consume the single global Action now that the minigame finished
                    Actions--;
                    if (success)
                    {
                        Money += 80;
                        JobsCompleted["Planner"] = true;
                        Console.WriteLine("+£80 for completing planning work.");
                    }
                    else
                    {
                        Console.WriteLine("Your planning paper was rejected. No pay this time.");
                    }
                    Console.ReadKey();
                }
            }
        }

        // Planner evaluation: short logic puzzle (3 questions). Pass >=2 to qualify.
        static bool PlannerEvaluation()
        {
            int correct = 0;
            Console.Clear();
            Console.WriteLine("Planner Evaluation: Answer 3 quick logic questions. Type the number/letter of your answer.");
            Console.WriteLine("Q1) If plot A is larger than B, and B is larger than C, which is smallest? (a) A (b) B (c) C");
            if (Console.ReadLine().ToLower().StartsWith("c")) correct++;

            Console.WriteLine("Q2) You must schedule 3 tasks in order: design, review, approve. Which comes second? (a) design (b) review (c) approve");
            if (Console.ReadLine().ToLower().StartsWith("b")) correct++;

            Console.WriteLine("Q3) If zone zoning requires 2 exits for every 10 apartments, how many exits for 25 apartments? (a) 4 (b) 5 (c) 6");
            if (Console.ReadLine().ToLower().StartsWith("b")) correct++;

            Console.WriteLine($"You answered {correct}/3 correctly.");
            return correct >= 2;
        }

        // Planner minigame: reorder shuffled tasks quickly (not timed, but correctness matters).
        static bool PlannerMinigame()
        {
            Console.Clear();
            Console.WriteLine("Planning Task: Put the following steps in correct order by entering their numbers separated by spaces.");
            Console.WriteLine("Steps: 1) Draft plan  2) Public consultation  3) Finalize approvals  4) Internal review");
            var rnd = new Random();
            var shuffled = new[] { 1, 2, 3, 4 }.OrderBy(x => rnd.Next()).ToArray();
            Console.WriteLine("Shuffled sequence (enter original step numbers in correct order):");
            Console.WriteLine(string.Join(" ", shuffled.Select(i => $"[{i}]")));
            Console.Write("Your order (e.g. '1 4 2 3'): ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) return false;
            var parts = input.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 4) return false;
            int[] picked = new int[4];
            for (int i = 0; i < 4; i++)
            {
                int v;
                if (!int.TryParse(parts[i], out v)) return false;
                picked[i] = v;
            }

            // correct logical order: Draft plan (1) -> Internal review (4) -> Public consultation (2) -> Finalize approvals (3)
            var correctOrder = new[] { 1, 4, 2, 3 };
            bool ok = picked.SequenceEqual(correctOrder);
            Console.WriteLine(ok ? "Nice sequencing." : "Order is incorrect.");
            return ok;
        }

        // --------------------------- SLOT MACHINE -------------------------------- \\
        static void Slots()
        {
            Console.Clear();
            Console.WriteLine("Welcome to the slot machine, how much would you like to spend?");
            if (!int.TryParse(Console.ReadLine(), out int bet))
            {
                Console.WriteLine("Invalid amount.");
                Console.ReadKey();
                return;
            }

            if (bet > Money || SlotsActions <= 0)
            {
                Console.WriteLine("sorry you cannot bet what you dont have! OR you are out of spins today, Come back tomorrow");
                Console.ReadKey();
                return;
            }

            bool playingSlots = true;
            string[] s = { "🍒", "💎", "7" };
            var val = new double[] { 2, 5, 20 }; // payout multipliers
            var r = new Random();

            while (playingSlots)
            {
                Console.Clear();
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
        }
        // --------------------------- ROULETTE WHEEL -------------------------------- \\
        static void Roulette()
        {
            Console.Clear();
            Console.WriteLine("Welcome to Roulette! How much would you like to bet?");
            if (!int.TryParse(Console.ReadLine(), out int bet))
            {
                Console.WriteLine("Invalid amount.");
                Console.ReadKey();
                return;
            }

            if (bet > Money || RouletteActions <= 0)
            {
                Console.WriteLine("Sorry, you cannot bet what you don't have!");
                Console.ReadKey();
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
                    break;
                }

                Console.WriteLine($"Balance: £{Money}");
                Console.WriteLine("Would you like to continue? (enter to spin again, x to exit)");
                string cont = Console.ReadLine().ToLower();
                if (cont == "x") playingRoulette = false;
            }
        }
        // --------------------------- ALLEYWAY INTERACTIONS -------------------------------- \\
        static void Alley()
        {
            Console.Clear();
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
                    Console.Clear();
                    Console.WriteLine("You walk straight down the alleyway, when you reach the end there is a shady guy \n(a) Interract \n(b) Leave");
                    string shadyguy = Console.ReadLine();
                    switch (shadyguy)
                    {
                        case "a":
                            if (!CookingDOCUMENTS && !CookingID)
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
                                            Console.ReadKey();
                                        }
                                        else
                                        {
                                            Money -= 50;
                                            Console.WriteLine("- £50");
                                            Console.WriteLine("Come back Tomorrow and they'll be done.");
                                            Console.ReadKey();
                                            DayStartedDOCUMENTS = Day;
                                            CookingDOCUMENTS = true;
                                        }
                                        break;
                                    case "b":
                                        Console.WriteLine("I can get you an all access ID for the bank, But itll cost £200, Itll also double as an ID you can use as your legal ID");
                                        Console.ReadKey();
                                        if (Money < 200)
                                        {
                                            Console.WriteLine("You dont Have that much though.");
                                            Console.ReadKey();
                                        }
                                        else
                                        {
                                            Money -= 200;
                                            Console.WriteLine("- £200");
                                            Console.WriteLine("Come back in 2 days and that'll be ready for you");
                                            Console.ReadKey();
                                            DayStartedID = Day;
                                            CookingID = true;
                                            Alley();
                                        }
                                        break;

                                }
                            }
                            else
                            {
                                if (CookingDOCUMENTS == true && Day >= DayStartedDOCUMENTS + 1)
                                {
                                    Console.WriteLine("I have your employment Documents for you");
                                    Inventory("Forged Employment Documents");
                                }
                                if (CookingID == true && Day >= DayStartedID + 2)
                                {
                                    Console.WriteLine("I have your Bank ID for you");
                                    Inventory("Forged Bank ID");
                                }
                                Console.ReadKey();
                            }
                            break;

                    }
                    break;
                case "c":
                    Console.Clear();
                    Console.WriteLine("You walk Right down the alleyway and come to a door guarded by 2 Beefy men, who you recognise as the Don's Goons\nGoon 1: *Do you have the money?* \n(a) Yes \n(b) Some of it \n(c) No");
                    string GiveDonHisMoney = Console.ReadLine();
                    switch (GiveDonHisMoney)
                    {
                        case "a":
                            if (Money < 10000)
                            {
                                Console.WriteLine($"Goon 2: *Nice Try Buddy, You only have £{Money}*");
                                Console.ReadKey();
                            }
                            else
                            {
                                Console.WriteLine("Goon 2: Good, The Don will be happy.");
                                Ending1PayDon();
                            }
                            break;
                        case "b":
                            Console.WriteLine("Goon 2: Come back when you have it all");
                            Console.ReadKey();
                            break;
                        case "c":
                            Console.WriteLine("Goon 2: Come back when you have it");
                            Console.ReadKey();
                            break;
                    }
                    break;
                case "d":
                    return;
            }
        }

        // --------------------------- BANK INTERACTIONS -------------------------------- \\
        static void Bank()
        {
            Console.Clear();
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
        }
        // --------------------------- CULT INITIATION -------------------------------- \\
        // New initiation flow: burning a blasphemer's house or trial of strength with leader.
        static void CultInintation()
        {
            Console.Clear();
            Console.WriteLine("Zealot John: Welcome, newcomer. To join the Church of the Lost Saint you must be initiated.");
            Console.WriteLine("Initiation options:\n  (a) Burn down the house of a blasphemer (follow orders)\n  (b) Refuse — face a trial of strength against our leader");
            Console.Write("Choose (a/b): ");
            string choice = Console.ReadLine().ToLower();

            if (choice == "a")
            {
                Console.Clear();
                Console.WriteLine("You agree to the initiation and are guided to a derelict house said to belong to a blasphemer.");
                Console.WriteLine("They hand you a torch and wait in the shadows. This action will consume 1 global Action.");
                Console.Write("Proceed to set the house alight? (y/n): ");
                string conf = Console.ReadLine().ToLower();
                if (conf == "y")
                {
                    // consume one global action for the initiation
                    if (Actions <= 0)
                    {
                        Console.WriteLine("You are out of actions for today and cannot perform the initiation.");
                        Console.ReadKey();
                        return;
                    }

                    Actions--;
                    Console.WriteLine("You creep up, set the torch, and the house begins to burn. The cult watches in approval.");
                    // reward: cult accepts you; give small token
                    Inventory("Zealot John's Pendant");
                    CultMember = true;
                    Console.WriteLine("Zealot John: Welcome to the fold. Wear this pendant as proof of devotion.");
                    Console.ReadKey();
                    return;
                }
                else
                {
                    Console.WriteLine("You step back and refuse to light the house. The cult considers this insolence.");
                    Console.ReadKey();
                    // fall through to trial option
                }
            }

            // Trial of strength branch
            Console.Clear();
            Console.WriteLine("Zealot John: Very well. If you will not follow, fight our leader. If you win you will face consequences — if you lose you will be cast out.");
            Console.WriteLine("The leader steps forward, grim-faced. A quick trial of strength ensues. Press any key to begin.");
            Console.ReadKey();

            var rnd = new Random();
            int roll = rnd.Next(0, 2); // 0 or 1
            if (roll == 1)
            {
                // user "wins" the trial and kills the leader — per design this leads to player's death
                Console.Clear();
                Console.WriteLine("Against all odds you overpower the leader and deliver a fatal blow.");
                Console.WriteLine("For killing the leader the cult immediately executes you for the sacrilege.");
                Console.ReadKey();
                GAMEOVER("You killed the leader — the cult executed you on the spot.");
            }
            else
            {
                // user loses the trial and is kicked out
                Console.Clear();
                Console.WriteLine("You struggle and are defeated by the leader. The cult drags you out and throws you away from their circle.");
                Console.WriteLine("Zealot John: Begone — you are no true believer.");
                Console.ReadKey();
                // ensure the player is not marked a member
                CultMember = false;
                return;
            }
        }
        // --------------------------- PAWN SHOP INTERACTIONS -------------------------------- \\
        static void PawnShop()
        {
            Console.Clear();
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
                        return;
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
                        return;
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
                                    return;
                                }
                                else
                                {
                                    int sellprice = quantity * unitPrice;
                                    Money += sellprice;
                                    inventory[sellitem] -= quantity;
                                    if (inventory[sellitem] <= 0) inventory.Remove(sellitem);
                                    Console.WriteLine($"Sold {quantity}x {sellitem} for £{sellprice}. You now have £{Money}.");
                                    Console.ReadKey();
                                    return;
                                }
                            }
                            else
                            {
                                Console.WriteLine("You don't have that many to sell.");
                                Console.ReadKey();
                                return;
                            }
                        }
                        else
                        {
                            Console.WriteLine("You don't have that item.");
                            Console.ReadKey();
                            return;
                        }
                    }
                case "b":
                    Console.WriteLine("The shop is currently out of items to buy.");
                    Console.ReadKey();
                    return;
                case "c":
                    return;
            }
        }

        // --------------------------- ENDING 1 PAY THE DON -------------------------------- \\
        // ---------------------------     NOT FINISHED     -------------------------------- \\
        static void Ending1PayDon()
        {
            Console.Clear();
            Console.WriteLine($"You are ushered inside by the Don's Goons.\nOnce again, you sit infront of the Don\nDon Corleone: *So {CharName}, I hear you have the money, i must say i am pleasantly surprised, i didn't think you'd do it*");
            Console.WriteLine("-£10000");
            Money -= 10000;
            Console.WriteLine($"You Beat the game with: £{Money} and {DaysLeft} Days left.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            Environment.Exit(0);
        }

        static void Ending2EscapeToScotland()
        {
            Console.Clear();
            Console.WriteLine("You arrive in Scotland, the air is fresh and crisp compared to the smoggy city you left behind.\nAs you step off the train, you feel a weight lift off your shoulders.\nYou made it out, you are free from the Don's grasp.\nYou look around at the rolling hills and serene lochs, a small smile forms on your face as you contemplate your new life ahead.\nCongratulations, you have successfully escaped to Scotland!");
            Console.WriteLine($"You Beat the game with: £{Money} and {DaysLeft} Days left.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            Environment.Exit(0);
        }
        // --------------------------- JUNKYARD INTERACTIONS -------------------------------- \\
        static void JunkYard()
        {
            Console.Clear();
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
                            Inventory("Gold Coin", scrapfind.Next(1, 3));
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
                            Inventory("Scrap", scrapfind.Next(1, 10));
                            break;
                        case 8: // nothing found
                            Console.WriteLine("You scavenge the junkyard but find nothing of value");
                            Console.ReadKey();
                            return;
                    }
                    if (whatyoufind != 8)
                    {
                        Console.WriteLine("You had a very productive time at the junk yard");
                    }
                    Actions--;
                    Console.ReadKey();
                    return;
                case "b":
                    return;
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
            Console.Clear();
            Console.WriteLine("You look around to see whats' in your surroundings, you see:\n  (a) The Employment agency\n  (b) The Casino\n  (c) Some sketchy alleyways \n  (d) The Bank");
            if (Explored)
            {
                Console.WriteLine("  (e) Pawn shop\n  (f) Junkyard\n  (g) train station\n  (h) Clean a house (Housekeeper job)\nWhere would you like to go?");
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
                        Slots();
                    }
                    if (GametoPlay == "b")
                    {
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
                    }
                    break;
                case "f":
                    JunkYard();
                    break;
                case "g":
                    if (DayOfTheWeek[weekDay] == "Wednesday")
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
                                    Console.ReadKey();
                                    DumbChoice();
                                }
                            }
                        }
                        Console.ReadKey();
                    }
                    else
                    {
                        Console.WriteLine("you walk over to the train station, you see the only train running this week is the Wednesday train to scotland.\nFor £258 you can get an express ticket, \n*Maybe you can escape your debt in scotland*");
                        Console.ReadKey();
                    }

                    break;
                case "h":
                    // Housekeeping as quick access from main menu
                    HKeeper();
                    break;

            }
        }


        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Startup: show title, create character, intro scene once.
            StartMenu();
            Console.Clear();
            CharacterCreator();
            Console.Clear();
            StartScene();
            Console.Clear();

            // Start first day
            DayCounter();

            // Main game loop: keep returning to MainChoiceMenu() (no re-showing of title)
            while (true)
            {
                MainChoiceMenu();
                // after returning from menu we're back in the same day until EndOfDay() is triggered by Actions hitting 0
            }
        }
    }
}