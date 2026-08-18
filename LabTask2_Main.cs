using System;

namespace LexicalAnalyzerApp
{
    public static class Program
    {
        private static readonly string[] DemoCases = new string[]
        {
            //valid declarations
            "int x, y, z;",
            "float pi = 3.14;",
            "double area = length * width;",

            //invalid declarations
            "int 9x;",            
            "int x y;",           
            "float total = ;",     
            "int a, b,;",           
            "char c",      

            //valid expressions
            "a = b + c * (d - e);",
            "total = total + 1;",
            "(a + b) / c;",

            //invalid expression
            "a = b + ;",            
            "a + b) / c;",          
            "a = = b;",           
            "x @ y;",               
            "a + b",                
        };

        public static void Main(string[] args)
        {
            var analyzer = new Analyzer();

            if (args.Length > 0 && args[0] == "--demo")
            {
                foreach (string c in DemoCases)
                    analyzer.Analyze(c);
                return;
            }
            Console.WriteLine("_____________________________________________");
            Console.WriteLine("          Lexical & Syntax Analyzer          ");
            Console.WriteLine("_____________________________________________");
            Console.WriteLine("Enter one variable declaration or expression per line (must end with ';').");

            while (true)
            {
                Console.Write(" ");
                string line = Console.ReadLine();
                if (line == null) break;
                line = line.Trim();

                if (line.Equals("quit", StringComparison.OrdinalIgnoreCase) ||
                    line.Equals("exit", StringComparison.OrdinalIgnoreCase))
                    break;

                if (line.Length == 0) continue;

                analyzer.Analyze(line);
            }
        }
    }
}