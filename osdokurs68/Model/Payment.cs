using System;
using System.Collections.Generic;

namespace osdokurs68.Model;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int SubscriptionId { get; set; }

    public DateTime? PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string? PaymentMethod { get; set; }
}
