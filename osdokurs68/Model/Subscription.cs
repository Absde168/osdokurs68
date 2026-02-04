using System;
using System.Collections.Generic;

namespace osdokurs68.Model;

public partial class Subscription
{
    public int SubscriptionId { get; set; }

    public string? Name { get; set; }

    public string? Type { get; set; }

    public decimal? Cost { get; set; }

    public string? Description { get; set; }

    public virtual Client SubscriptionNavigation { get; set; } = null!;
}
