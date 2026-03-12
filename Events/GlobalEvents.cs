using System;
using System.Collections.Generic;
using System.Text;
using AutoScrewDriver.Models;

namespace AutoScrewDriver.Events
{
    public static class GlobalEvents
    {

        public static event EventHandler<EventHandlerArgs> EventData;
        public static void OnEvent(object sender, EventHandlerArgs e)
        {
            EventData?.Invoke(sender, e);
        }

        public static EventHandler IsRunningChanged;
        public static EventHandler WorkModeChanged;
    }
}
