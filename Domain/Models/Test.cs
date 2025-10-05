using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Test
{
    public long Id { get; set; }

    public long TopicId { get; set; }

    public string? Title { get; set; }

    public int? TimeLimit { get; set; }

    public virtual ICollection<Leaderboard> Leaderboards { get; set; } = new List<Leaderboard>();

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<TestAttempt> TestAttempts { get; set; } = new List<TestAttempt>();

    public virtual Topic Topic { get; set; } = null!;
}
