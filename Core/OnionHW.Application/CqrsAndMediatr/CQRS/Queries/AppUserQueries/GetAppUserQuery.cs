using MediatR;
using OnionHW.Application.CqrsAndMediatr.CQRS.Results.AppUserResults;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Queries.AppUserQueries
{
    public class GetAppUserQuery : IRequest<List<GetAppUserQueryResult>>
    {
    }
}