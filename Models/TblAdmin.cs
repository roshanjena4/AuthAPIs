using System;
using System.Collections.Generic;

namespace crud.Models;

public partial class TblAdmin
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual ICollection<TblTask> TblTasks { get; set; } = new List<TblTask>();
}
