using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToolKit.MVVM.Interfaces
{
    public interface IContainer
    {
        /// <summary>
        /// 模块管理器，负责添加模块和初始化模块
        /// </summary>
        IModuleManager ModuleManager { get; }

        /// <summary>
        /// 注册服务
        /// </summary>
        /// <typeparam name="TInterface">接口</typeparam>
        /// <typeparam name="TImplementation">实现接口的子类</typeparam>
        void Register<TInterface, TImplementation>() where TInterface : class where TImplementation : class;

        /// <summary>
        /// 注册服务
        /// </summary>
        /// <typeparam name="TImplementation">实现类</typeparam>
        void Register<TImplementation>() where TImplementation : class;

        /// <summary>
        /// 注册集合中的所有类型
        /// </summary>
        /// <param name="types"></param>
        void Register(List<Type> types);

        /// <summary>
        /// 获取服务
        /// </summary>
        /// <typeparam name="T">指定类型</typeparam>
        /// <returns>从容器中获取指定类型的实例</returns>
        T GetService<T>();
    }
}
