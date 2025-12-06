using MediatR;
using OnionHW.Application.CqrsAndMediatr.CQRS.Commands.ProductCommands;
using OnionHW.Application.Exceptions;
using OnionHW.Contract.RepositoryInterfaces;
using OnionHW.Domain.Entities;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Handlers.Modify
{
    public class RemoveProductCommandHandler : IRequestHandler<RemoveProductCommand>
    {
        private readonly IProductRepository _repository;
        public RemoveProductCommandHandler(IProductRepository repository)
        {
            _repository = repository;
        }
        public async Task Handle(RemoveProductCommand request, CancellationToken cancellationToken)
        {
            Product value = await _repository.GetByIdAsync(request.Id);
            if (value == null)
                throw new NotFoundException("Product", request.Id);
            await _repository.DeleteAsync(value);
        }
    }
}