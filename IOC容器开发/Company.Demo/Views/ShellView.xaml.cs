using Company.Application.Data.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Company.Application.Data.Interfaces;
using Company.Database;
using System.Data.SqlTypes;
using Company.Demo.ViewModels;
using ToolKit.MVVM.Attributes;

namespace Company.Demo.Views
{
    /// <summary>
    /// ShellView.xaml 的交互逻辑
    /// </summary>
    [DependencyInjection(ToolKit.MVVM.Enums.Lifetime.Singleton)]
    [View]
    public partial class ShellView : Window
    {
        public ShellView()
        {
            InitializeComponent();


            //var vm = App.Current.Container.GetService<ShellViewModel>();
            //// s1.DataContext=App.Current.Container.GetService<ShellViewModel>();
            //DataContext = vm;



            //var s2 = App.Current.Container.GetService<IReceiveDataService>();
            
        }
    }
}
