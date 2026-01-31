using Microsoft.AspNetCore.Mvc;

namespace ZarzadzanieApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryController : ControllerBase
    {
        private readonly WarehouseService _service;

        public InventoryController(WarehouseService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.Items);
        }

        [HttpPost("{id}/{actionName}")]
        public IActionResult Update(int id, string actionName)
        {
            var item = _service.Items.FirstOrDefault(i => i.Id == id);
            if (item == null) return NotFound();

            if (actionName == "take" && item.Quantity > 0)
                item.Quantity--;
            else if (actionName == "return")
                item.Quantity++;

            return Ok(item);
        }
    }
}
