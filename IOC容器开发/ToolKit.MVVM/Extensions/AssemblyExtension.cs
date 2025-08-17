using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ToolKit.MVVM.Attributes;

namespace ToolKit.MVVM.Extensions
{
    public static class AssemblyExtension
    {
        /// <summary>
        /// 获取程序集中，所有标识为DependencyInjectionAttribute的类型的Type
        /// </summary>
        /// <param name="assembly"></param>
        /// <returns></returns>
        public static List<Type> GetDependencyInjectionTypes(this Assembly assembly)
        {
            var list = assembly.GetTypes();
            var type = typeof(DependencyInjectionAttribute);
            var res = list.Where(c => c.CustomAttributes.Any(a => a.AttributeType == type)).ToList();

            return res;
        }
    }
}
