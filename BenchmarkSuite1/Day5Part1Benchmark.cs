using BenchmarkDotNet.Attributes;
using AdventOfCode.Days;
using Microsoft.VSDiagnostics;

namespace AdventOfCode.Benchmarks
{
    [CPUUsageDiagnoser]
    public class Day5Part1Benchmark
    {
        [Benchmark]
        public void RunPart1()
        {
            Day5.Part1(""); // Run with example input
        }
    }
}