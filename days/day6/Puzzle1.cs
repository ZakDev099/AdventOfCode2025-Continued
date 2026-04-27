using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace AdventOfCode2025_Continued.days.day6
{
    public class Puzzle1
    {
        private int[] FindIntegers(string input, char delimeter = ' ')
        {
            List<int> output = [];
            string newInt = "";
            bool isDelimeter = false;

            foreach (char c in input)
            {
                if (char.IsAsciiDigit(c))
                {
                    newInt = newInt + c;
                    isDelimeter = false;
                }
                else if (c == delimeter)
                {
                    if (isDelimeter == false)
                    {
                        output.Add(int.Parse(newInt));
                        newInt = "";
                        isDelimeter = true;
                    }
                }
            }
            output.Add(int.Parse(newInt));

            return output.ToArray();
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
            int lineCount = lines.Count;

            var operators = FindOperators(lines[lineCount-1]);
            int[][] digits = new int[lineCount-1][];
            for (int i = 0; i < lineCount-1; i++)
            {
                digits[i] = FindIntegers(lines[i]);
            }

            long totalSum = 0;
            for (int i = 0; i < operators.Length; i++)
            {
                long eqSum = digits[0][i];

                for (int digit = 1; digit < lineCount-1; digit++)
                {
                    switch(operators[i])
                    {
                        case '+':
                            eqSum = eqSum + digits[digit][i];
                            break;
                        case '*':
                            eqSum = eqSum * digits[digit][i];
                            break;
                    }
                }

                totalSum += eqSum;
            }

            return totalSum;
        }
    }
}