using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Answer
{
    public long Id { get; set; }

    public long QuestionId { get; set; }

    public string Text { get; set; } = null!;

    public bool? IsCorrect { get; set; }

    public virtual ICollection<UserAnswer> UserAnswers { get; set; } = new List<UserAnswer>();
}
