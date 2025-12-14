public class MainForm : Form
{
    private RecCenterGraph graph;
    private DatabaseManager dbManager;
    private TextBox txtName, txtAddress, txtUserAddress, txtSportFilter;
    private ListBox lstCenters, lstSports, lstResults;
    private Panel mapPanel;
    private Button btnAddCenter, btnAddSport, btnAddConnection, btnSearch, btnShowAll, btnLocate, btnDeleteCenter, btnLoadMapImage;
    private NumericUpDown numFee, numX, numY;
    private ComboBox cmbFromCenter, cmbToCenter;
    private Dictionary<RecreationalCenter, Button> centerMarkers;
    private Label lblDbStatus, lblMapInstructions;
    private Image mapBackgroundImage;

    public MainForm()
    {
        dbManager = new DatabaseManager();
        graph = new RecCenterGraph(dbManager);
        centerMarkers = new Dictionary<RecreationalCenter, Button>();
        InitializeUI();
    }

    private void InitializeUI()
    {
        this.Text = "Recreational Center Finder - Canumay West, Valenzuela";
        this.Size = new Size(1200, 750);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Left Panel - Add Centers
        var leftPanel = new Panel
        {
            Location = new Point(10, 10),
            Size = new Size(280, 690),
            BorderStyle = BorderStyle.FixedSingle,
            AutoScroll = true
        };

        lblDbStatus = new System.Windows.Forms.Label
        {
            Text = "✓ Database Connected",
            Location = new Point(10, 10),
            Size = new Size(260, 20),
            Font = new System.Drawing.Font("Arial", 9, FontStyle.Bold),
            ForeColor = Color.Green
        };

        var lblAddCenter = new System.Windows.Forms.Label { Text = "Add Recreational Center", Location = new Point(10, 35), Size = new Size(260, 20), Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold) };
        var lblName = new System.Windows.Forms.Label { Text = "Name:", Location = new Point(10, 65), Size = new Size(80, 20) };
        txtName = new TextBox { Location = new Point(90, 65), Size = new Size(170, 20) };

        var lblAddress = new System.Windows.Forms.Label { Text = "Address:", Location = new Point(10, 95), Size = new Size(80, 20) };
        txtAddress = new TextBox { Location = new Point(90, 95), Size = new Size(170, 20) };

        var lblCoords = new System.Windows.Forms.Label { Text = "Map Coordinates:", Location = new Point(10, 125), Size = new Size(250, 20), Font = new System.Drawing.Font("Arial", 9, FontStyle.Bold) };

        var lblX = new System.Windows.Forms.Label { Text = "X Coord:", Location = new Point(10, 150), Size = new Size(80, 20) };
        numX = new NumericUpDown { Location = new Point(90, 150), Size = new Size(70, 20), Maximum = 800, Minimum = 0 };

        var lblY = new System.Windows.Forms.Label { Text = "Y Coord:", Location = new Point(10, 180), Size = new Size(80, 20) };
        numY = new NumericUpDown { Location = new Point(90, 180), Size = new Size(70, 20), Maximum = 600, Minimum = 0 };

        var lblHint = new System.Windows.Forms.Label
        {
            Text = "Tip: Click on the map to\nget coordinates",
            Location = new Point(10, 210),
            Size = new Size(250, 35),
            ForeColor = Color.DarkBlue,
            Font = new System.Drawing.Font("Arial", 8, FontStyle.Italic)
        };

        btnAddCenter = new Button { Text = "Add Center", Location = new Point(10, 250), Size = new Size(250, 30), BackColor = Color.LightGreen };
        btnAddCenter.Click += BtnAddCenter_Click;

        var lblSports = new System.Windows.Forms.Label { Text = "Add Sports to Center", Location = new Point(10, 290), Size = new Size(260, 20), Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold) };
        lstCenters = new ListBox { Location = new Point(10, 315), Size = new Size(250, 100) };

        var lblSportName = new System.Windows.Forms.Label { Text = "Sport:", Location = new Point(10, 425), Size = new Size(80, 20) };
        lstSports = new ListBox { Location = new Point(90, 425), Size = new Size(170, 80) };
        lstSports.Items.AddRange(new object[] { "Bowling", "Billiards", "Darts", "Table Tennis", "Arcade", "Basketball", "Badminton", "Volleyball" });

        var lblFee = new System.Windows.Forms.Label { Text = "Fee (₱):", Location = new Point(10, 515), Size = new Size(80, 20) };
        numFee = new NumericUpDown { Location = new Point(90, 515), Size = new Size(170, 20), DecimalPlaces = 2, Maximum = 10000 };

        btnAddSport = new Button { Text = "Add Sport to Center", Location = new Point(10, 545), Size = new Size(250, 30), BackColor = Color.LightBlue };
        btnAddSport.Click += BtnAddSport_Click;

        var lblConnection = new System.Windows.Forms.Label { Text = "Connect Centers", Location = new Point(10, 585), Size = new Size(260, 20), Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold) };
        cmbFromCenter = new ComboBox { Location = new Point(10, 610), Size = new Size(250, 20), DropDownStyle = ComboBoxStyle.DropDownList };
        cmbToCenter = new ComboBox { Location = new Point(10, 640), Size = new Size(250, 20), DropDownStyle = ComboBoxStyle.DropDownList };

        btnAddConnection = new Button { Text = "Connect Centers", Location = new Point(10, 670), Size = new Size(250, 30), BackColor = Color.LightCyan };
        btnAddConnection.Click += BtnAddConnection_Click;

        leftPanel.Controls.AddRange(new Control[] { lblDbStatus, lblAddCenter, lblName, txtName, lblAddress, txtAddress,
                lblCoords, lblX, numX, lblY, numY, lblHint, btnAddCenter, lblSports, lstCenters, lblSportName, lstSports,
                lblFee, numFee, btnAddSport, lblConnection, cmbFromCenter, cmbToCenter, btnAddConnection });

        // Center Panel - Search & Results
        var centerPanel = new Panel
        {
            Location = new Point(300, 10),
            Size = new Size(280, 690),
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblSearch = new System.Windows.Forms.Label { Text = "Search Centers", Location = new Point(10, 10), Size = new Size(260, 20), Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold) };

        var lblUserAddr = new System.Windows.Forms.Label { Text = "Your Address:", Location = new Point(10, 40), Size = new Size(260, 20) };
        txtUserAddress = new TextBox { Location = new Point(10, 65), Size = new Size(250, 20), PlaceholderText = "Optional" };

        var lblSportFilter = new System.Windows.Forms.Label { Text = "Sport to Look For:", Location = new Point(10, 95), Size = new Size(260, 20) };
        txtSportFilter = new TextBox { Location = new Point(10, 120), Size = new Size(250, 20), PlaceholderText = "e.g., Bowling" };

        btnSearch = new Button { Text = "Search Centers", Location = new Point(10, 150), Size = new Size(250, 30) };
        btnSearch.Click += BtnSearch_Click;

        btnLocate = new Button { Text = "Show on Map", Location = new Point(10, 190), Size = new Size(120, 30), BackColor = Color.LightYellow };
        btnLocate.Click += BtnLocate_Click;

        btnShowAll = new Button { Text = "Show All", Location = new Point(140, 190), Size = new Size(120, 30), BackColor = Color.LightGreen };
        btnShowAll.Click += BtnShowAll_Click;

        btnDeleteCenter = new Button { Text = "Delete Selected Center", Location = new Point(10, 230), Size = new Size(250, 30), BackColor = Color.LightCoral };
        btnDeleteCenter.Click += BtnDeleteCenter_Click;

        var lblResults = new System.Windows.Forms.Label { Text = "Results:", Location = new Point(10, 270), Size = new Size(260, 20), Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold) };
        lstResults = new ListBox { Location = new Point(10, 295), Size = new Size(250, 380) };
        lstResults.DoubleClick += LstResults_DoubleClick;

        centerPanel.Controls.AddRange(new Control[] { lblSearch, lblUserAddr, txtUserAddress, lblSportFilter,
                txtSportFilter, btnSearch, btnLocate, btnShowAll, btnDeleteCenter, lblResults, lstResults });

        // Right Panel - Map
        var rightPanel = new Panel
        {
            Location = new Point(590, 10),
            Size = new Size(590, 690),
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblMap = new System.Windows.Forms.Label { Text = "Canumay West, Valenzuela Map", Location = new Point(10, 10), Size = new Size(400, 20), Font = new System.Drawing.Font("Arial", 12, FontStyle.Bold) };

        btnLoadMapImage = new Button
        {
            Text = "Load Map Image",
            Location = new Point(420, 8),
            Size = new Size(150, 25),
            BackColor = Color.LightSkyBlue
        };
        btnLoadMapImage.Click += BtnLoadMapImage_Click;

        lblMapInstructions = new System.Windows.Forms.Label
        {
            Text = "📌 Click 'Load Map Image' to add a background map\n📍 Click on map to place centers\n🔗 Blue lines show connections\n🔴 Red markers are recreational centers",
            Location = new Point(10, 40),
            Size = new Size(570, 60),
            Font = new System.Drawing.Font("Arial", 9),
            ForeColor = Color.DarkBlue,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.LightYellow,
            Padding = new Padding(5)
        };

        mapPanel = new Panel
        {
            Location = new Point(10, 105),
            Size = new Size(570, 575),
            BorderStyle = BorderStyle.Fixed3D,
            BackColor = Color.WhiteSmoke,
            Cursor = Cursors.Cross
        };
        mapPanel.Paint += MapPanel_Paint;
        mapPanel.MouseClick += MapPanel_MouseClick;

        rightPanel.Controls.AddRange(new Control[] { lblMap, btnLoadMapImage, lblMapInstructions, mapPanel });

        this.Controls.AddRange(new Control[] { leftPanel, centerPanel, rightPanel });

        UpdateCenterLists();
        UpdateMapDisplay();
    }



    private void BtnLoadMapImage_Click(object sender, EventArgs e)
    {
        using (var openFileDialog = new OpenFileDialog())
        {
            openFileDialog.Title = "Select Map Image";
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    mapBackgroundImage = Image.FromFile(openFileDialog.FileName);
                    mapPanel.Invalidate();
                    MessageBox.Show("Map image loaded successfully!\n\nYou can now click on the map to get coordinates for placing recreational centers.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    private void MapPanel_MouseClick(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            numX.Value = e.X;
            numY.Value = e.Y;

            var tooltip = new ToolTip();
            tooltip.Show($"Coordinates set to: ({e.X}, {e.Y})", mapPanel, e.Location, 2000);
        }
    }

    private void BtnAddCenter_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
        {
            MessageBox.Show("Please enter name and address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var center = new RecreationalCenter(txtName.Text, txtAddress.Text, new Point((int)numX.Value, (int)numY.Value));
        graph.AddCenter(center);

        txtName.Clear();
        txtAddress.Clear();
        numX.Value = 0;
        numY.Value = 0;

        UpdateCenterLists();
        UpdateMapDisplay();
        MessageBox.Show($"Center '{center.Name}' added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnAddSport_Click(object sender, EventArgs e)
    {
        if (lstCenters.SelectedItem == null || lstSports.SelectedItem == null)
        {
            MessageBox.Show("Please select a center and sport.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var center = (RecreationalCenter)lstCenters.SelectedItem;
        var sportName = lstSports.SelectedItem.ToString();
        var fee = numFee.Value;

        if (center.Sports.Any(s => s.Name == sportName))
        {
            MessageBox.Show("This sport already exists for this center.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var sport = new Sport(sportName, fee);
        graph.AddSportToCenter(center, sport);

        MessageBox.Show($"{sportName} (₱{fee}) added to {center.Name}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnAddConnection_Click(object sender, EventArgs e)
    {
        if (cmbFromCenter.SelectedItem == null || cmbToCenter.SelectedItem == null)
        {
            MessageBox.Show("Please select two centers to connect.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var from = (RecreationalCenter)cmbFromCenter.SelectedItem;
        var to = (RecreationalCenter)cmbToCenter.SelectedItem;

        if (from == to)
        {
            MessageBox.Show("Cannot connect a center to itself.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        double distance = CalculateDistance(from.Location, to.Location);
        graph.AddEdge(from, to, distance);

        MessageBox.Show($"Connected {from.Name} to {to.Name}\nDistance: {distance:F2} units", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        UpdateMapDisplay();
    }

    private void BtnLocate_Click(object sender, EventArgs e)
    {
        UpdateMapDisplay();

        var sportFilter = txtSportFilter.Text.Trim().ToLower();
        var filteredCount = graph.GetAllCenters().Count(c =>
            string.IsNullOrWhiteSpace(sportFilter) ||
            c.Sports.Any(s => s.Name.ToLower().Contains(sportFilter))
        );

        MessageBox.Show($"Map updated!\nShowing {filteredCount} center(s) matching your criteria.", "Map Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }


    private void BtnShowAll_Click(object sender, EventArgs e)
    {
        lstResults.Items.Clear();
        var allCenters = graph.GetAllCenters();

        lstResults.Items.Add($"📊 DATABASE STATUS");
        lstResults.Items.Add($"Total Centers: {allCenters.Count}");
        lstResults.Items.Add("");

        foreach (var center in allCenters)
        {
            lstResults.Items.Add($"═══ {center.Name} ═══");
            lstResults.Items.Add($"📍 Address: {center.Address}");
            lstResults.Items.Add($"📌 Location: ({center.Location.X}, {center.Location.Y})");
            lstResults.Items.Add($"🎮 Sports: {center.Sports.Count}");

            if (center.Sports.Count > 0)
            {
                foreach (var sport in center.Sports)
                {
                    lstResults.Items.Add($"  • {sport.Name}: ₱{sport.Fee}");
                }
            }

            var connections = graph.GetConnections(center);
            lstResults.Items.Add($"🔗 Connections: {connections.Count}");
            foreach (var edge in connections)
            {
                lstResults.Items.Add($"  → {edge.To.Name} ({edge.Distance:F2} units)");
            }
            lstResults.Items.Add("");
        }
    }

    private void BtnSearch_Click(object sender, EventArgs e)
    {
        lstResults.Items.Clear();
        var allCenters = graph.GetAllCenters();
        var sportFilter = txtSportFilter.Text.Trim().ToLower();

        var filteredCenters = allCenters.Where(c =>
            string.IsNullOrWhiteSpace(sportFilter) ||
            c.Sports.Any(s => s.Name.ToLower().Contains(sportFilter))
        ).ToList();

        foreach (var center in filteredCenters)
        {
            lstResults.Items.Add($"═══ {center.Name} ═══");
            lstResults.Items.Add($"📍 {center.Address}");
            lstResults.Items.Add($"📌 Location: ({center.Location.X}, {center.Location.Y})");
            lstResults.Items.Add("🎮 Sports Offered:");

            if (center.Sports.Count > 0)
            {
                foreach (var sport in center.Sports)
                {
                    lstResults.Items.Add($"  • {sport.Name}: ₱{sport.Fee}");
                }
            }

            var connections = graph.GetConnections(center);
            lstResults.Items.Add($"🔗 Connections: {connections.Count}");
            foreach (var edge in connections)
            {
                lstResults.Items.Add($"  → {edge.To.Name} ({edge.Distance:F2} units)");
            }
            lstResults.Items.Add("");
        }
    }

    private void BtnDeleteCenter_Click(object sender, EventArgs e)
    {
        if (lstCenters.SelectedItem == null)
        {
            MessageBox.Show("Please select a center to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var center = (RecreationalCenter)lstCenters.SelectedItem;
        var result = MessageBox.Show($"Are you sure you want to delete '{center.Name}'?\n\nThis will also delete all associated sports and connections.",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            dbManager.DeleteCenter(center.Id);
            graph = new RecCenterGraph(dbManager);

            UpdateCenterLists();
            UpdateMapDisplay();

            MessageBox.Show($"'{center.Name}' deleted from database!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void LstResults_DoubleClick(object sender, EventArgs e)
    {
        if (lstResults.SelectedItem == null) return;

        string selected = lstResults.SelectedItem.ToString();
        var center = graph.GetAllCenters().FirstOrDefault(c => selected.Contains(c.Name));

        if (center != null)
        {
            var distances = graph.FindShortestPaths(center);
            string result = $"📍 Shortest paths from {center.Name}:\n\n";

            foreach (var kvp in distances.OrderBy(x => x.Value))
            {
                if (kvp.Key != center && kvp.Value != double.MaxValue)
                {
                    result += $"→ {kvp.Key.Name}: {kvp.Value:F2} units\n";
                }
            }

            if (distances.Count(x => x.Value != double.MaxValue) == 1)
            {
                result += "\nNo connections to other centers yet.";
            }

            MessageBox.Show(result, "Shortest Paths - Dijkstra's Algorithm", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void MapPanel_Paint(object sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // Draw background image if loaded
        if (mapBackgroundImage != null)
        {
            g.DrawImage(mapBackgroundImage, 0, 0, mapPanel.Width, mapPanel.Height);
        }

        var sportFilter = txtSportFilter.Text.Trim().ToLower();
        var filteredCenters = graph.GetAllCenters().Where(c =>
            string.IsNullOrWhiteSpace(sportFilter) ||
            c.Sports.Any(s => s.Name.ToLower().Contains(sportFilter))
        ).ToList();

        // Draw connections (edges) first
        var drawn = new HashSet<string>();
        foreach (var center in filteredCenters)
        {
            var connections = graph.GetConnections(center);
            foreach (var edge in connections)
            {
                if (!filteredCenters.Contains(edge.To))
                    continue;

                string key1 = $"{center.Id}-{edge.To.Id}";
                string key2 = $"{edge.To.Id}-{center.Id}";

                if (!drawn.Contains(key1) && !drawn.Contains(key2))
                {
                    // Draw line
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        g.DrawLine(pen, center.Location, edge.To.Location);
                    }

                    // Draw distance label
                    var midPoint = new PointF(
                        (center.Location.X + edge.To.Location.X) / 2f,
                        (center.Location.Y + edge.To.Location.Y) / 2f
                    );

                    var distText = $"{edge.Distance:F0}";
                    var textSize = g.MeasureString(distText, new System.Drawing.Font("Arial", 9, FontStyle.Bold));
                    var bgRect = new RectangleF(
                        midPoint.X - textSize.Width / 2 - 3,
                        midPoint.Y - textSize.Height / 2 - 2,
                        textSize.Width + 6,
                        textSize.Height + 4
                    );

                    g.FillRectangle(Brushes.White, bgRect);
                    g.DrawRectangle(Pens.Blue, Rectangle.Round(bgRect));
                    g.DrawString(distText, new System.Drawing.Font("Arial", 9, FontStyle.Bold), Brushes.DarkBlue, midPoint.X - textSize.Width / 2, midPoint.Y - textSize.Height / 2);

                    drawn.Add(key1);
                }
            }
        }

        // Draw centers (markers)
        foreach (var center in filteredCenters)
        {
            var x = center.Location.X;
            var y = center.Location.Y;

            // Draw red circle marker
            g.FillEllipse(Brushes.Red, x - 8, y - 8, 16, 16);
            g.DrawEllipse(new Pen(Color.DarkRed, 2), x - 8, y - 8, 16, 16);

            // Draw center dot
            g.FillEllipse(Brushes.White, x - 3, y - 3, 6, 6);

            // Draw label with background
            var labelText = center.Name;
            var font = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
            var textSize = g.MeasureString(labelText, font);
            var labelRect = new RectangleF(x + 12, y - 8, textSize.Width + 6, textSize.Height + 4);

            g.FillRectangle(Brushes.White, labelRect);
            g.DrawRectangle(Pens.Red, Rectangle.Round(labelRect));
            g.DrawString(labelText, font, Brushes.DarkRed, x + 15, y - 6);

            // Draw sports count badge
            if (center.Sports.Count > 0)
            {
                var badge = $"{center.Sports.Count}";
                var badgeFont = new System.Drawing.Font("Arial", 7, FontStyle.Bold);
                var badgeSize = g.MeasureString(badge, badgeFont);
                var badgeRect = new RectangleF(x + 5, y - 12, badgeSize.Width + 4, badgeSize.Height + 2);

                g.FillEllipse(Brushes.Gold, badgeRect);
                g.DrawEllipse(Pens.DarkGoldenrod, badgeRect);
                g.DrawString(badge, badgeFont, Brushes.Black, x + 7, y - 11);
            }
        }

        // Draw legend
        DrawLegend(g, mapPanel.Width, mapPanel.Height);
    }

    private void DrawLegend(Graphics g, int width, int height)
    {
        var legendX = width - 150;
        var legendY = 10;

        // Legend background
        g.FillRectangle(new SolidBrush(Color.FromArgb(230, 255, 255, 255)), legendX, legendY, 135, 85);
        g.DrawRectangle(Pens.Black, legendX, legendY, 135, 85);

        var font = new System.Drawing.Font("Arial", 8, FontStyle.Bold);
        g.DrawString("LEGEND", font, Brushes.Black, legendX + 5, legendY + 5);

        // Red marker
        g.FillEllipse(Brushes.Red, legendX + 10, legendY + 28, 12, 12);
        g.DrawString("Rec. Center", new System.Drawing.Font("Arial", 8), Brushes.Black, legendX + 28, legendY + 27);

        // Blue line
        g.DrawLine(new Pen(Color.Blue, 3), legendX + 10, legendY + 50, legendX + 22, legendY + 50);
        g.DrawString("Connection", new System.Drawing.Font("Arial", 8), Brushes.Black, legendX + 28, legendY + 45);

        // Gold badge
        g.FillEllipse(Brushes.Gold, legendX + 10, legendY + 65, 12, 12);
        g.DrawString("Sport Count", new System.Drawing.Font("Arial", 8), Brushes.Black, legendX + 28, legendY + 64);
    }

    private void UpdateMapDisplay()
    {
        mapPanel.Invalidate();
    }

    private void UpdateCenterLists()
    {
        var centers = graph.GetAllCenters();

        lstCenters.Items.Clear();
        cmbFromCenter.Items.Clear();
        cmbToCenter.Items.Clear();

        foreach (var center in centers)
        {
            lstCenters.Items.Add(center);
            cmbFromCenter.Items.Add(center);
            cmbToCenter.Items.Add(center);
        }

        lblDbStatus.Text = $"✓ Database: {centers.Count} center(s) loaded";
    }

    private double CalculateDistance(Point p1, Point p2)
    {
        return Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
    }


}


