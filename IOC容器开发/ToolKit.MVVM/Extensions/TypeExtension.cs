using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ToolKit.MVVM.Attributes;

namespace ToolKit.MVVM.Extensions
{
    /// <summary>
    /// 获取类型的构造器，返回参数最多的构造器
    /// </summary>
    public static class TypeExtension
    {
        /// <summary>
        /// 获取类型的构造器
        /// </summary>
        /// <param name="serviceType"></param>
        /// <param name="_interfaceMaps"></param>
        /// <returns></returns>
        public static ConstructorInfo GetConstructorInfo(this Type serviceType, ConcurrentDictionary<Type, Type> _interfaceMaps)
        {
            Type t;
            if (_interfaceMaps.ContainsKey(serviceType))
            {
                t = _interfaceMaps[serviceType] ?? serviceType;
            }
            else
            {
                t = serviceType;
            }

            var constructorInfos = t.GetConstructors();
            return constructorInfos.OrderByDescending(t => t.GetParameters().Length).First();
        }


        /// <summary>
        /// 获取类型的DependencyInjection特性
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static IEnumerable<DependencyInjectionAttribute> GetDependencyInjectionAttribute(this Type type)
        {
            var typeInfo = type.GetTypeInfo();
            return typeInfo.GetCustomAttributes<DependencyInjectionAttribute>();
        }
    }
}
