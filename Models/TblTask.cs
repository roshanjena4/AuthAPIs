using System;
using System.Collections.Generic;

namespace crud.Models;

public partial class TblTask
{
    public int TaskId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public DateOnly? Deadline { get; set; }

    public string? Status { get; set; }

    public int Uid { get; set; }

    public int Aid { get; set; }

    public TimeOnly? SpendTime { get; set; }

    public int? IsApprove { get; set; }

    public virtual TblAdmin AidNavigation { get; set; } = null!;

    public virtual TblUser UidNavigation { get; set; } = null!;
}
