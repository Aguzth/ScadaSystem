using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScadaMauiApp.Models;

public class CreateCommandDto
{
    public int? VariableId { get; set; }
    public string CommandType { get; set; } = string.Empty;
    public decimal? TargetValue { get; set; }
}