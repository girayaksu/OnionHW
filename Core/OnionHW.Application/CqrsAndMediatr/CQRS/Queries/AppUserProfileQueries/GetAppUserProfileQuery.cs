using MediatR;
using OnionHW.Application.CqrsAndMediatr.CQRS.Results.AppUserProfileResults;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Queries.AppUserProfileQueries
{
    public class GetAppUserProfileQuery : IRequest<List<GetAppUserProfileQueryResult>>
    {
    }
}