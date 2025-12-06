using MediatR;
using OnionHW.Application.CqrsAndMediatr.CQRS.Queries.AppUserQueries;
using OnionHW.Application.CqrsAndMediatr.CQRS.Results.AppUserResults;
using OnionHW.Contract.RepositoryInterfaces;
using OnionHW.Domain.Entities;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Handlers.Read
{
    public class GetAppUserQueryHandler : IRequestHandler<GetAppUserQuery, List<GetAppUserQueryResult>>
    {
        private readonly IAppUserRepository _repository;
        public GetAppUserQueryHandler(IAppUserRepository repository)
        {
            _repository = repository;
        }
        public async Task<List<GetAppUserQueryResult>> Handle(GetAppUserQuery request, CancellationToken cancellationToken)
        {
            List<AppUser> values = await _repository.GetAllAsync();
            return values.Select(x => new GetAppUserQueryResult
            {
                Id = x.Id,
                UserName = x.UserName
            }).ToList();
        }
    }
}