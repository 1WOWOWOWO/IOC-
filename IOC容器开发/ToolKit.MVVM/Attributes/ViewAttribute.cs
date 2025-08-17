using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToolKit.MVVM.Attributes
{
    /// <summary>
    /// 表示一个View视图。实现View与ViewModel的Datacontext自动绑定
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public class ViewAttribute : Attribute
    {
        /*
         当View被标记为此属性时，在获取view的实例时，会到ViewModels目录下面寻找其ViewModel
        并绑定到view的Datacontext属性
        条件：View必须时FrameworkElement的子类,否则不处理
         */

        public string ViewName { get; set; }

        public ViewAttribute(string viewName=null)
        {
            ViewName = viewName;
        }
    }
}
