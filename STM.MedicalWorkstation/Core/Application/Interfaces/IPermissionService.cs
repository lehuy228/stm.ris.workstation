using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STM.MedicalWorkstation.Application.Interfaces
{
    public interface IPermissionService
    {
        bool HasPermission(string permission);
    }
}
