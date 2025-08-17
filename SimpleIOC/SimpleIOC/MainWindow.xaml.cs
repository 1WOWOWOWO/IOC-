using NBContainer;
using SimpleIOC.Interface;
using SimpleIOC.Services;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SimpleIOC
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Container.Default.Register<IConfigService, ConfigService>();
            Container.Default.Register<ILogService, LogService>();
            var res = Container.Default.GetService<ConfigService>();
            res.Write();
        }
    }
}