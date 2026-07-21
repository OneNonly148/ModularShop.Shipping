using MediatR;
using ModularShop.Modules.Sales.Contracts;
using ModularShop.Modules.Shipping.Application.UseCases;

namespace ModularShop.Modules.Shipping.Infrastructure.IntegrationEventHandlers;

/// <summary>
/// Reacts to the Sales module's <see cref="OrderCancelled"/> integration event by cancelling the order's
/// shipment — the mirror of <see cref="CreateShipmentOnOrderPlaced"/>. A thin adapter over
/// <see cref="CancelShipmentUseCase"/>; MediatR discovers it when the host scans this assembly.
/// </summary>
internal sealed class CancelShipmentOnOrderCancelled : INotificationHandler<OrderCancelled>
{
    private readonly CancelShipmentUseCase _cancelShipment;

    public CancelShipmentOnOrderCancelled(CancelShipmentUseCase cancelShipment) => _cancelShipment = cancelShipment;

    public Task Handle(OrderCancelled notification, CancellationToken cancellationToken)
        => _cancelShipment.ExecuteAsync(notification.OrderId, cancellationToken);
}
