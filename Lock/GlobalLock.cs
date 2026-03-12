using System;
using System.Collections.Generic;
using System.Text;

namespace AutoScrewDriver.Lock
{
    public class GlobalLock
    {
        public static object TcpLock = new ();
    }
}
