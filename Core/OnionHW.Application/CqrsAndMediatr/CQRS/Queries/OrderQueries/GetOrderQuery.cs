using MediatR;
using OnionHW.Application.CqrsAndMediatr.CQRS.Results.OrderResults;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Queries.OrderQueries
{
    public class GetOrderQuery : IRequest<List<GetOrderQueryResult>>
    {
    }
}