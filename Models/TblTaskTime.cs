using System;
using System.Collections.Generic;

namespace crud.Models;

public partial class TblTaskTime
{
    public int Id { get; set; }

    public int? TaskId { get; set; }

    public TimeOnly? TotalTimeSpend { get; set; }
}
