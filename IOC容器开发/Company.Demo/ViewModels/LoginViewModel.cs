using Company.Database.Entities;
using Company.Database.Interfaces;
using Company.Demo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ToolKit.MVVM.Attributes;
using ToolKit.MVVM.Bindings;
using ToolKit.MVVM.Events;

namespace Company.Demo.ViewModels
{
    [DependencyInjection(ToolKit.MVVM.Enums.Lifetime.Singleton)]
    public class LoginViewModel
    {
        private User user = new User() { UserName = "admin", Password = "admin" };

        public User User
        {
            get { return user; }
            set { user = value; }
        }


        public ICommand LoginCommand { get; }
        private IUserRepository UserRepository { get; }

        public LoginViewModel(IUserRepository userRepository)
        {
            UserRepository = userRepository;
            LoginCommand = new RelayCommand(Login);
        }

        public void Login()
        {
            //用户登录
            var entity=UserRepository.GetAll().FirstOrDefault(t=>t.UserName==User.UserName && t.Password==User.Password);
            if (entity != null)
            {
                EventBus.Default.Publish(this, new LoginMessage(entity));
            }
        }
    }
}
