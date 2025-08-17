using Company.Demo.ViewModels;
using Company.Demo.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToolKit.MVVM.Interfaces;

namespace Company.Demo
{
    public class ShellModule : IModule
    {
        public void RegisterType(IContainer container)
        {
            container.Register<ShellView>();
            container.Register<ShellViewModel>();
        }
    }
}
