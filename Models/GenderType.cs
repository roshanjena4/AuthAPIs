using System;
using System.Collections.Generic;

namespace crud.Models;

public partial class GenderType
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
