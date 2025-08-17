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
using System.Windows.Navigation;
using System.Windows.Shapes;
using ToolKit.MVVM.Attributes;

namespace Company.Demo.Views
{
    /// <summary>
    /// LoginView.xaml 的交互逻辑
    /// </summary>
    [DependencyInjection(ToolKit.MVVM.Enums.Lifetime.Singleton)]
    [View]
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }
    }
}
