using System;
using System.Collections.Generic;

namespace RequestLogginDemo.Models;

public partial class Student
{
    public int StuId { get; set; }

    public string? StuName { get; set; }

    public string? StuGender { get; set; }

    public DateOnly? StuDob { get; set; }

    public int? StateId { get; set; }

    public int? DistId { get; set; }

    public virtual District? Dist { get; set; }

    public virtual State? State { get; set; }
}
