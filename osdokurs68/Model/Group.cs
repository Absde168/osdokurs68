using System;
using System.Collections.Generic;

namespace osdokurs68.Model;

public partial class Group
{
    public int GroupNumber { get; set; }

    public int? MaxParticipants { get; set; }

    public virtual ICollection<Client> Clients { get; set; } = new List<Client>();
}
