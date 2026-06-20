using FinalDataLayerLibrary.Models;
using FinalDataLayerLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FinalExampleAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: api/<UserController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FinalUser>>> Get() //Получение всех пользователей
        {
            try
            {
                var users = await _userService.GetAllUserAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Внутренняя ошибка сервера при получении пользователей.");
            }
        }

        // GET api/<UserController>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FinalUser>> Get(string fullName) //Получение пользователя по номеру
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(fullName);
                if (user is null)
                {
                    return NotFound($"Пользователь {fullName} не найден.");
                }
                return Ok(user);
            }
            catch
            {
                return StatusCode(500, $"Ошибка сервера при получении пользователя {fullName}.");
            }
        }

        // POST api/<UserController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] FinalUser value) //Добавление пользователя
        {
            try
            {
                await _userService.AddAsync(value);
                return Created();
            }
            catch
            {
                return StatusCode(500, "Ошибка сервера при создании пользователя.");
            }
        }

        // PUT api/<UserController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(string fullName, [FromBody] FinalUser value) //Обновление пользователя
        {
            try
            {
                var existingUser = await _userService.GetUserByIdAsync(fullName);
                if (existingUser is null)
                {
                    return NotFound($"Пользователь {fullName} не найден.");
                }

                await _userService.UpdateAsync(fullName, value);
                return NoContent();
            }
            catch
            {
                return StatusCode(500, $"Ошибка сервера при обновлении пользователя {fullName}.");
            }
        }

        // DELETE api/<UserController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string fullName)  //Удаление пользователя
        {
            try
            {
                var existingUser = await _userService.GetUserByIdAsync(fullName);
                if (existingUser is null)
                {
                    return NotFound($"Пользователь {fullName} не найден.");
                }

                await _userService.DeleteAsync(fullName);
                return NoContent();
            }
            catch
            {
                return StatusCode(500, $"Ошибка сервера при удалении пользователя {fullName}.");
            }
        }
    }
}
