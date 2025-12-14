using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using System.IO;

public class Edge
{
    public int Id { get; set; }
    public RecreationalCenter From { get; set; }
    public RecreationalCenter To { get; set; }
    public double Distance { get; set; }

    public Edge(RecreationalCenter from, RecreationalCenter to, double distance)
    {
        From = from;
        To = to;
        Distance = distance;
    }
}
