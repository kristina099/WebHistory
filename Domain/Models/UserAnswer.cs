using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class UserAnswer
{
    public long Id { get; set; }

    public long AttemptId { get; set; }

    public long QuestionId { get; set; }

    public long AnswerId { get; set; }

    public bool? IsCorrect { get; set; }

    public virtual Answer Answer { get; set; } = null!;

    public virtual TestAttempt Attempt { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;
}
