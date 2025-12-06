using MediatR;
using OnionHW.Application.CqrsAndMediatr.CQRS.Queries.OrderQueries;
using OnionHW.Application.CqrsAndMediatr.CQRS.Results.OrderResults;
using OnionHW.Contract.RepositoryInterfaces;
using OnionHW.Domain.Entities;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Handlers.Read
{
    public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, List<GetOrderQueryResult>>
    {
        private readonly IOrderRepository _repository;
        public GetOrderQueryHandler(IOrderRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<GetOrderQueryResult>> Handle(GetOrderQuery request, CancellationToken cancellationToken)
        {
            List<Order> values = await _repository.GetAllAsync();
            return values.Select(x => new GetOrderQueryResult
            {
                Id = x.Id,
                ShippingAddress = x.ShippingAddress,
                AppUserId = x.AppUserId
            }).ToList();
        }
    }
}