using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ToolKit.MVVM.Helpers;
using ToolKit.MVVM.Interfaces;

namespace ToolKit.MVVM.Services
{
    public class ModuleManager : IModuleManager
    {
        /// <summary>
        /// 模块所在的文件夹目录
        /// </summary>
        public string ModuleCatalog { get; set; } = string.Empty;


        /// <summary>
        /// 模块类映射字典   全名称——> 模块类型
        /// </summary>
        public ConcurrentDictionary<string, Type> ModuleMaps { get; set; } = new ConcurrentDictionary<string, Type>();

        /// <summary>
        /// 模块类实例集合   全名称——> 模块实例   
        /// </summary>
        public ConcurrentDictionary<string, object> Instances { get; set; } = new ConcurrentDictionary<string, object>();


        /// <summary>
        /// 添加模块
        /// </summary>
        /// <typeparam name="T">指定类型的模块</typeparam>
        /// <returns></returns>
        public IModuleManager AddModule<T>()
        {
            Type moduleType = typeof(T);
            if (!ModuleMaps.ContainsKey(moduleType.FullName))
            {
                ModuleMaps.TryAdd(moduleType.FullName, moduleType);
            }

            return this;
        }

        /// <summary>
        /// 添加模块
        /// </summary>
        /// <param name="moduleType">注册的模块类型</param>
        /// <returns></returns>
        public IModuleManager AddModule(Type moduleType)
        {
            if (!ModuleMaps.ContainsKey(moduleType.FullName))
            {
                ModuleMaps.TryAdd(moduleType.FullName, moduleType);
            }
            return this;
        }


        /// <summary>
        /// 初始化模块
        /// </summary>
        /// <returns></returns>
        public IModuleManager InitializeModule()
        {
            var assemblies = FileHelper.GetAssemblies(ModuleCatalog);

            foreach (Assembly assembly in assemblies)
            {
                var list = assembly.GetTypes();

                foreach (Type type in list)
                {
                    var moduleType = typeof(IModule);

                    //找模板的条件
                    //指定类型 type所实现的所有接口
                    var c = type.GetInterfaces();
                    if (type.GetInterfaces().Contains(moduleType))
                    {
                        this.AddModule(type);
                    }
                }
            }
            return this;
        }
    }
}
