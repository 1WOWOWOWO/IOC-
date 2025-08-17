using Company.Demo.Views;
using System.Configuration;
using System.Data;
using System.Windows;
using ToolKit.MVVM;
using ToolKit.MVVM.Interfaces;

namespace Company.Demo
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : ApplicationBase
    {
        public new static App Current => (App)ApplicationBase.Current;
        public override Window CreateShell()
        {
            return Current.Container.GetService<ShellView>();
        }


        public override void ConfigureModules(IModuleManager moduleManager)
        {
            moduleManager.AddModule<ShellModule>();
        }
    }

}
