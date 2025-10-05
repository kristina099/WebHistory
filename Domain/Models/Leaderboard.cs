using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Leaderboard
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long TestId { get; set; }

    public int? Score { get; set; }

    public int? CompletionTime { get; set; }

    public DateTime? AttemptDate { get; set; }

    public virtual Test Test { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
