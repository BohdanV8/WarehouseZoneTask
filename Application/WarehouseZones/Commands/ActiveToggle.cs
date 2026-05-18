using Application.Core;
using Domain;
using MediatR;
using Infrastructure;
namespace Application.WarehouseZones.Commands
{
    public class ActiveToggle
    {
        public class Command : IRequest<Result<Unit>>
        {
            public Guid TargetZoneId { get; set; }
            public bool MakeActive { get; set; }
            public Command(Guid targetZoneId, bool makeActive) 
            { 
                TargetZoneId = targetZoneId;
                MakeActive = makeActive;
            }
        }

        public class Handler : IRequestHandler<Command, Result<Unit>>
        {
            private readonly AppDbContext _context;

            public Handler(AppDbContext context)
            {
                _context = context;
            }

            public async Task<Result<Unit>> Handle(Command request, CancellationToken cancellationToken)
            {
                WarehouseZone? warehouseZone = await _context.WarehouseZones.FindAsync(new object[] { request.TargetZoneId }, cancellationToken);

                if (warehouseZone == null)
                {
                    return Result<Unit>.Failure("Warehouse zone not found", 404);
                }

                if (request.MakeActive && warehouseZone.IsActive)
                {
                    return Result<Unit>.Failure("Zone is already active", 400);
                }

                if (!request.MakeActive && !warehouseZone.IsActive)
                {
                    return Result<Unit>.Failure("Zone is already inactive", 400);
                }

                warehouseZone.IsActive = request.MakeActive;
                warehouseZone.UpdatedAt = DateTime.UtcNow; 

                await _context.SaveChangesAsync(cancellationToken);

                return Result<Unit>.Success(Unit.Value);
            }
        }
    }
}
