using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KGSWebAGVSystemAPI.RackInfo
{
    public class KGSRackPortRecord
    {
        public string RackName { get; set; } = string.Empty;
        public string TaskName { get; set; } = string.Empty;
        public int PortNo { get; set; } = 0;
        public int Disable { get; set; } = 0;
        public int Carrier_Type { get; set; } = 0;
        public string LotID { get; set; } = string.Empty;
        public string Carrier_ReciveTime { get; set; } = string.Empty;
        public int TagNumber { get; set; } = 0;

    }
}
