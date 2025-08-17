using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToolKit.MVVM.Enums;

namespace ToolKit.MVVM.Attributes
{
    /// <summary>
    /// 表示所标注的类会自动被注册到IOC容器中
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class DependencyInjectionAttribute : Attribute
    {
        public DependencyInjectionAttribute(Lifetime lifetime,params Type[] interfaceTypes)
        {
            Lifetime = lifetime;
            InterfaceTypes = interfaceTypes;
        }

        /// <summary>
        /// 生命周期
        /// </summary>
        public Lifetime Lifetime { get; set; }

        /// <summary>
        /// 类的基接口
        /// </summary>
        public Type[] InterfaceTypes { get; set; }


    }
}
