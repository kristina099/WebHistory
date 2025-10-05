using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Question
{
    public long Id { get; set; }

    public long TestId { get; set; }

    public string Text { get; set; } = null!;

    public int? SortOrder { get; set; }

    public virtual Test Test { get; set; } = null!;

    public virtual ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
}
