using System;
using System.Collections.Generic;

namespace osdokurs68.Model;

public partial class Client
{
    public int SubscriptionId { get; set; }

    public string? FullName { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? ContactInformation { get; set; }

    public string? HealthGroup { get; set; }

    public int GroupNumber { get; set; }

    public virtual Group GroupNumberNavigation { get; set; } = null!;

    public virtual Subscription? Subscription { get; set; }
}
