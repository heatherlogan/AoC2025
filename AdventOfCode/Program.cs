using System.Diagnostics;
using System.Reflection;

namespace AdventOfCode
{
    internal class Program
    {
        public static string DayChoice { get; set; }
        public static string PartChoice { get; set; }
        public static string ModeChoice { get; set; }

        public static void Main(string[] args)
        {
            PrintChristmasTree();

            bool playAgain = true;


            do
            {

                if (!TryGetDayInput(out string dayChoice))
                    return;

                if (!TryGetDayType(dayChoice, out Type dayType))
                    return;

                if (!TryGetPartInput(out string partChoice))
                    return;

                if (!TryGetPartMethod(dayType, partChoice, out MethodInfo method))
                    return;

                GetModeInput();

                ExecuteDay(dayChoice, partChoice, ModeChoice, method);

                Console.WriteLine("Would you like to run another day? (y/n)");
                string response = Console.ReadLine()?.ToLower();
                playAgain = response.StartsWith("y");

            } while (playAgain);
        }

        private static bool TryGetDayInput(out string dayChoice)
        {
            Console.WriteLine("Which day of AoC would you like to run? ");
            dayChoice = Console.ReadLine();
            DayChoice = dayChoice;
            return true;
        }

        private static bool TryGetDayType(string dayChoice, out Type dayType)
        {
            string className = $"AdventOfCode.Days.Day{dayChoice}";
            var assembly = Assembly.GetExecutingAssembly();
            dayType = assembly.GetType(className);

            if (dayType == null)
            {
                Console.WriteLine(
                    $"AdventOfCode.Days.Day{dayChoice} is not valid or has not been implemented yet."
                );
                return false;
            }
            return true;
        }

        private static bool TryGetPartInput(out string partChoice)
        {
            Console.WriteLine("Which part would you like to run? (1 or 2)");
            partChoice = Console.ReadLine();
            PartChoice = partChoice;
            return true;
        }

        private static bool TryGetPartMethod(Type dayType, string partChoice, out MethodInfo method)
        {
            string methodName = $"Part{partChoice}";
            method = dayType.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);

            if (method == null)
            {
                Console.WriteLine(
                    $"Part {partChoice} is not valid for Day {DayChoice} or has not been implemented yet."
                );
                return false;
            }
            return true;
        }

        private static void GetModeInput()
        {
            Console.WriteLine("Run example mode (e) or real mode (r)?");
            string modeChoice = Console.ReadLine()?.ToLower();
            ModeChoice = modeChoice;
        }

        private static void ExecuteDay(string dayChoice, string partChoice, string modeChoice, MethodInfo method)
        {

            Console.WriteLine($"Running Day {dayChoice} Part {partChoice}...");

            string filePath = "";
            if (modeChoice == "r")
            {
                filePath = getFilePath(dayChoice);
            }

            var stopwatch = Stopwatch.StartNew();
            method.Invoke(null, [filePath]);
            stopwatch.Stop();

            Console.WriteLine($"Completed in: {stopwatch.ElapsedMilliseconds} ms");
        }

        private static string getFilePath(string dayChoice)
        {
            return Path.Combine(
                AppContext.BaseDirectory,
                "../../../",
                "Resources",
                $"day{dayChoice}.txt"
            );
        }

        private static void PrintChristmasTree()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("           *");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("          ***");
            Console.WriteLine("         *****");
            Console.WriteLine("        *******");
            Console.WriteLine("       *********");
            Console.WriteLine("      ***********");
            Console.WriteLine("     *************");
            Console.WriteLine("    ***************");
            Console.WriteLine("   *****************");
            Console.WriteLine("  *******************");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("         |||");
            Console.WriteLine("         |||");
            Console.ResetColor();

            Console.WriteLine("\n  * Advent of Code 2025 * \n");
        }
    }
}