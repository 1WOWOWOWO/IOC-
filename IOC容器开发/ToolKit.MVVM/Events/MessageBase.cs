using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToolKit.MVVM.Events
{
    /// <summary>
    /// 事件数据包
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class MessageBase<T>
    {
        public T Value { get; set; }

        public MessageBase(T value)
        {
            Value = value;
        }
    }
}
