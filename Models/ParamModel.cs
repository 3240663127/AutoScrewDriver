using System;
using System.Collections.Generic;
using System.Text;

namespace AutoScrewDriver.Models
{
    public class ParamModel
    {
        public int ID { get; set; }
        public ushort TargetTorque { get; set; }
        public ushort MaxTorque { get; set; }
        public ushort MinTorque { get; set; }
        public ushort TargetDepth { get; set; }
        public ushort MaxDepth { get; set; }
        public ushort MinDepth { get; set; }
        
        public ushort ScrewLockSpeed { get; set; }
        public ushort ScrewDropSpeed { get; set; }
        public ushort ScrewUpSpeed { get; set; }
        public ushort ScrewLockTimeout { get; set; }
    }

}
