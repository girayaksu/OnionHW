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
    public class AppUserProfileManager(IAppUserProfileRepository repository, IMapper mapper) : BaseManager<AppUserProfileDto, AppUserProfile>(repository, mapper), IAppUserProfileManager
    {
        private readonly IAppUserProfileRepository _repository = repository;
    }
}
