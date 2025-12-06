using MediatR;
using OnionHW.Application.CqrsAndMediatr.CQRS.Results.CategoryResults;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Queries.CategoryQueries
{
    public class GetCategoryQuery : IRequest<List<GetCategoryQueryResult>>
    {
    }
}