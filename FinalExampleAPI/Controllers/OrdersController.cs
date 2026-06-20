using FinalDataLayerLibrary.Models;
using FinalDataLayerLibrary.Services;
using FinalDataLayerLibrary.Services.Implementations;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FinalExampleAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService service)
        {
            _orderService = service;
        }
        // GET: api/<OrdersController>
        [HttpGet]
        public async Task<IEnumerable<FinalOrder>> Get()
        {
            return await _orderService.GetAllOrderAsync();
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public async Task<FinalOrder> Get(int id)
        {
            return await _orderService.GetOrderByIdAsync(id);
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task Post([FromBody] FinalOrder value)
        {
            await _orderService.AddAsync(value);
        }

        // PUT api/<OrdersController>/5
        [HttpPut("{id}")]
        public async Task Put(int id, [FromBody] FinalOrder value)
        {
            await _orderService.UpdateAsync(id, value);
        }

        // DELETE api/<OrdersController>/5
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await _orderService.DeleteAsync(id);
        }
    }
}
