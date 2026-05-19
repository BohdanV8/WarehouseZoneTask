using Microsoft.AspNetCore.Mvc;
using Application.Warehouses.Commands;
using Application.Warehouses.Queries;
using Application.WarehouseZones.DTOs;
namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WarehousesController : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult> GetWarehouses()
        {
            var result = await Mediator.Send(new GetWarehouses.Query());
            return HandleResult(result);
        }

        [HttpPost]
        public async Task<ActionResult> CreateWarehouse([FromBody] CreateWarehouseDto warehouseDto)
        {
            var result = await Mediator.Send(new CreateWarehouse.Command(warehouseDto));
            return HandleResult(result);
        }
    }
}
