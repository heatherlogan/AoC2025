using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Days
{
    internal class Day7
    {
        private static List<string> getInputs(string filePath)
        {
            if (filePath == "")
            {
                Console.WriteLine("Running in example mode.");
                return
                [
                    ".......S.......",
                    "...............",
                    ".......^.......",
                    "...............",
                    "......^.^......",
                    "...............",
                    ".....^.^.^.....",
                    "...............",
                    "....^.^...^....",
                    "...............",
                    "...^.^...^.^...",
                    "...............",
                    "..^...^.....^..",
                    "...............",
                    ".^.^.^.^.^...^.",
                    "...............",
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

            Console.WriteLine("********************** Day 7 Part 1 **********************");
            List<string> inputs = getInputs(filePath);
            Console.WriteLine($"read {inputs.Count} lines, {inputs[0].Length} per row");

            List<char[]> christmasTree = buildChristmasTree(inputs);

            int howManySplits = 0;
            int prevBeamCount = 0;

            for (int c = 0; c < christmasTree.Count; c++)
            {
                int splitsOnThisRow = 0;

                for (int j = 0; j < christmasTree[c].Length; j++)
                {
                    // Count splits: a ^ that has a | directly above it
                    if (christmasTree[c][j] == '^' && c > 0 && christmasTree[c - 1][j] == '|')
                    {
                        splitsOnThisRow++;
                    }

                    Console.Write(christmasTree[c][j]);
                }

                howManySplits += splitsOnThisRow;

                if (splitsOnThisRow > 0)
                {
                    Console.WriteLine($"     -- split--> ({splitsOnThisRow} splits)");
                }
                else
                {
                    Console.WriteLine($"");
                }
            }
            Console.WriteLine($"************** Total splits: {howManySplits}");
        }

        private static List<char[]> buildChristmasTree(List<string> inputs)
        {
            List<char[]> christmasTree = new List<char[]>();
            int width = inputs[0].Length;

            // crrent beam positions
            HashSet<int> beamPositions = new HashSet<int>();

            for (int i = 0; i < inputs.Count; i++)
            {
                char[] newRow = inputs[i].ToCharArray();

                // first row
                if (i == 0)
                {
                    int sIndex = inputs[i].IndexOf('S');
                    if (sIndex >= 0)
                    {
                        beamPositions.Add(sIndex);
                    }
                    christmasTree.Add(newRow);
                    continue;
                }

       
                HashSet<int> newBeamPositions = new HashSet<int>();

                foreach (int pos in beamPositions)
                {
                    // check if beam hits splitter
                    if (inputs[i][pos] == '^')
                    {
                        newRow[pos] = '^';
                        if (pos - 1 >= 0)
                        {
                            newRow[pos - 1] = '|';
                            newBeamPositions.Add(pos - 1);
                        }
                        if (pos + 1 < width)
                        {
                            newRow[pos + 1] = '|';
                            newBeamPositions.Add(pos + 1);
                        }
                    }
                    else
                    {
                        // beam continues straight down
                        newRow[pos] = '|';
                        newBeamPositions.Add(pos);
                    }
                }

                beamPositions = newBeamPositions;
                christmasTree.Add(newRow);
            }

            return christmasTree;
        }

    }

}

