using AutoMapper;
using OnionHW.Application.DTOClasses;
using OnionHW.Application.ManagerInterfaces;
using OnionHW.Contract.RepositoryInterfaces;
using OnionHW.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHW.InnerInfrastructure.ManagerConcretes
{
    public class AppUserManager(IAppUserRepository repository,IMapper mapper) : BaseManager<AppUserDto,AppUser>(repository,mapper),IAppUserManager
    {
        private readonly IAppUserRepository _repository = repository;
    }
}
