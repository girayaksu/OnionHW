using MediatR;
using OnionHW.Application.CqrsAndMediatr.CQRS.Results.ProductResults;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Queries.ProductQueries
{
    public class GetProductQuery : IRequest<List<GetProductQueryResult>>
    {
    }
}