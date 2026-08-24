using System;
using System.Collections.Generic;

namespace RequestLogginDemo.Models;

public partial class State
{
    public int StateId { get; set; }

    public string? StateName { get; set; }

    public virtual ICollection<District> Districts { get; set; } = new List<District>();

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
