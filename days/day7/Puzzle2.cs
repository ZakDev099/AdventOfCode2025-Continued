using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace AdventOfCode2025_Continued.days.day7
{
    public class Puzzle2
    {
        private long[]? beam;

        private bool[,]? map;
        (int height, int width) mapSize;

        private List<string> CullEmptyMapLines (List<string> input)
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

        private bool[,] ConvertMapToBoolMap(List<string> map)
        {
            mapSize.height = map.Count();
            mapSize.width = map[0].Length;
            bool[,] boolMap = new bool[mapSize.height,mapSize.width];

            for (int y = 0; y < mapSize.height; y++)
            {
                for (int x = 0; x < mapSize.width; x++)
                {
                    if (map[y][x] == '^')
                    {
                        boolMap[y,x] = true;
                    }
                    else boolMap[y,x] = false;
                }
            }

            return boolMap;
        }

        private bool TryFindLaser(string input, out int output)
        {
            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] == 'S')
                {
                    output = i;
                    return true;
                }
            }

            output = 0;
            return false;
        }

        private void FireBeam(int position)
        {
            beam = new long[mapSize.width];
            
            for (int i = 0; i < mapSize.width; i++)
            {
                beam[i] = 0;
            }

            beam[position] = 1;
        }

        private long FindPaths()
        {
            long pathsFound = 0;

            for (int y = 0; y < mapSize.height; y++)
            {
                for (int x = 0; x < mapSize.width; x++)
                {
                    if (map[y,x] == true)
                    {
                        beam[x+1] += beam[x];
                        beam[x-1] += beam[x];
                        beam[x] = 0;
                    }
                }
            }

            foreach (long path in beam)
            {
                pathsFound += path;
            }

            return pathsFound;
        }

        public long Solve()
        {
            // Extract lines and remove filler lines, less iteration
            var input = CullEmptyMapLines(utils.IO.ReadToLine("7.txt"));
            map = ConvertMapToBoolMap(input);

            if (TryFindLaser(input[0], out int laserPos))
            {
                FireBeam(laserPos);
                long pathsFound = FindPaths();
                return pathsFound;
            }
            else
            {
                return 0;
            }
        }
    }
}