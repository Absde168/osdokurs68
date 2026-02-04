using System;
using System.Collections.Generic;

namespace osdokurs68.Model;

public partial class Trainer
{
    public int TrainerId { get; set; }

    public string? FullName { get; set; }

    public string? Specialization { get; set; }

    public string? Experience { get; set; }

    public string? ContactInformation { get; set; }

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
