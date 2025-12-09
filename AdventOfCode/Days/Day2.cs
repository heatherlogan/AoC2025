using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Days
{
    public class Day2
    {

        private static string getInputs(string filePath)
        {
            if (filePath == "")
            {
                Console.WriteLine("Running in example mode.");
                return "11-22,95-115,998-1012,1188511880-1188511890,222220-222224,1698522 - 1698528,446443 - 446449,38593856 - 38593862,565653 - 565659,824824821 - 824824827,2121212118 - 2121212124";
            }
            else
            {
                Console.WriteLine("Running in real mode.");
                return File.ReadAllText(filePath);
            }
        }

        public static void Part1(string filePath)
        {
            string input = getInputs(filePath);

            long sumInvalid = 0;

            List<string> ranges = input.Split(',').ToList();

            foreach (string range in ranges)
            {
                long start = long.Parse(range.Split('-')[0]);
                long end = long.Parse(range.Split('-')[1]);

                // loop from start to end
                for (long i = start; i <= end; i++)
                {
                    string sequence = i.ToString();
                    if (isInvalidPart1(sequence))
                    {
                        Console.WriteLine($"Found invalid sequence: {sequence}");
                        sumInvalid += long.Parse(sequence);
                    }
                }
            }

            Console.WriteLine($"*************** Sum of invalid sequences: {sumInvalid} **************");

        }

        private static Boolean isInvalidPart1(string sequence)
        {
            // split the squence in half
            int length = sequence.Length;


            // if odd length return false
            if (length % 2 != 0)
            {
                return false;
            }

            int halfLength = length / 2;
            string firstHalf = sequence.Substring(0, halfLength);
            string secondHalf = sequence.Substring(halfLength, halfLength);

            if (firstHalf == secondHalf)
            {
                return true;
            }
            return false;
        }


        public static void Part2(string filePath)
        {
            string input = getInputs(filePath);
            {

                Console.WriteLine("Day 2 Part 2");
                List<string> ranges = input.Split(',').ToList();

                long sumOfInvalid = 0;

                foreach (string range in ranges)
                {

                    long start = long.Parse(range.Split('-')[0]);
                    long end = long.Parse(range.Split('-')[1]);

                    // Console.WriteLine("* Processing range: " + start + " to " + end);

                    for (long i = start; i <= end; i++)
                    {
                        string sequence = i.ToString();
                        for (int j = 1; j <= sequence.Length; j++)
                        {

                            if (sequence.Length % j != 0)
                            {
                                continue;
                            }

                            var chunks = GetChunks(sequence, j).ToList();

                            // Console.WriteLine($"Chunks for i={i}, size={j}, chunks={string.Join(", ", chunks)}");

                            Boolean isInvalid = areAllEqual(chunks);

                            if (isInvalid)
                            {
                                Console.WriteLine($"Found invalid number: {i} with chunk size {j}");
                                sumOfInvalid += i;
                                break;
                            }
                        }
                    }
                }

                Console.WriteLine($"*************** Sum of invalid sequences: {sumOfInvalid} **************");
            }
        }



        public static IEnumerable<string> GetChunks(string sequence, int chunkSize)
        {
            for (int i = 0; i < sequence.Length; i += chunkSize)
            {
                if (i + chunkSize <= sequence.Length)
                {
                    yield return sequence.Substring(i, chunkSize);
                }
            }
        }

        private static Boolean areAllEqual(IEnumerable<string> chunks)
        {

            if (chunks == null || chunks.Count() < 2)
            {
                return false;
            }
            var first = chunks.First();
            foreach (var chunk in chunks)
            {
                if (chunk != first)
                {
                    return false;
                }
            }
            return true;
        }
    }
}


