namespace AdventOfCode.Days
{
    public class Day1
    {
        private static List<string> getInputs(string filePath)
        {
            List<string> inst;

            if (filePath == "")
            {
                Console.WriteLine("Running in example mode.");
                inst = new List<string>() { "R1000", "R50", "L101", "L200", "L68", "L30", "R48", "L5", "R60", "L55", "L1", "L99", "R14", "L82" };
            }
            else
            {
                Console.WriteLine("Running in real mode.");
                inst = File.ReadAllLines(filePath).ToList();
            }

            return inst;
        }

        public static void Part1(string filePath)
        {
            Console.WriteLine("********************** Day 1 Part 1 **********************");
            List<string> inst = getInputs(filePath);

            int position = 50;
            int zeroCount = 0;

            foreach (string s in inst)
            {
                char direction = s[0];
                int value = int.Parse(s[1..]);
                if (direction == 'L')
                {
                    position = (position - value + 100) % 100;
                }
                else if (direction == 'R')
                {
                    position = (position + value) % 100;
                }

                Console.WriteLine($"After instruction {s}, new position is {position}");

                if (position == 0)
                {
                    zeroCount++;
                }
            }

            Console.WriteLine($"********* Final zero count: {zeroCount} **********");
        }

        public static void Part2(string filePath)
        {
            Console.WriteLine("********************** Day 1 Part 2 **********************");

            List<string> inst = getInputs(filePath);


            int position = 50;
            int zeroCount = 0;


            foreach (string s in inst)
            {
                char direction = s[0];
                int value = int.Parse(s[1..]);

                int newPosition = 0;
                int passesZero = 0;

                if (direction == 'L')
                {

                    int accumSum = 0;
                    newPosition = PosMod(position - value, 100);

                    if (newPosition == 0)
                    {
                        accumSum += 1;
                        Console.WriteLine("Debug: Lands on zero");
                    }

                    if (value > position)
                    {
                        accumSum += 1 + ((value - position - 1) / 100);
                    }

                    passesZero = accumSum;
                }
                else if (direction == 'R')
                {
                    int accumSum = 0;
                    newPosition = PosMod(position + value, 100);

                    if (newPosition == 0)
                    {
                        accumSum += 1;
                        Console.WriteLine("Debug: Lands on zero");
                    }

                    if (position + value >= 100)
                    {
                        accumSum = 1 + ((position + value - 100) / 100);
                    }
                    passesZero = accumSum;
                }

                zeroCount += passesZero;

                Console.WriteLine($"Current position: {position}, moving {s} to {newPosition}" + (passesZero > 0 ? $" * Passed zero {passesZero} times*" : ""));

                position = newPosition;

            }

            Console.WriteLine($"***** Final zero count: {zeroCount} *******");

        }

        private static int PosMod(int value, int modulus)
        {
            int result = value % modulus;
            return result < 0 ? result + modulus : result;
        }
    }
}
