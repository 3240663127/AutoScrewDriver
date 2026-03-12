using System;
using System.Collections.Generic;
using System.Text;

namespace AutoScrewDriver.Models
{
    public class AlarmLog
    {
        public int ID { get; set; }
        public string AlarmMsg { get; set; }
        public DateTime CreateTime { get; set; }
        public string Status { get; set; }
        public string StatusColor
        {
            get
            {
                return Status switch
                {
                    "未处理" => "Red",
                    "已处理" => "Green",
                    _ => "Gray"
                };
            }
        }
    }
}
