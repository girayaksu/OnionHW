using OnionHW.Application.DTOClasses;
using OnionHW.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHW.Application.ManagerInterfaces
{
    public interface IAppUserProfileManager : IManager<AppUserProfileDto, AppUserProfile>
    {
    }
}
