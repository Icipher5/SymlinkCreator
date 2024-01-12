using System;
using System.Collections.Generic;
using System.IO;

namespace SymlinkCreator
{
    class Program
    {
        private static readonly string _SymlinkCmd = "ln -s";
        private static readonly string _RemoveDir = "rm -r";
        private static readonly string _MakeDir = "mkdir";

        private static readonly string _TempFile = "temp";
        private static string _SymScriptFile = "symlinks.sh";

        private static readonly string _Japan = @"2\ Japan/";
        private static readonly string _Europe = @"2\ Europe/";
        private static readonly string _USA = @"1\ US/";
        private static readonly string _Other = @"2\ Other\ Regions/";
        private static readonly string _Australia = @"Australia/";
        private static readonly string _Netherlands = @"Netherlands/";
        private static readonly string _France = @"France/";
        private static readonly string _Germany = @"Germany/";
        private static readonly string _Spain = @"Spain/";
        private static readonly string _Russia = @"Russia/";
        private static readonly string _Italy = @"Italy/";
        private static readonly string _Korea = @"Korea/";
        private static readonly string _Sweden = @"Sweden/";
        private static readonly string _Canada = @"Canada/";
        private static readonly string _Asia = @"Asia/";

        private static readonly string _Disc = @"(Disc";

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
            if (args.GetLength(0).ToString() == "4")
            {
                _SymScriptFile = args[3];
                if (!_SymScriptFile.EndsWith(".sh"))
                {
                    _SymScriptFile += ".sh";
                }
            }

            romsFolder = romsFolder.Replace(" ", @"\ ");
            if (!romsFolder.EndsWith('/'))
            {
                romsFolder += "/";
            }
            if (!linkFolder.EndsWith('/'))
            {
                linkFolder += "/";
            }

            List<string> countryFolders = new();
            using (StreamReader romsFile = File.OpenText(file))
            {
                using StreamWriter symScript = File.CreateText(_TempFile);
                var rom = romsFile.ReadLine();
                while (rom != null)
                {
                    string region = "";
                    if (rom.Contains("(USA") || rom.Contains("(World"))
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
                        AddToList(ref countryFolders, $"{_Other}");
                    }
                    else if (rom.Contains("(Australia"))
                    {
                        region = $"{_Other}{_Australia}";
                        AddToList(ref countryFolders, $"{_Other}");
                    }
                    else if (rom.Contains("(Netherlands"))
                    {
                        region = $"{_Other}{_Netherlands}";
                        AddToList(ref countryFolders, $"{_Other}");
                    }
                    else if (rom.Contains("(France"))
                    {
                        region = $"{_Other}{_France}";
                        AddToList(ref countryFolders, $"{_Other}");
                    }
                    else if (rom.Contains("(Germany"))
                    {
                        region = $"{_Other}{_Germany}";
                        AddToList(ref countryFolders, $"{_Other}");
                    }
                    else if (rom.Contains("(Spain"))
                    {
                        region = $"{_Other}{_Spain}";
                        AddToList(ref countryFolders, $"{_Other}");
                    }
                    else if (rom.Contains("(Russia"))
                    {
                        region = $"{_Other}{_Russia}";
                        AddToList(ref countryFolders, $"{_Other}");
                    }
                    else if (rom.Contains("(Italy"))
                    {
                        region = $"{_Other}{_Italy}";
                        AddToList(ref countryFolders, $"{_Other}");
                    }
                    else if (rom.Contains("(Sweden"))
                    {
                        region = $"{_Other}{_Sweden}";
                        AddToList(ref countryFolders, $"{_Other}");
                    }
                    else if (rom.Contains("(Canada"))
                    {
                        region = $"{_Other}{_Canada}";
                        AddToList(ref countryFolders, $"{_Other}");
                    }
                    else if (rom.Contains("(Asia"))
                    {
                        region = $"{_Other}{_Asia}";
                        AddToList(ref countryFolders, $"{_Other}");
                    }
                    else
                    {
                        region = _Europe;
                    }
                    AddToList(ref countryFolders, region);

                    //if (rom.Contains(_Disc))
                    //{
                    //    var index = rom.LastIndexOf(_Disc);
                    //    rom = rom.Remove(index, 8);
                    //}

                    rom = rom.Replace(" ", @"\ ");
                    rom = rom.Replace("'", @"\'");
                    rom = rom.Replace("(", @"\(");
                    rom = rom.Replace(")", @"\)");
                    rom = rom.Replace("!", @"\!");
                    rom = rom.Replace(",", @"\,");
                    rom = rom.Replace("&", @"\&");
                    rom = rom.Replace("^", @"\^");
                    rom = rom.Replace(";", @"\;");

                    symScript.Write($"{_SymlinkCmd} {romsFolder}{rom} {linkFolder}{region}{rom}\n");
                    rom = romsFile.ReadLine();
                }
            }

            using (StreamReader tempFile = File.OpenText(_TempFile))
            {
                using StreamWriter symScript = File.CreateText(_SymScriptFile);
                // remove old links
                symScript.Write($"{_MakeDir} {linkFolder}\n");
                foreach (var regionFolder in countryFolders)
                {
                    if (regionFolder.IndexOf($"/") == regionFolder.Length - 1)
                    {
                        symScript.Write($"{_RemoveDir} {linkFolder}{regionFolder}\n");
                    }
                    symScript.Write($"{_MakeDir} {linkFolder}{regionFolder}\n");
                }

                symScript.Write(tempFile.ReadToEnd());
            }

            File.Delete(_TempFile);
        }

        private static void AddToList(ref List<string> countries, string region)
        {
            if (!countries.Contains(region))
            {
                countries.Add(region);
            }
        }
    }
}
