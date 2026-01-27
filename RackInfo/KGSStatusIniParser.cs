using IniParser;
using IniParser.Model;
using KGSWebAGVSystemAPI.Sys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
namespace KGSWebAGVSystemAPI.RackInfo
{
    public class KGSStatusIniParser : IniReadAbstract
    {
        public KGSStatusIniParser(string iniFilePath) : base(iniFilePath)
        {
        }

        public List<string> GetRackNames()
        {
            IniData data = ReadIniFile();
            var sections = data.Sections;
            var allSectionNames = sections.Select(s => s.SectionName).ToList();

            return allSectionNames.Where(name => name.ToUpper().Contains("RACK") && name.ToUpper() != "RACK")
                                  .Select(name => name.Split('_')[0])
                                  .Distinct()
                                  .ToList();
        }
        public List<string> GetRackPortNames()
        {
            IniData data = ReadIniFile();
            var sections = data.Sections;
            var allSectionNames = sections.Select(s => s.SectionName).ToList();

            return allSectionNames.Where(name => name.ToUpper().Contains("RACK") && name.ToUpper() != "RACK")
                                  .Distinct()
                                  .ToList();
        }

        public Dictionary<string, List<KGSRackPortRecord>> GetRackPortsRecords()
        {
            IniData iniData = ReadIniFile();
            List<string> portNames = GetRackPortNames();
            List<string> rackNames = GetRackNames();
            Dictionary<string, List<KGSRackPortRecord>> rackPortRecords = rackNames.ToDictionary(rackName => rackName, rackName => new List<KGSRackPortRecord>());
            foreach (var portName in portNames)
            {
                var portData = iniData.Sections[portName];
                string rackName = portName.Split('_')[0];

                try
                {
                    int portNO = int.Parse(portName.Split('_')[1]); // PortNo, not used now
                    KGSRackPortRecord record = new KGSRackPortRecord
                    {
                        RackName = rackName,
                        PortNo = portNO,
                        TaskName = portData["TaskName"],
                        Disable = int.Parse(portData["Disable"]),
                        Carrier_Type = int.Parse(portData["Carrier_Type"]),
                        LotID = portData["LotID"],
                        Carrier_ReciveTime = portData["Carrier_ReciveTime"]
                    };


                    rackPortRecords[rackName].Add(record);

                    rackPortRecords[rackName] = rackPortRecords[rackName].OrderBy(r => r.PortNo).ToList();
                }
                catch (Exception)
                {
                    continue;
                }
            }
            return rackPortRecords;
        }

        public void Update(KGSRackPortRecord item)
        {
            IniData data = ReadIniFile();
            string key = item.RackName.Replace("WIP-", "RACK") + "_" + item.PortNo;
            var section = data[key];

            section["LotID"] = item.LotID;
            section["Disable"] = item.Disable.ToString();
            section["TaskName"] = "";


            var parser = new FileIniDataParser();
            parser.WriteFile(iniFilePath, data);
        }
    }
}
