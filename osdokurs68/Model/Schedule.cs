using System;
using System.Collections.Generic;

namespace osdokurs68.Model;

public partial class Schedule
{
    public int ScheduleId { get; set; }

    public string? ExerciseName { get; set; }

    public DateTime? DateTime { get; set; }

    public string? Location { get; set; }

    public int TrainerId { get; set; }

    public int GroupsId { get; set; }

    public int FacilityId { get; set; }

    public virtual Exercise? ExerciseNameNavigation { get; set; }

    public virtual Facility Facility { get; set; } = null!;

    public virtual Trainer Trainer { get; set; } = null!;
}
