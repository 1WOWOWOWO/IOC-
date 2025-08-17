using Company.Application.Data.Interfaces;
using Company.Application.Data.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToolKit.MVVM.Interfaces;

namespace Company.Application.Data
{
    public class DataModule : IModule
    {
        public void RegisterType(IContainer container)
        {
            container.Register<IReceiveDataService, ReceiveDataService>();
        }
    }
}
