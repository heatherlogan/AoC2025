using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode.Days
{
    public abstract class Day
    {

        public abstract List<string> getInputs(string filePath);

        public abstract void Part1(string filePath);

        public abstract void Part2(string filePath);
    }
}
