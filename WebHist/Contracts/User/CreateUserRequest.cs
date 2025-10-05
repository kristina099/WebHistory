namespace WebHist.Contracts.User
{
    /// <summary>
    /// Контракт для запроса на создание нового пользователя.
    /// </summary>
    public class CreateUserRequest
    {
        /// <summary>
        /// Имя пользователя.
        /// </summary>
        public string Username { get; set; } = null!; // Сделаем его обязательным для создания

        /// <summary>
        /// Электронная почта пользователя.
        /// </summary>
        public string Email { get; set; } = null!; // Сделаем его обязательным для создания

        /// <summary>
        /// Пароль пользователя.
        /// </summary>
        public string Password { get; set; } = null!; // Сделаем его обязательным для создания

        /// <summary>
        /// Идентификатор роли пользователя.
        /// </summary>
        public long RoleId { get; set; } // Предполагаем, что роль задается при создании
    }
}

