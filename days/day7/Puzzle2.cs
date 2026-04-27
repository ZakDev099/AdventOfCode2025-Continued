using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace AdventOfCode2025_Continued.days.day7
{
    public class Puzzle2
    {
        long pathsFound = 0;
        public Stack<(char sd, int yPos, int xPos)> activePath = [];
        private bool allPathsFound = false;
        private int beamPos;
        private string[] lines;

        private bool CheckLine(string line, char target, out int output)
        {
            for (int i = 0; i < line.Length; i++)
            {
                if (line[i] == target)
                {
                    output = i;
                    return true;
                }
            }
            output = 0;
            return false;
        }

        private bool CheckLine(string line, char target, int pos)
        {
            if (line[pos] == target)
            {
                return true;
            }
            else return false;
        }

        private void RunSimulation()
        {
            CheckLine(lines[0], 'S', out beamPos);
            FindPath();
            while (!allPathsFound)
            {
                FindPathNext();
            }
        }

        private void FindPath(int startPos = 0)
        {
            for (int line = startPos; line < lines.Length; line++)
            {
                if (CheckLine(lines[line], '^', beamPos))
                {
                    activePath.Push(('L', line, beamPos));
                    beamPos--;
                }
            }

            pathsFound++;
        }

        private void FindPathNext()
        {
            allPathsFound = !activePath.TryPop(out (char sd, int yPos, int xPos) start);

            if (start.sd != 'L') return;
            
            if (CheckLine(lines[start.yPos], '^', start.xPos))
            {
                beamPos = start.xPos;
                activePath.Push(('R', start.yPos, beamPos));
                beamPos++;
                FindPath(start.yPos+1);
            }
        }

        private List<string> CullEmptyLines (List<string> input)
        {
            List<string> culledLines = [];

            foreach (string line in input)
            {
                if (line.Contains('S') || line.Contains('^'))
                {
                    culledLines.Add(line);
                }
            }

            return culledLines;
        }

        public long Solve()
        {
            // Extract lines and remove filler lines, less iteration
            var input = CullEmptyLines(utils.IO.ReadToLine("7.txt"));
            lines = input.ToArray();

            List<string> newLines = [];
            for (int i = 0; i < 45; i++)
            {
                newLines.Add(input[i]);
            }
            lines = newLines.ToArray();

            RunSimulation();
            return pathsFound;
        }
    }
}