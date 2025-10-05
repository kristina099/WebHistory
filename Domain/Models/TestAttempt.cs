using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class TestAttempt
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long TestId { get; set; }

    public int? Score { get; set; }

    public int? TotalQuestions { get; set; }

    public int? TimeSpent { get; set; }

    public DateTime? CompletedAt { get; set; }

    public virtual Test Test { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
}
