using System;
using System.Collections.Generic;

namespace osdokurs68.Model;

public partial class Exercise
{
    public string ExerciseName { get; set; } = null!;

    public string? Duration { get; set; }

    public int? MaxParticipants { get; set; }

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
