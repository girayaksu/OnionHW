using MediatR;
using OnionHW.Application.CqrsAndMediatr.CQRS.Results.OrderDetailResults;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Queries.OrderDetailQueries
{
    public class GetOrderDetailQuery : IRequest<List<GetOrderDetailQueryResult>>
    {
    }
}