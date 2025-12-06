using MediatR;
using OnionHW.Application.CqrsAndMediatr.CQRS.Commands.AppUserCommands;
using OnionHW.Application.Exceptions;
using OnionHW.Contract.RepositoryInterfaces;
using OnionHW.Domain.Entities;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Handlers.Modify
{
    public class RemoveAppUserCommandHandler : IRequestHandler<RemoveAppUserCommand>
    {
        private readonly IAppUserRepository _repository;
        public RemoveAppUserCommandHandler(IAppUserRepository repository)
        {
            _repository = repository;
        }
        public async Task Handle(RemoveAppUserCommand request, CancellationToken cancellationToken)
        {
            AppUser value = await _repository.GetByIdAsync(request.Id);
            if (value == null)
                throw new NotFoundException("AppUser", request.Id);
            await _repository.DeleteAsync(value);
        }
    }
}