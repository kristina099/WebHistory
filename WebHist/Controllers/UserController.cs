using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using WebHist.Contracts.User;
using Mapster; 
namespace WebHist.Controllers
{
    /// <summary>
    /// Контроллер для управления пользователями.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        /// <summary>
        /// Конструктор класса UserController.
        /// </summary>
        /// <param name="userService">Сервис для работы с пользователями.</param>
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Возвращает список всех пользователей.
        /// </summary>
        /// <returns>Результат с списком пользователей.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAll();
            var response = users.Adapt<List<GetUserResponse>>();
            return Ok(response);
        }

        /// <summary>
        /// Возвращает пользователя по указанному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор пользователя.</param>
        /// <returns>Результат с пользователем.</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetById(id);
            if (user == null)
                return NotFound();

            var response = user.Adapt<GetUserResponse>();
            return Ok(response);
        }

        /// <summary>
        /// Добавляет нового пользователя.
        /// </summary>
        /// <param name="request">Данные пользователя для добавления.</param>
        /// <returns>Результат операции.</returns>
        [HttpPost]
        public async Task<IActionResult> Add(CreateUserRequest request)
        {
            var userDto = request.Adapt<User>();
            await _userService.Create(userDto);
            return Ok();
        }

        /// <summary>
        /// Обновляет существующего пользователя.
        /// </summary>
        /// <param name="id">Идентификатор пользователя.</param>
        /// <param name="request">Данные пользователя для обновления.</param>
        /// <returns>Результат операции.</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateUserRequest request)
        {
            var user = request.Adapt<User>();
            user.Id = id;
            await _userService.Update(user);
            return Ok();
        }

        /// <summary>
        /// Удаляет пользователя по указанному идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор пользователя для удаления.</param>
        /// <returns>Результат операции.</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _userService.Delete(id);
            return Ok();
        }
    }
}