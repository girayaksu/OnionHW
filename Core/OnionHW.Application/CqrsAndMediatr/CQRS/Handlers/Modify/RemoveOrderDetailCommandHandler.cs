using MediatR;
using OnionHW.Application.CqrsAndMediatr.CQRS.Commands.OrderDetailCommands;
using OnionHW.Application.Exceptions;
using OnionHW.Contract.RepositoryInterfaces;
using OnionHW.Domain.Entities;
namespace OnionHW.Application.CqrsAndMediatr.CQRS.Handlers.Modify
{
    public class RemoveOrderDetailCommandHandler : IRequestHandler<RemoveOrderDetailCommand>
    {
        private readonly IOrderDetailRepository _repository;
        public RemoveOrderDetailCommandHandler(IOrderDetailRepository repository)
        {
            _repository = repository;
        }
        public async Task Handle(RemoveOrderDetailCommand request, CancellationToken cancellationToken)
        {
            OrderDetail value = await _repository.GetByIdAsync(request.Id);
            if (value == null)
                throw new NotFoundException("OrderDetail", request.Id);
            await _repository.DeleteAsync(value);
        }
    }
}