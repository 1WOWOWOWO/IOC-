using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ToolKit.MVVM.Helpers
{
    public class FileHelper
    {
        private static readonly string extensionName = ".dll";

        /// <summary>
        /// 返回指定目录下的所有程序集
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static List<Assembly> GetAssemblies(string path)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(path);

            if (directoryInfo.Exists)
            {
                var files = directoryInfo.GetFiles().Where(t => t.Extension.ToLower() == extensionName.ToLower()); //对文件进行过滤，只要.dll的动态链接库文件
                List<Assembly> result = new List<Assembly>();
                foreach (FileInfo file in files)
                {
                    result.Add(Assembly.LoadFrom(file.FullName));
                }
                return result;
            }

            return new List<Assembly>();
        }
    }
}
