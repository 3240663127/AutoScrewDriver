using System;
using System.Collections.Generic;
using System.Text;

namespace AutoScrewDriver.Models
{
    public class ProductLog
    {
        public int ID { get; set; }
        public int Production { get; set; }
        public double GoodProduction { get; set; }
        public double BadProduction { get; set; }
        public DateTime Date { get; set; }
    }

}
