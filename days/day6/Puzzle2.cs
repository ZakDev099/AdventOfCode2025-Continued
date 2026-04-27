using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace AdventOfCode2025_Continued.days.day6
{
    public class Puzzle2
    {
        private int[][] FindCephalonNumbers(string[] input, char delimeter = ' ')
        {
            List<int[]> allCephaNums = [];
            List<int> cephaNums = [];

            for (int col = 0; col < input[0].Length; col++)
            {
                bool colIsDelimeter = true;
                string newCephaNum = "";

                for (int row = 0; row < input.Length; row++)
                {
                    if (char.IsAsciiDigit(input[row][col]))
                    {
                        newCephaNum += input[row][col];
                        colIsDelimeter = false;
                    }
                }
                
                if (!colIsDelimeter)
                {
                    cephaNums.Add(int.Parse(newCephaNum));
                }
                else
                {
                    allCephaNums.Add(cephaNums.ToArray());
                    cephaNums = [];
                }
            }
            if (cephaNums.Count() > 0)
            {
                allCephaNums.Add(cephaNums.ToArray());
            }

            return allCephaNums.ToArray();
        }

        private char[] FindOperators(string input)
        {
            List<char> output = [];
            char[] validOperators = ['*','+'];

            foreach (char c in input)
            {
                if (validOperators.Contains(c))
                {
                    output.Add(c);
                }
            }

            return output.ToArray();
        }

        public long Solve()
        {
            var lines = utils.IO.ReadToLine("6.txt");
            string lineOperators = lines.Last();
            lines.RemoveAt(lines.Count-1);
            string[] lineNumbers = lines.ToArray();

            var operators = FindOperators(lineOperators);
            var cNums = FindCephalonNumbers(lineNumbers);

            long totalEqSum = 0;
            for (int i = 0; i < operators.Length; i++)
            {
                long eqSum = cNums[i][0];

                for (int cNum = 1; cNum < cNums[i].Length; cNum++)
                {
                    switch (operators[i])
                    {
                        case '+':
                            eqSum += cNums[i][cNum];
                            break;
                        case '*':
                            eqSum *= cNums[i][cNum];
                            break;
                    }
                }

                totalEqSum += eqSum;
            }

            return totalEqSum;
        }
    }
}