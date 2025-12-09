using System.Linq;

namespace AdventOfCode.Days
{
    public class Day4
    {
        private static List<string> getInputs(string filePath)
        {
            if (filePath == "")
            {
                Console.WriteLine("Running in example mode.");
                return new List<string>
                {
                    "..@@.@@@@.",
                    "@@@.@.@.@@",
                    "@@@@@.@.@@",
                    "@.@@@@..@.",
                    "@@.@@@@.@@",
                    ".@@@@@@@.@",
                    ".@.@.@.@@@",
                    "@.@@@.@@@@",
                    ".@@@@@@@@.",
                    "@.@.@@@.@."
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


            List<(int, int)> accessibleRolls = getAccessibleRolls(inputs);

            Console.WriteLine("****** total number of accessible rolls: " + accessibleRolls.Count);
        }

        private static List<(int, int)> getAccessibleRolls(List<string> map)
        {
            // (col, row)
            List<(int, int)> accessibleRolls = new List<(int, int)>();
            // loop through each row
            for (int i = 0; i < map.Count; i++)
            {
                string line = map[i];
                int row = i;

                // loop through each col
                for (int col = 0; col < line.Length; col++)
                {
                    if (map[row][col] != '@')
                    {
                        continue;
                    }

                    List<(int, int)> adjacentRolls = getAdjacentRolls(row, col, map.Count, line.Length);

                    // Console.WriteLine($"for coords {(row, col)}, adjacentRolls={string.Join(", ", adjacentRolls.Select(t => $"({t.Item1},{t.Item2})"))}");

                    // count the @s in adjacent rolls
                    int occupiedCount = 0;
                    foreach (var roll in adjacentRolls)
                    {
                        var adjacentItem = map[roll.Item1][roll.Item2];
                        if (adjacentItem == '@')
                        {
                            occupiedCount++;
                        }
                    }
                    if (occupiedCount < 4)
                    {
                        Console.WriteLine($"Marking {(row, col)} as accessible");
                        accessibleRolls.Add((row, col));
                    }
                }
            }
            return accessibleRolls;
        }
        private static List<(int, int)> getAdjacentRolls(int row, int col, int maxRows, int maxCols)
        {
            List<(int, int)> adjacentRolls = new List<(int, int)>();
            for (int r = row - 1; r <= row + 1; r++)
            {
                for (int c = col - 1; c <= col + 1; c++)
                {
                    // Check bounds and skip the original seat
                    if (r >= 0 && r < maxRows && c >= 0 && c < maxCols && !(r == row && c == col))
                    {
                        adjacentRolls.Add((r, c));
                    }
                }
            }
            return adjacentRolls;
        }

        public static void Part2(string filePath)
        {
            bool searchMoreRolls = true;
            long totalRollsRemoved = 0;
            List<string> inputs = getInputs(filePath);
            // (col, row)
            while (searchMoreRolls)
            {
                List<(int, int)> accessibleRolls = getAccessibleRolls(inputs);
                totalRollsRemoved += accessibleRolls.Count;

                if (accessibleRolls.Count == 0)
                {
               
                    Console.WriteLine("**** total rolls removed: " + totalRollsRemoved);
                    return;
                }
                else
                {
                    inputs = removeRollsFromMap(inputs, accessibleRolls);
                }

            }
   
        }


        private static List<string> removeRollsFromMap(List<string> map, List<(int, int)> accessibleRolls)
        {
            Console.WriteLine($"**** Remove {accessibleRolls.Count} roll of paper:");

            List<string> updatedMap = new List<string>(map);


            foreach (var roll in accessibleRolls)
            {

                // Console.WriteLine($"removing {roll} from map");
                var row = updatedMap[roll.Item1].ToCharArray();
                row[roll.Item2] = '.';
                string replaced = new string(row);
                updatedMap[roll.Item1] = replaced; 
            }
            foreach (var row in updatedMap)
            {
                Console.WriteLine(row);
            }

            return updatedMap;
        }
    }
}