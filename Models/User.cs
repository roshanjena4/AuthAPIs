using System;
using System.Collections.Generic;

namespace crud.Models;

public partial class User
{
    public string Id { get; set; } =  Guid.NewGuid().ToString();

    public string? Name { get; set; }

    public string? Email { get; set; }

    public int? Gender { get; set; }

    public string? Password { get; set; }

    public bool? IsDeleted { get; set; }

    public string? ProfileImage { get; set; }

    public virtual GenderType? GenderNavigation { get; set; }
}
