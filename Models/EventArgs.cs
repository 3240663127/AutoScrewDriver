using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace AutoScrewDriver.Models
{
    public class EventHandlerArgs : EventArgs
    {
        public string Message { get; set; }
        public bool IsError { get; set; }
        public bool IsShow { get; set; }
        public bool IsLog { get; set; }
        public EventHandlerArgs(string message, bool isError = true, bool isShow = true, bool isLog = true) 
        {
            Message = message;
            IsError = isError;
            IsShow = isShow;
            IsLog = isLog;
        }
    }

}
