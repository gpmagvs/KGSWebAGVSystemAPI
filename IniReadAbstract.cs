using IniParser;
using IniParser.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KGSWebAGVSystemAPI
{
    public class IniReadAbstract
    {
        public readonly string iniFilePath = string.Empty;
        public IniReadAbstract(string iniFilePath)
        {
            this.iniFilePath = iniFilePath;
        }

        public IniData ReadIniFile()
        {
            try
            {

                List<string> lines = File.ReadAllLines(iniFilePath).ToList();
                lines = lines.Where(line => !line.StartsWith("//")).ToList();


                string tempFilePath = Path.GetTempFileName().Replace("tmp", "ini");

                using (var fs = new FileStream(
                           tempFilePath,
                           FileMode.Create,
                           FileAccess.ReadWrite))
                using (var sw = new StreamWriter(fs))
                {
                    foreach (var line in lines)
                        sw.WriteLine(line);
                    sw.Flush();
                }

                var parser = new FileIniDataParser();
                IniData data = parser.ReadFile(tempFilePath);
                File.Delete(tempFilePath);
                return data;

            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
