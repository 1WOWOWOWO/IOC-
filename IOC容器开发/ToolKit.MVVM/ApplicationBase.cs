using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ToolKit.MVVM.Extensions;
using ToolKit.MVVM.Helpers;
using ToolKit.MVVM.Interfaces;
using ToolKit.MVVM.Services;

namespace ToolKit.MVVM
{
    public abstract class ApplicationBase : Application
    {
        public Container Container => Container.Default;
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            Initialize();
        }
        private void Initialize()
        {
            //配置模块目录
            Container.ModuleManager.ModuleCatalog = SetModuleCatalog();
            //手动增加模块
            ConfigureModules(Container.ModuleManager);
            //注册模块+初始化模块
            InitializeModule(Container);
            //注册类型

            //创建主窗体
            MainWindow = CreateShell();

            //显示主窗体
            MainWindow.Show();
        }

        private void InitializeModule(Container container)
        {
            container.InitializeModules();
        }

        public virtual void ConfigureModules(IModuleManager moduleManager)
        {

        }

        public virtual string SetModuleCatalog(string moduleCatalog = @"./Modules")
        {
            return moduleCatalog;
        }

        public abstract Window CreateShell();
    }
}
