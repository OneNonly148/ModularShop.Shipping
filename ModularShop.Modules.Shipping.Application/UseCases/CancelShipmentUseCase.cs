using Microsoft.Extensions.Logging;
using ModularShop.Kernel.Application.Abstractions;
using ModularShop.Kernel.Domain.Repositories;
using ModularShop.Modules.Shipping.Domain;

namespace ModularShop.Modules.Shipping.Application.UseCases;

/// <summary>
/// Use case: cancel the shipment belonging to a cancelled order. Invoked by the Shipping integration-event
/// handler when <c>OrderCancelled</c> fires. Idempotent-ish: a no-op if there is no shipment for the order
/// or it is no longer <c>Pending</c> (already shipped/delivered) — the domain rule <see cref="Shipment.Cancel"/>
/// decides. The shipment is loaded <b>tracked</b> so the state change is persisted on commit.
/// </summary>
public sealed class CancelShipmentUseCase : UseCase
{
    private readonly IReadRepository<Shipment> _shipments;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CancelShipmentUseCase> _logger;

    public CancelShipmentUseCase(IReadRepository<Shipment> shipments, IUnitOfWork unitOfWork, ILogger<CancelShipmentUseCase> logger)
    {
        _shipments = shipments;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task ExecuteAsync(Guid orderId, CancellationToken ct)
    {
        var shipment = await _shipments.GetForUpdateAsync(s => s.OrderId == orderId, ct);
        if (shipment is null) return;

        if (!shipment.Cancel())
        {
            _logger.LogInformation("Shipment {ShipmentNumber} not cancelled — status '{Status}'.",
                shipment.ShipmentNumber, shipment.Status);
            return;
        }

        await _unitOfWork.SaveChangesAsync(ct);
        _logger.LogInformation("Shipping cancelled shipment {ShipmentNumber} for cancelled order {OrderId}.",
            shipment.ShipmentNumber, orderId);
    }
}
