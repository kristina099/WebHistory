namespace WebHist.Contracts.User
{
    /// <summary>
    /// Контракт для ответа API при запросе на получение данных пользователя.
    /// </summary>
    public class GetUserResponse
    {
        /// <summary>
        /// Идентификатор пользователя.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Имя пользователя.
        /// </summary>
        public string? Username { get; set; }

        /// <summary>
        /// Электронная почта пользователя.
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Идентификатор роли пользователя.
        /// </summary>
        public long RoleId { get; set; }

        /// <summary>
        /// Дата создания пользователя.
        /// </summary>
        public DateTime? CreatedAt { get; set; }
    }
}

