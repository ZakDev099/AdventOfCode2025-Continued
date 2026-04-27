using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdventOfCode2025_Continued.days.day7
{
    public class Puzzle1
    {
        private bool[] SplitBeam(bool[] beam, int pos)
        {
            beam[pos] = false;
            if (pos < beam.Length-1 & beam[pos+1] != true)
            {
                beam[pos+1] = true;
            }
            if (pos > 0 & beam[pos-1] != true)
            {
                beam[pos-1] = true;
            }

            return beam;
        }

        public long Solve()
        {
            var lines = utils.IO.ReadToLine("7.txt");
            int splitTotal = 0;
            bool[] beam = new bool[lines[0].Length];

            // reset beams
            for (int i = 0; i < beam.Length; i++)
            {
                if (lines[0][i] == 'S')
                {
                    beam[i] = true;
                }
                else
                {
                    beam[i] = false;
                }
            }

            foreach (string line in lines)
            {
                for (int i = 0; i < line.Length; i++)
                {
                    if (line[i] == '^' & beam[i] == true)
                    {
                        splitTotal += 1;
                        beam = SplitBeam(beam, i);
                    }
                }
            }

            return splitTotal;
        }
    }
}