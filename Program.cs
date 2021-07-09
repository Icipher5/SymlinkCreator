using System;
using System.IO;

namespace SymlinkCreator
{
    class Program
    {
        private static string _SymlinkCmd = "ln -s";
        private static string _Bash = "#!/bin/bash";

        private static string _SymScriptFile = "symlinks.sh";

        private static string _Japan = @"2\ Japan/";
        private static string _Europe = @"2\ Europe/";
        private static string _USA = @"1\ US/";
        private static string _Other = @"2\ Other\ Regions/";
        private static string _Australia = @"Australia/";
        private static string _Netherlands = @"Netherlands/";
        private static string _France = @"France/";
        private static string _Germany = @"Germany/";
        private static string _Spain = @"Spain/";
        private static string _Russia = @"Russia/";
        private static string _Italy = @"Italy/";
        private static string _Korea = @"Korea/";
        private static string _Sweden = @"Sweden/";
        private static string _Canada = @"Canada/";
        private static string _Asia = @"Asia/";

        static void Main(string[] args)
        {
            if (args.Length != 3)
            {
                Console.WriteLine("3 Arguments: File of Roms | Roms Folder | Link Folder");
                return;
            }

            string file = args[0];
            string romsFolder = args[1];
            string linkFolder = args[2];
            
            if (!romsFolder.EndsWith('/'))
            {
                romsFolder += "/";
            }
            if (!linkFolder.EndsWith('/'))
            {
                linkFolder += "/";
            }

            using (StreamReader romsFile = File.OpenText(file))
            {
                using (StreamWriter symScript = File.CreateText(_SymScriptFile))
                {
                    //symScript.WriteLine(_Bash);
                    string? rom = romsFile.ReadLine();
                    while (rom != null)
                    {
                        string region = "";
                        if (rom.Contains("(USA"))
                        {
                            region = _USA;
                        }
                        else if (rom.Contains("(Japan"))
                        {
                            region = _Japan;
                        }
                        else if (rom.Contains("(Korea"))
                        {
                            region = $"{_Other}{_Korea}";
                        }
                        else if (rom.Contains("(Australia"))
                        {
                            region = $"{_Other}{_Australia}";
                        }
                        else if (rom.Contains("(Netherlands"))
                        {
                            region = $"{_Other}{_Netherlands}";
                        }
                        else if (rom.Contains("(France"))
                        {
                            region = $"{_Other}{_France}";
                        }
                        else if (rom.Contains("(Germany"))
                        {
                            region = $"{_Other}{_Germany}";
                        }
                        else if (rom.Contains("(Spain"))
                        {
                            region = $"{_Other}{_Spain}";
                        }
                        else if (rom.Contains("(Russia"))
                        {
                            region = $"{_Other}{_Russia}";
                        }
                        else if (rom.Contains("(Italy"))
                        {
                            region = $"{_Other}{_Italy}";
                        }
                        else if (rom.Contains("(Sweden"))
                        {
                            region = $"{_Other}{_Sweden}";
                        }
                        else if (rom.Contains("(Canada"))
                        {
                            region = $"{_Other}{_Canada}";
                        }
                        else if (rom.Contains("(Asia"))
                        {
                            region = $"{_Other}{_Asia}";
                        }
                        else
                        {
                            region = _Europe;
                        }

                        rom = rom.Replace(" ", @"\ ");
                        rom = rom.Replace("'", @"\'");
                        rom = rom.Replace("(", @"\(");
                        rom = rom.Replace(")", @"\)");
                        rom = rom.Replace("!", @"\!");
                        rom = rom.Replace(",", @"\,");
                        rom = rom.Replace("&", @"\&");
                        rom = rom.Replace("^", @"\^");

                        symScript.Write($"{_SymlinkCmd} {romsFolder}{rom} {linkFolder}{region}{rom}\n");
                        rom = romsFile.ReadLine();
                    }
                }
            }
        }
    }
}
