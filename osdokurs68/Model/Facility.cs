using System;
using System.Collections.Generic;

namespace osdokurs68.Model;

public partial class Facility
{
    public int FacilityId { get; set; }

    public string? Name { get; set; }

    public string? Type { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
