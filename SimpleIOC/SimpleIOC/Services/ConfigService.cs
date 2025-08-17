using SimpleIOC.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SimpleIOC.Services
{
    public class ConfigService : IConfigService
    {
        public string LogContent { get; set; }
        public ConfigService(ILogService logService)
        {
            LogContent = logService.Content;
        }
        public string ConfigName { get; set; } = "系统服务参数设置";

        public void Write()
        {
            MessageBox.Show(LogContent);
        }
    }
}
