using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScadaMauiApp.Models;

public class ReadingDto
{
    public long Id { get; set; }
    public string VariableName { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public DateTime Timestamp { get; set; }
    public string Quality { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
}