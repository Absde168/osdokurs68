using System;
using System.Collections.Generic;

namespace osdokurs68.Model;

public partial class Equipment
{
    public int EquipmentId { get; set; }

    public string? EquipmentName { get; set; }

    public string? Status { get; set; }

    public DateOnly? LastMaintenanceDate { get; set; }

    public int FacilityId { get; set; }

    public virtual Facility Facility { get; set; } = null!;
}
