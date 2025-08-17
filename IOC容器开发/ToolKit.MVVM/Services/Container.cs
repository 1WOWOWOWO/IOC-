using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ToolKit.MVVM.Attributes;
using ToolKit.MVVM.Enums;
using ToolKit.MVVM.Extensions;
using ToolKit.MVVM.Interfaces;

namespace ToolKit.MVVM.Services
{
    public class Container : IContainer
    {
        public static Container Default { get; private set; } = new Lazy<Container>().Value;
        public IModuleManager ModuleManager { get; set; } = new ModuleManager();
        private readonly string _defaultKey = Guid.NewGuid().ToString();


        /// <summary>
        /// 接口与子类的映射字典
        /// </summary>
        private readonly ConcurrentDictionary<Type, Type> _interfaceMaps = new ConcurrentDictionary<Type, Type>();
        /// <summary>
        /// 接口与构造器的映射字典
        /// </summary>
        private readonly ConcurrentDictionary<Type, ConstructorInfo> _constructors = new ConcurrentDictionary<Type, ConstructorInfo>();
        /// <summary>
        /// 记录已构造的实例注册字典
        /// </summary>
        private readonly ConcurrentDictionary<Type, Dictionary<string, object>> _instancesRegistry = new ConcurrentDictionary<Type, Dictionary<string, object>>();
        /// <summary>
        /// 委托工厂集合
        /// </summary>
        private readonly ConcurrentDictionary<Type, Dictionary<string, Delegate>> _factories = new ConcurrentDictionary<Type, Dictionary<string, Delegate>>();



        public void Register<TInterface, TImplementation>()
            where TInterface : class
            where TImplementation : class
        {
            Type interfaceType = typeof(TInterface);
            Type serviceType = typeof(TImplementation);

            if (!_interfaceMaps.ContainsKey(interfaceType))
            {
                _interfaceMaps.TryAdd(interfaceType, serviceType);
                _constructors.TryAdd(serviceType, serviceType.GetConstructorInfo(_interfaceMaps));

                //添加当前Type的构造器 
            }


            //to do 执行真正的注册代码
            Func<TInterface> factory = Resolve<TInterface>;
            DoRegister(interfaceType, factory, _defaultKey);
        }


        public void Register<TImplementation>() where TImplementation : class
        {
            Type serviceType = typeof(TImplementation);
            Register(serviceType);
            //if (!_interfaceMaps.ContainsKey(serviceType))
            //{
            //    _interfaceMaps.TryAdd(serviceType, serviceType);//添加当前Type的构造器
            //}
        }


        public void Register(List<Type> types)
        {
            if (types == null)
                return;

            foreach (Type serviceType in types)
            {
                var attributes = serviceType.GetDependencyInjectionAttribute();

                foreach (var attribute in attributes)
                {
                    if (attribute.InterfaceTypes.Length == 0)
                    {
                        Register(serviceType);//todo 以类型的Type为key值注册类型到字典中
                    }
                    else
                    {
                        foreach (var interfacetype in attribute.InterfaceTypes)
                        {
                            Register(interfacetype, serviceType);//todo 以接口的Type为Key值注册类型到字典中
                        }
                    }
                }
            }
        }

        public void Register(Type interfaceType, Type serviceType)
        {
            if (!_interfaceMaps.ContainsKey(interfaceType))
            {
                _interfaceMaps.TryAdd(interfaceType, serviceType);
                _constructors.TryAdd(serviceType, serviceType.GetConstructorInfo(_interfaceMaps));//添加当前Type的构造器
            }

            Func<Type, object> factory = Resolve;//第一种   非匿名方法

            if (_factories.ContainsKey(interfaceType))
            {
                if (_factories[interfaceType].ContainsKey(_defaultKey))
                    return;

                _factories[interfaceType].TryAdd(_defaultKey, factory);
            }
            else
            {
                var list = new Dictionary<string, Delegate>();
                list.TryAdd(_defaultKey, factory);
                _factories.TryAdd(interfaceType, list);
            }
        }

        /// <summary>
        /// 以类型的Type为key值注册类型到字典中
        /// </summary>
        /// <param name="type"></param>
        public void Register(Type type)
        {
            if (!_interfaceMaps.ContainsKey(type))
            {
                _interfaceMaps.TryAdd(type, type);
                _constructors.TryAdd(type, type.GetConstructorInfo(_interfaceMaps));//添加道歉Type的构造器
            }

            Func<Type, object> factory = Resolve;//第一种   非匿名方法

            ////第二种。使用匿名方法
            //factory = delegate
            //{
            //    var constructor = _constructors.ContainsKey(type) ? _constructors[type] : type.GetConstructorInfo(_interfaceMaps);
            //    var parameterInfos = constructor.GetParameters();
            //    if (parameterInfos.Length == 0)
            //    {
            //        return constructor.Invoke(new object[0]);  //以构造器创建实例（无参）
            //    }

            //    var parameters = new object[parameterInfos.Length];
            //    foreach (var item in parameterInfos)
            //    {
            //        parameters[item.Position] = GetService(item.ParameterType);  //以构造器创建实例（有参）
            //    }

            //    return constructor.Invoke(parameters);
            //};






            if (_factories.ContainsKey(type))
            {
                if (_factories[type].ContainsKey(_defaultKey))
                    return;

                _factories[type].TryAdd(_defaultKey, factory);
            }
            else
            {
                var list = new Dictionary<string, Delegate>();
                list.TryAdd(_defaultKey, factory);
                _factories.TryAdd(type, list);
            }
        }

        private object Resolve(Type type)
        {
            var constructor = _constructors.ContainsKey(type) ? _constructors[type] : type.GetConstructorInfo(_interfaceMaps);
            var parameterInfos = constructor.GetParameters();
            if (parameterInfos.Length == 0)
            {
                return constructor.Invoke(new object[0]);  //以构造器创建实例（无参）
            }

            var parameters = new object[parameterInfos.Length];
            foreach (var item in parameterInfos)
            {
                parameters[item.Position] = GetService(item.ParameterType);  //以构造器创建实例（有参）
            }

            return constructor.Invoke(parameters);
        }



        private void DoRegister<T>(Type interfaceType, Func<T> factory, string key)
        {
            if (_factories.ContainsKey(interfaceType))
            {
                if (_factories[interfaceType].ContainsKey(key))
                    return;

                _factories[interfaceType].Add(key, factory);
            }
            else
            {
                var list = new Dictionary<string, Delegate>();
                list.TryAdd(key, factory);
                _factories.TryAdd(interfaceType, list);
            }
        }






        /// <summary>
        /// 创建实例
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        private T Resolve<T>()
        {
            var interfaceType = typeof(T);
            var constructor = _constructors.ContainsKey(interfaceType)
                ? _constructors[interfaceType]
                : interfaceType.GetConstructorInfo(_interfaceMaps);
            var parameterInfos = constructor.GetParameters();
            if (parameterInfos.Length == 0)
            {
                return (T)constructor.Invoke(new object[0]);
            }

            var parameters = new object[parameterInfos.Length];
            foreach (var param in parameterInfos)
            {
                parameters[param.Position] = GetService(param.ParameterType);//获取参数对象
            }
            return (T)constructor.Invoke(parameters);
        }
        public object GetService(string viewName)
        {
            Dictionary<string, object> instances = null;
            var views = _instancesRegistry.Where(c => c.Key.Name == viewName);
            if (views.Count() > 0)
            {
                instances = views.FirstOrDefault().Value;
                return instances.Values.FirstOrDefault();
            }
            else
            {
                instances = new Dictionary<string, object>();
                var factory = _factories.FirstOrDefault(c => c.Key.Name == viewName);
                var interfaceType = factory.Key;
                if (object.ReferenceEquals(interfaceType, null) || object.ReferenceEquals(factory, null))
                {
                    throw new NullReferenceException($"{viewName}没有在IOC中注册");
                }
                var key = _defaultKey;
                object instance = null;
                if (_factories.ContainsKey(interfaceType) && _factories[interfaceType].ContainsKey(key))
                {
                    var t = _factories[interfaceType][key];
                    var p = t.Method.GetParameters();
                    if (p.Length == 1)
                    {
                        instance = _factories[interfaceType][key].DynamicInvoke(interfaceType);
                    }
                    else
                    {
                        instance = _factories[interfaceType][key].DynamicInvoke(null);
                    }
                }
                else if (_factories[interfaceType].ContainsKey(_defaultKey))
                {
                    var t = _factories[interfaceType][key];
                    var p = t.Method.GetParameters();
                    if (p.Length == 1)
                    {
                        instance = _factories[interfaceType][key].DynamicInvoke(interfaceType);
                    }
                    else
                    {
                        instance = _factories[interfaceType][key].DynamicInvoke(null);
                    }
                }

                if (instances != null)
                {
                    var lifetime = GetLifetime(instance.GetType());
                    if (lifetime == null || lifetime == Lifetime.Singleton)
                    {
                        if (!_instancesRegistry.ContainsKey(interfaceType))
                        {
                            instances.Add(key, instance);
                            _instancesRegistry.TryAdd(interfaceType, instances);
                        }
                    }

                }

                //DataContext自动绑定view与viewmodel
                var viewAttribute = GetViewAttribute(instance);
                if (viewAttribute != null)
                {
                    AutoBindViewModel(instance);
                }

                return instance;
            }
        }

        public T GetService<T>()
        {
            return (T)GetService(typeof(T));
        }

        public object GetService(Type Type)
        {
            return DoGetService(Type, _defaultKey);
        }

        private object DoGetService(Type interfaceType, string key)
        {
            key = string.IsNullOrEmpty(key) ? _defaultKey : key;
            Dictionary<string, object> instances = null;
            if (!_instancesRegistry.ContainsKey(interfaceType))
            {
                instances = new Dictionary<string, object>();
            }
            else
            {
                instances = _instancesRegistry[interfaceType];
            }

            if (instances != null && instances.ContainsKey(key))
            {
                return instances[key];
            }

            object instance = null;
            if (_factories.ContainsKey(interfaceType) && _factories[interfaceType].ContainsKey(key))
            {
                var t = _factories[interfaceType][key];
                var p = t.Method.GetParameters();
                if (p.Length == 1)
                {
                    instance = _factories[interfaceType][key].DynamicInvoke(interfaceType);
                }
                else
                {
                    instance = _factories[interfaceType][key].DynamicInvoke(null);
                }
            }
            else if (_factories[interfaceType].ContainsKey(_defaultKey))
            {
                var t = _factories[interfaceType][key];
                var p = t.Method.GetParameters();
                if (p.Length == 1)
                {
                    instance = _factories[interfaceType][key].DynamicInvoke(interfaceType);
                }
                else
                {
                    instance = _factories[interfaceType][key].DynamicInvoke(null);
                }
            }

            if (instance != null)
            {
                //自动注册
                var lifetime = GetLifetime(instance.GetType());  //默认是单例形式注入
                if (lifetime == null || lifetime == Lifetime.Singleton)
                {
                    if (!_instancesRegistry.ContainsKey(interfaceType))
                    {
                        instances.TryAdd(key, instance);
                        _instancesRegistry.TryAdd(interfaceType, instances);
                    }
                }
            }

            //DataContext自动绑定View与 ViewModel
            var viewAttribute = GetViewAttribute(instance);
            if (viewAttribute != null)
            {
                AutoBindViewModel(instance);
            }

            return instance;
        }

        /// <summary>
        /// 获取类型的DependencyInjectionAttribute特性
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private Lifetime? GetLifetime(Type type)
        {
            var attribute = type.GetCustomAttribute<DependencyInjectionAttribute>();
            if (attribute != null)
            {
                return attribute.Lifetime;
            }
            return null;
        }


        /// <summary>
        /// 获取view的ViewAttribute特性
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        private ViewAttribute GetViewAttribute(object view)
        {
            var type = view.GetType();
            return view.GetType().GetCustomAttribute<ViewAttribute>();
        }

        /// <summary>
        /// View和ViewModel的自动绑定
        /// </summary>
        /// <param name="view"></param>
        private void AutoBindViewModel(object view)
        {
            if (view is FrameworkElement element)
            {
                var viewType = view.GetType();
                var viewFullName = viewType.FullName;
                viewFullName = viewFullName.Replace(".Views.", ".ViewModels.");
                var viewAssemblyName = viewType.GetTypeInfo().Assembly.FullName;
                var suffix = viewFullName.EndsWith("View") ? "Model" : "ViewModel";
                var viewModelName = string.Format(CultureInfo.InvariantCulture, "{0}{1},{2}", viewFullName, suffix, viewAssemblyName);
                var viewModelType = Type.GetType(viewModelName);
                var viewModel = GetService(viewModelType);
                element.DataContext = viewModel;

            }
        }


    }
}
