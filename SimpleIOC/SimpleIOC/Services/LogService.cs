using SimpleIOC.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleIOC.Services
{
    public class LogService : ILogService
    {
        public string Content { get; set; } = $"{DateTime.UtcNow.ToString()}";
    }
}
