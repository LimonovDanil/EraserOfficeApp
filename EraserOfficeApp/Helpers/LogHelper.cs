using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace EraserOfficeApp.Helpers
{
    public static class LogHelper
    {
        public static void LogAction(string action, string details)
        {
            string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {action} - {details}";
            File.AppendAllText("logs.txt", logEntry + Environment.NewLine);
        }
    }
}
