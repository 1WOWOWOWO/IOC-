using Company.Database.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToolKit.MVVM.Events;

namespace Company.Demo.Models
{
    /// <summary>
    /// 用户登录成功引发事件时传递的参数
    /// </summary>
    public class LoginMessage : MessageBase<User>
    {
        public LoginMessage(User value) : base(value)
        {
        }
    }
}
