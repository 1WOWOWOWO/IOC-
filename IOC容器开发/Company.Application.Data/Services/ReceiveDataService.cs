using Company.Application.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToolKit.MVVM.Attributes;

namespace Company.Application.Data.Services
{
   [DependencyInjection(ToolKit.MVVM.Enums.Lifetime.Singleton,typeof(IReceiveDataService))]
    public class ReceiveDataService : IReceiveDataService
    {
        public ReceiveDataService()
        {
            Created = Guid.NewGuid().ToString();
        }

        public string Created { get; set; }

    }
}
