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
        long pathsFound = 0;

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

        public long Solve()
        {
            // Extract lines and remove filler lines, less iteration
            var input = CullEmptyMapLines(utils.IO.ReadToLine("7.txt"));
            map = ConvertMapToBoolMap(input);

            
            return pathsFound;
        }
    }
}