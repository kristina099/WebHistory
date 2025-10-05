using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class UserProgress
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long TopicId { get; set; }

    public int? BestScore { get; set; }

    public bool? IsCompleted { get; set; }

    public virtual Topic Topic { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
