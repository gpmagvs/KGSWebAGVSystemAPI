using IniParser.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KGSWebAGVSystemAPI.Sys
{
    public class LogicIniParser : IniReadAbstract
    {
        public LogicIniParser(string iniFilePath) : base(iniFilePath)
        {
        }

        public string GetCurrentMapFileNameWithoutExtension()
        {
            IniData _inidata = ReadIniFile();
            return _inidata["MapInfo"]["CurrentMap"];
        }

    }
}
