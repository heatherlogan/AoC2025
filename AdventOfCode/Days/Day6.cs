using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AdventOfCode.Days
{
    internal class Day6
    {

        private static List<string> getInputs(string filePath)
        {
            if (filePath == "")
            {
                Console.WriteLine("Running in example mode.");
                return
                [
                    "123 328  51 64 ",
                    " 45 64  387 23 ",
                    "  6 98  215 314",
                    "*   +   *   +  ",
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

            Console.WriteLine("********************** Day 6 Part 1 **********************");

            List<string> inputs = getInputs(filePath);

            List<long[]> splitInputs = new List<long[]>();

            for (int i = 0; i < inputs.Count - 1; i++)
            {
                long[] nums = inputs[i].Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse).ToArray();
                splitInputs.Add(nums);
            }


            List<string> operations = inputs[inputs.Count - 1].Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();


            Console.WriteLine($"read {splitInputs.Count} lines, {splitInputs[0].Length} per row");

            long totalSum = 0;
            for (int col = 0; col < splitInputs[0].Length; col++)
            {
                string op = operations[col];
                long colTotal = op == "*" ? 1 : 0;

                for (int row = 0; row < splitInputs.Count; row++)
                {
                    long val = splitInputs[row][col];

                    if (op == "*")
                    {
                        colTotal *= val;
                    }
                    else if (op == "+")
                    {
                        colTotal += val;
                    }
                    else
                    {
                        Console.WriteLine($"Unknown operation {op} at column {col}");
                    }

                }
                Console.WriteLine($"After col {col}, column total is {colTotal}");

                totalSum += colTotal;

            }

            Console.WriteLine("*********************** Part 1 total: " + totalSum);

        }

        public static void Part2(string filePath)
        {

            Console.WriteLine("********************** Day 6 Part 2 **********************");

            List<string> inputs = getInputs(filePath);
            char[] lastLine = inputs[inputs.Count - 1].ToCharArray();
            List<string> operations = inputs[inputs.Count - 1].Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();

            // reverse operations

            operations.Reverse();

            // get the indexes of numbers to find locations of numbers 
            List<int> opIndexes = new List<int>();

            long totalSum = 0;

            for (int i = 0; i < lastLine.Length; i++)
            {
                Console.WriteLine($"{i}, {lastLine[i]}");
                if (lastLine[i].Equals('*') || lastLine[i].Equals('+'))
                {
                    opIndexes.Add(i);
                }
            }
            List<(int, int)> operationIndexes = new List<(int, int)>();

            for (int i = 0; i < opIndexes.Count; i++)
            {
                int nextIdx = i == opIndexes.Count - 1 ? lastLine.Length : opIndexes[i + 1] - 1;

                (int, int) opIndex = (opIndexes[i], nextIdx);
                operationIndexes.Add(opIndex);
            }

            // use indexes to split columns
            List<List<char[]>> allMatrices = new List<List<char[]>>();

            for (int i = operationIndexes.Count - 1; i >= 0; i--)
            {
                Console.WriteLine($"Summing over {i} col of numbers, indexes are: ({operationIndexes[i]})");

                (int, int) idxs = operationIndexes[i];

                List<char[]> colsAsLists = new List<char[]>();

                for (int row = inputs.Count - 1; row >= 0; row--)
                {
                    char[] split = inputs[row].ToCharArray()[idxs.Item1..idxs.Item2];
                    colsAsLists.Add(split);
                }
                allMatrices.Add(colsAsLists);  // Add this matrix to our collection

            }

            Console.WriteLine($"Split input into {allMatrices.Count} columns.");

            // print out split
            Console.WriteLine(
                "Printing split columns:"
            );

            // Print out each matrix
            for (int m = 0; m < allMatrices.Count; m++)
            {
                string op = operations[m];
                List<char[]> matrix = allMatrices[m];

                Console.WriteLine($"Matrix {m}:");

                List<char[]> reversedMatrix = new List<char[]>();

                for (int row = 1; row < matrix.Count; row++)
                {
                    char[] reversedRow = matrix[row].Reverse().ToArray();
                    Console.WriteLine($"-- {new string(reversedRow)}");
                    reversedMatrix.Add(reversedRow);
                }

                int numRows = reversedMatrix.Count;
                int numCols = reversedMatrix[0].Length;


                List<char[]> transposed = new List<char[]>();

                for (int col = 0; col < numCols; col++)
                {
                    char[] newRow = new char[numRows];

                    for (int row = 0; row < numRows; row++)
                    {
                        newRow[row] = reversedMatrix[row][col];
                    }

                    transposed.Add(newRow);
                }

                Console.WriteLine("----------------- transposed matrix");

                long sumOfMatrix = op == "*" ? 1 : 0;

                // Print transposed matrix
                Console.WriteLine("Transposed:");
                foreach (char[] row in transposed)
                {
                    Console.WriteLine($"  [{string.Join(", ", row)}]");

                    string strippedRow = new string(row.Reverse().ToArray()).Trim();
                    long parsedNum = long.Parse(strippedRow);

                    if (op == "*")
                    {
                        Console.WriteLine($"  Multiplying by {parsedNum}");
                        sumOfMatrix *= parsedNum;
                    }
                    else if (op == "+")
                    {
                        Console.WriteLine($"  Adding {parsedNum}");
                        sumOfMatrix += parsedNum;
                    }
                }
                Console.WriteLine($"Sum/Product of matrix {m} with operation {op} is {sumOfMatrix}");
                totalSum += sumOfMatrix;
            }

            Console.WriteLine("*********************** Part 2 total: " + totalSum);
        }

    }

}

