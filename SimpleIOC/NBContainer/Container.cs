using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace NBContainer
{
    public class Container : IContainer
    {
        public static IContainer Default { get; set; } = new Lazy<Container>().Value;
        /// <summary>
        /// 接口-实现类
        /// </summary>
        private ConcurrentDictionary<Type, Type> maps = new ConcurrentDictionary<Type, Type>();
        public T GetService<T>()
        {
            var serviceType = typeof(T);
            var result = maps.TryGetValue(serviceType, out var service);
            if (result == false)
            {
                throw new KeyNotFoundException($"容器中不包含{serviceType}");
            }
            object obj = DoGetService(serviceType);
            return (T)obj;
        }

        /// <summary>
        /// 创建无参构造函数的实例
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private object DoGetService(Type type)
        {
            ConstructorInfo[] constructorInfos = type.GetConstructors();
            List<object> parameters=new List<object>();
            if (constructorInfos.Length > 0)
            {
                ConstructorInfo constructor = constructorInfos[0];
                foreach (var param in constructor.GetParameters())
                {
                    //获取参数的类型
                    var paramType = param.ParameterType;
                    //获取该类型的映射Type
                    if (!maps.TryGetValue(paramType, out Type implementation))
                    {
                        throw new KeyNotFoundException($"容器中不包含{paramType.FullName}");
                    }

                    var Paraminstance=DoGetService(implementation);//递归调用
                    parameters.Add(Paraminstance);
                }
            }



            var obj = Activator.CreateInstance(type, parameters.ToArray());
            return obj;
        }

        public void Register<TInterface, TImplementation>()
            where TInterface : class
            where TImplementation : class
        {
            var interfaceType = typeof(TInterface);
            var serviceType = typeof(TImplementation);

            if (!maps.ContainsKey(interfaceType)) //以接口形式注册
            {
                var result = maps.TryAdd(interfaceType, serviceType);
                if (!result)
                {
                    throw new Exception($"{interfaceType},{serviceType} 注册失败");
                }
            }

            //以子类注册
            Register<TImplementation>();

        }

        public void Register<TImplementation>() where TImplementation : class
        {
            var serviceType = typeof(TImplementation);
            if (!maps.ContainsKey(serviceType))
            {
                var result = maps.TryAdd(serviceType, serviceType);
                if (!result)
                {
                    throw new Exception($"{serviceType} 注册失败");
                }
            }
        }
    }
}
