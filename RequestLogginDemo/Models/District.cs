using System;
using System.Collections.Generic;

namespace RequestLogginDemo.Models;

public partial class District
{
    public int DistId { get; set; }

    public string? DistName { get; set; }

    public int? StateId { get; set; }

    public virtual State? State { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
