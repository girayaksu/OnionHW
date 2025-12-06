using OnionHW.Contract.RepositoryInterfaces;
using OnionHW.Domain.Entities;
using OnionHW.Persistence.ContextClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHW.Persistence.RepositoryConcretes
{
    public class AppUserProfileRepository(MyContext context) : BaseRepository<AppUserProfile>(context),IAppUserProfileRepository
    {
    }
}
