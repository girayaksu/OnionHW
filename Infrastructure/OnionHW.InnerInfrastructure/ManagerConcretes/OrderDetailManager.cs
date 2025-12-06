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
    public class OrderDetailManager(IOrderDetailRepository repository,IMapper mapper) : BaseManager<OrderDetailDto,OrderDetail>(repository,mapper) , IOrderDetailManager
    {
        private readonly IOrderDetailRepository _repository = repository;
    }
}
