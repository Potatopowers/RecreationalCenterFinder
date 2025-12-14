using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;


public class RecreationalCenter
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public Point Location { get; set; }
    public List<Sport> Sports { get; set; }

    public RecreationalCenter(string name, string address, Point location)
    {
        Name = name;
        Address = address;
        Location = location;
        Sports = new List<Sport>();
    }

    public override string ToString()
    {
        return $"{Name} - {Address}";
    }
}
