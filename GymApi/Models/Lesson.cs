using System;
using System.Collections.Generic;

namespace GymApi.Models;

public partial class Lesson
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Trainer { get; set; } = null!;

    public int DurationMinutes { get; set; }

    public int Level { get; set; }

    public DateTime RegTime { get; set; }

    public virtual ICollection<Member> Members { get; set; } = new List<Member>();
}
