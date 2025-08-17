using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToolKit.MVVM.Interfaces
{
    /// <summary>
    /// 定义模块化应用程序中功能单元的核心契约。
    /// 实现此接口的类充当依赖注入的注册入口点，用于组织和管理特定功能模块内的相关服务注册。
    /// </summary>
    public interface IModule
    {
        /// <summary>
        /// 在指定的依赖注入容器中注册当前模块相关的类型
        /// </summary>
        /// <param name="container"></param>
        void RegisterType(IContainer container);
    }
}
