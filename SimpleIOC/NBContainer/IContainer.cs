using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NBContainer
{
    public interface IContainer
    {
        /// <summary>
        /// 注册服务
        /// </summary>
        /// <typeparam name="TInterface">接口</typeparam>
        /// <typeparam name="TImplementation">实现类</typeparam>
        void Register<TInterface, TImplementation>() where TInterface : class where TImplementation : class;

        /// <summary>
        /// 注册服务
        /// </summary>
        /// <typeparam name="TImplementation">实现类</typeparam>
        void Register<TImplementation>() where TImplementation : class;


        /// <summary>
        /// 获取示例
        /// </summary>
        /// <typeparam name="T">指定类型</typeparam>
        T GetService<T>();
    }
}
