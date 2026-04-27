using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdventOfCode2025_Continued.utils
{
    public static class IO
    {
        public static List<string> ReadToLine(string filename)
        {
            List<string> output = [];

            try
            {
                string dir = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                using (StreamReader sr = new StreamReader(dir+"/data/"+filename))
                {
                    string line;

                    while ((line = sr.ReadLine()) != null)
                    {
                        output.Add(line);
                    }
                }

                return output;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return ["ERROR"];
            }
        }
    }
}