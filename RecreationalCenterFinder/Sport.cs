using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using System.IO;


// Data Models
public class Sport
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Fee { get; set; }

    public Sport(string name, decimal fee)
    {
        Name = name;
        Fee = fee;
    }
}