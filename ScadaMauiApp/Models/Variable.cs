using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScadaMauiApp.Models;

public class Variable
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ModbusAddress { get; set; }
    public string DataType { get; set; } = string.Empty;
    public bool IsWritable { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public string? Unit { get; set; }
    public DateTime CreatedAt { get; set; }
}