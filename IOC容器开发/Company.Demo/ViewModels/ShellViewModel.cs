using Company.Database.Entities;
using Company.Database.Interfaces;
using Company.Demo.Models;
using Company.Demo.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using ToolKit.MVVM.Attributes;
using ToolKit.MVVM.Bindings;
using ToolKit.MVVM.Events;

namespace Company.Demo.ViewModels
{
    [DependencyInjection(ToolKit.MVVM.Enums.Lifetime.Singleton)]
    public class ShellViewModel : ObservableObject
    {
        private string title = "IOC Framework";
        public string Title
        {
            get { return title; }
          //  set { title = value; OnPropertyChanged(); }
          set=>SetProperty(ref title,value);
        }
        public ICommand LoadedCommand { get; }
        private ContentControl container = null;
        private IUserRepository UserRepository { get; }

        public ShellViewModel(LoginView loginView, IUserRepository userRepository)
        {
            Title = "IOC Framework By Eirc Created";
            UserRepository = userRepository;
            // LoadedCommand = new RelayCommand(Loaded);

            //LoadedCommand = new RelayCommand(Loaded, CanExecute);

            LoadedCommand = new RelayCommand<ContentControl>(view =>
            {
                container = view;
                container.Content = loginView;
            });


            //首次启动系统，创建管理员账户
            var user = UserRepository.GetAll().FirstOrDefault();
            if (user == null)
            {
                User newUser = new User();
                newUser.UserName = "admin";
                newUser.Password = "admin";
                newUser.InsertTime = DateTime.Now;
                int count = userRepository.Insert(newUser);
                if (count > 0)
                {
                    MessageBox.Show("首次启动系统，已创建默认管理员账户：admin/admin");
                }
            }

            //订阅登录成功事件
            EventBus.Default.Subscribe<LoginMessage>((sender, message) =>
            {
                MessageBox.Show($"登录成功\r\nsender:{sender}\r\nmessage:{message}");

                //切换到主界面
                container.Content = App.Current.Container.GetService<MainView>();
            });


            Task.Factory.StartNew(() =>
            {
                Thread.Sleep(2500);

                Title = "New Title New IOC Framework";
            });
        }

        private bool CanExecute()
        {
            if (DateTime.Now.Second % 2 == 0)
                return true;
            else return false;
        }

        private void Loaded()
        {
            MessageBox.Show($"Loaded! {DateTime.Now}");
        }
    }
}
