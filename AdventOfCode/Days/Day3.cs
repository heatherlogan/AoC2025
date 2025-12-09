
namespace AdventOfCode.Days
{
    internal class Day3
    {
        private static List<string> getInputs(string filePath)
        {
            if (filePath == "")
            {
                Console.WriteLine("Running in example mode.");
                return new List<string>
            {
                "987654321111111",
                "811111111111119",
                "234234234234278",
                "818181911112111",
            };
            }
            else
            {
                Console.WriteLine("Running in real mode.");
                return File.ReadAllLines(filePath).ToList();
            }
        }
        public static void Part1(string filePath)
        {

            List<string> inputs = getInputs(filePath);


            long totalMaxPairSum = 0;

            foreach (string input in inputs)
            {
                int maxPairSum = findMaximumPair(input);
                Console.WriteLine($"Input: {input} => Maximum Pair Sum: {maxPairSum}");
                totalMaxPairSum += maxPairSum;
            }

            Console.WriteLine($"*************** Total Maximum Pair Sum: {totalMaxPairSum} **************");

        }

        private static int findMaximumPair(string sequence)
        {
            int max = 0;
            List<char> listChars = sequence.ToList();

            for (int i = 0; i < listChars.Count - 1; i++)
            {
                for (int j = i + 1; j < listChars.Count; j++)
                {
                    char first = listChars[i];
                    char second = listChars[j];
                    int sum = getSum(first, second);
                    if (sum > max)
                    {
                        max = sum;
                    }
                }
            }
            return max;
        }

        private static int getSum(char a, char b)
        {
            return int.Parse($"{a}{b}");
        }



        public static void Part2(string filePath)
        {

            List<string> inputs = getInputs(filePath);


            long totalMaxPermSum = 0;

            int K = 12;

            foreach (string input in inputs)
            {
                int inputLenght = input.Length;
                int dropCount = inputLenght - K;

                List<char> filteredChars = removeSmallestKNumbers(input, dropCount);

                Console.WriteLine($"Original input {input} - Filtered Input (removed {dropCount} smallest numbers): {new string(filteredChars.ToArray())}");

                totalMaxPermSum += long.Parse(new string(filteredChars.ToArray()));

            }

            Console.WriteLine($"*************** Total Maximum Pair Sum: {totalMaxPermSum} **************");

        }



        private static List<char> removeSmallestKNumbers(string sequence, int k)
        {
            Stack<char> stack = new Stack<char>();
            int toRemove = k; // Track how many more digits we need to remove

            foreach (char digit in sequence)
            {
                // While we still need to remove digits AND
                // the stack has elements AND
                // the top of stack is smaller than current digit
                // Remove the smaller digit to make room for the larger one
                while (toRemove > 0 && stack.Count > 0 && stack.Peek() < digit)
                {
                    stack.Pop();
                    toRemove--;
                }

                // Add current digit to our result
                stack.Push(digit);
            }

            // If we still need to remove more digits, remove from the end
            // (these are already in the best order, so remove the smallest at the end)
            while (toRemove > 0)
            {
                stack.Pop();
                toRemove--;
            }

            // Convert stack to list (need to reverse since stack is LIFO)
            List<char> result = stack.Reverse().ToList();

            return result;
        }


    }
}

