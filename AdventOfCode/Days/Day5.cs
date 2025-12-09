using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Days
{
    internal class Day5
    {

        private static List<string> getInputs(string filePath)
        {
            if (filePath == "")
            {
                Console.WriteLine("Running in example mode.");
                return
                [
                    "3-5",
                    "10-14",
                    "16-20",
                    "12-18",
                    "",
                    "1",
                    "5",
                    "8",
                    "11",
                    "17",
                    "32",
                ];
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

            bool freshEnds = false;

            HashSet<(long, long)> freshIds = new HashSet<(long, long)>();

            int numFresh = 0;

            foreach (string line in inputs)
            {
                if (line == "")
                {
                    Console.WriteLine($"Finished reading {freshIds.Count} total fresh ingredients.");
                    freshEnds = true;
                    continue;
                }

                if (!freshEnds)
                {
                    string[] splitRange = line.Split("-");
                    long startRange = long.Parse(splitRange[0]);
                    long endRange = long.Parse(splitRange[1]);

                    // add everything in the range to freshIds
                    freshIds.Add((startRange, endRange));

                }
                else
                {
                    long id = long.Parse(line);
                    foreach ((long startRange, long endRange) in freshIds)
                    {
                        if (id >= startRange && id <= endRange)
                        {
                            numFresh++;
                            break;
                        }
                    }
                }
            }
            Console.WriteLine("****** Total number of fresh ingredients: " + numFresh);
        }


        public static void Part2(string filePath)
        {
            List<string> inputs = getInputs(filePath);
            List<(long, long)> freshIds = new List<(long, long)>();

            long numFresh = 0;

            foreach (string line in inputs)
            {
                if (line == "")
                {
                    Console.WriteLine($"Finished reading {numFresh} total fresh ingredients.");
                    break;
                }
                else
                {
                    string[] splitRange = line.Split("-");
                    long startRange = long.Parse(splitRange[0]);
                    long endRange = long.Parse(splitRange[1]);

                    freshIds.Add((startRange, endRange));
                }
            }

            freshIds = freshIds.OrderBy(x => x.Item1).ToList();

            int i = 0;
            while (i < freshIds.Count)
            {
                (long, long) thisItem = freshIds[i];


                Console.WriteLine($"Checking  thisItem {thisItem}");


                (long newStart, long newEnd, int consumed) = mergedOverlappingRanges(freshIds, i, thisItem.Item1, thisItem.Item2, 0);

                i += consumed + 1;

                Console.WriteLine($"Calculating {(newStart, newEnd)}");

                long difference = (newEnd - newStart) + 1;

                numFresh += difference;

                Console.WriteLine($"Added {difference} fresh ingredients, total now {numFresh}");


            }

        }

        private static (long, long, int) mergedOverlappingRanges(
                List<(long, long)> listOfRanges,
                int currentIndex,
                long currentStart,
                long currentEnd,
                int consumed)
        {
            if (currentIndex >= listOfRanges.Count - 1)
            {
                return (currentStart, currentEnd, consumed);
            }

            // get next item
            (long nextStart, long nextEnd) = listOfRanges[currentIndex + 1];

            if (isOverlapping(currentEnd, nextStart))
            {
                long newStart = Math.Min(currentStart, nextStart);
                long newEnd = Math.Max(currentEnd, nextEnd);
                consumed++;
                Console.WriteLine($"Found overlap, merging ({newStart}, {newEnd}), need to remove {(currentStart, currentEnd)}");
                return mergedOverlappingRanges(listOfRanges, currentIndex + 1, newStart, newEnd, consumed);
            } else
            {
                Console.WriteLine($"({currentStart},{currentEnd}) does not overlap with following range)");
                return (currentStart, currentEnd, consumed);
            }
        }


        private static Boolean isOverlapping(long currentEnd, long nextStart )
        {
            return currentEnd >= nextStart;
        }


    }
}
