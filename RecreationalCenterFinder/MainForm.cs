using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using System.IO;

public class MainForm : Form
{
    // Fields
    private RecCenterGraph graph;
    private DatabaseManager dbManager;
    private TextBox txtName, txtAddress, txtUserAddress, txtSportFilter;
    private ListBox lstCenters, lstSports, lstResults;
    private Panel mapPanel;
    private Button btnAddCenter, btnAddSport, btnAddConnection, btnSearch, btnShowAll, btnLocate, btnDeleteCenter, btnLoadMapImage;
    private NumericUpDown numFee, numX, numY, numUserX, numUserY;
    private ComboBox cmbFromCenter, cmbToCenter;
    private System.Windows.Forms.Label lblDbStatus, lblMapInstructions;
    private Image mapBackgroundImage;

    public MainForm()
    {
        dbManager = new DatabaseManager();
        graph = new RecCenterGraph(dbManager);
        InitializeUI();
    }

    private void InitializeUI()
    {
        this.Text = "Recreational Center Finder - Canumay West, Valenzuela";
        this.Size = new Size(1200, 750);
        this.StartPosition = FormStartPosition.CenterScreen;

        // ==================== LEFT PANEL ====================
        var leftPanel = new Panel
        {
            Location = new Point(10, 10),
            Size = new Size(280, 690),
            BorderStyle = BorderStyle.FixedSingle,
            AutoScroll = true
        };

        int yPos = 10;

        lblDbStatus = new System.Windows.Forms.Label
        {
            Text = "✓ Database Connected",
            Location = new Point(10, yPos),
            Size = new Size(260, 20),
            Font = new System.Drawing.Font("Arial", 9, FontStyle.Bold),
            ForeColor = Color.Green
        };
        yPos += 30;

        var lblAddCenter = new System.Windows.Forms.Label
        {
            Text = "Add Recreational Center",
            Location = new Point(10, yPos),
            Size = new Size(260, 20),
            Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold)
        };
        yPos += 30;

        var lblName = new System.Windows.Forms.Label { Text = "Name:", Location = new Point(10, yPos), Size = new Size(80, 20) };
        txtName = new TextBox { Location = new Point(90, yPos), Size = new Size(170, 20) };
        yPos += 30;

        var lblAddress = new System.Windows.Forms.Label { Text = "Address:", Location = new Point(10, yPos), Size = new Size(80, 20) };
        txtAddress = new TextBox { Location = new Point(90, yPos), Size = new Size(170, 20) };
        yPos += 30;

        var lblCoords = new System.Windows.Forms.Label
        {
            Text = "Map Coordinates:",
            Location = new Point(10, yPos),
            Size = new Size(250, 20),
            Font = new System.Drawing.Font("Arial", 9, FontStyle.Bold)
        };
        yPos += 25;

        var lblX = new System.Windows.Forms.Label { Text = "X Coord:", Location = new Point(10, yPos), Size = new Size(80, 20) };
        numX = new NumericUpDown { Location = new Point(90, yPos), Size = new Size(70, 20), Maximum = 800, Minimum = 0 };
        yPos += 30;

        var lblY = new System.Windows.Forms.Label { Text = "Y Coord:", Location = new Point(10, yPos), Size = new Size(80, 20) };
        numY = new NumericUpDown { Location = new Point(90, yPos), Size = new Size(70, 20), Maximum = 600, Minimum = 0 };
        yPos += 30;

        var lblHint = new System.Windows.Forms.Label
        {
            Text = "💡 Tip: Click on map to get coordinates",
            Location = new Point(10, yPos),
            Size = new Size(250, 20),
            ForeColor = Color.DarkBlue,
            Font = new System.Drawing.Font("Arial", 8, FontStyle.Italic)
        };
        yPos += 25;

        btnAddCenter = new Button { Text = "✚ Add Center", Location = new Point(10, yPos), Size = new Size(250, 30), BackColor = Color.LightGreen };
        btnAddCenter.Click += BtnAddCenter_Click;
        yPos += 40;

        var lblSports = new System.Windows.Forms.Label
        {
            Text = "Add Sports to Center",
            Location = new Point(10, yPos),
            Size = new Size(260, 20),
            Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold)
        };
        yPos += 25;

        lstCenters = new ListBox { Location = new Point(10, yPos), Size = new Size(250, 100) };
        yPos += 110;

        var lblSportName = new System.Windows.Forms.Label { Text = "Sport:", Location = new Point(10, yPos), Size = new Size(80, 20) };
        lstSports = new ListBox { Location = new Point(90, yPos), Size = new Size(170, 80) };
        lstSports.Items.AddRange(new object[] { "Bowling", "Billiards", "Darts", "Table Tennis", "Arcade", "Basketball", "Badminton", "Volleyball" });
        yPos += 90;

        var lblFee = new System.Windows.Forms.Label { Text = "Fee (₱):", Location = new Point(10, yPos), Size = new Size(80, 20) };
        numFee = new NumericUpDown { Location = new Point(90, yPos), Size = new Size(170, 20), DecimalPlaces = 2, Maximum = 10000 };
        yPos += 30;

        btnAddSport = new Button { Text = "✚ Add Sport", Location = new Point(10, yPos), Size = new Size(250, 30), BackColor = Color.LightBlue };
        btnAddSport.Click += BtnAddSport_Click;
        yPos += 40;

        var lblConnection = new System.Windows.Forms.Label
        {
            Text = "Connect Centers",
            Location = new Point(10, yPos),
            Size = new Size(260, 20),
            Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold)
        };
        yPos += 25;

        cmbFromCenter = new ComboBox { Location = new Point(10, yPos), Size = new Size(250, 20), DropDownStyle = ComboBoxStyle.DropDownList };
        yPos += 30;

        cmbToCenter = new ComboBox { Location = new Point(10, yPos), Size = new Size(250, 20), DropDownStyle = ComboBoxStyle.DropDownList };
        yPos += 30;

        btnAddConnection = new Button { Text = "🔗 Connect", Location = new Point(10, yPos), Size = new Size(250, 30), BackColor = Color.LightCyan };
        btnAddConnection.Click += BtnAddConnection_Click;

        leftPanel.Controls.AddRange(new Control[] {
                lblDbStatus, lblAddCenter, lblName, txtName, lblAddress, txtAddress,
                lblCoords, lblX, numX, lblY, numY, lblHint, btnAddCenter,
                lblSports, lstCenters, lblSportName, lstSports, lblFee, numFee, btnAddSport,
                lblConnection, cmbFromCenter, cmbToCenter, btnAddConnection
            });

        // ==================== CENTER PANEL ====================
        var centerPanel = new Panel
        {
            Location = new Point(300, 10),
            Size = new Size(280, 690),
            BorderStyle = BorderStyle.FixedSingle
        };

        yPos = 10;

        var lblSearch = new System.Windows.Forms.Label
        {
            Text = "🔍 Find Centers",
            Location = new Point(10, yPos),
            Size = new Size(260, 20),
            Font = new System.Drawing.Font("Arial", 11, FontStyle.Bold)
        };
        yPos += 30;

        var lblUserLocation = new System.Windows.Forms.Label
        {
            Text = "📍 Your Location:",
            Location = new Point(10, yPos),
            Size = new Size(260, 20),
            Font = new System.Drawing.Font("Arial", 9, FontStyle.Bold)
        };
        yPos += 25;

        var lblUserX = new System.Windows.Forms.Label { Text = "Your X:", Location = new Point(10, yPos), Size = new Size(60, 20) };
        numUserX = new NumericUpDown { Location = new Point(70, yPos), Size = new Size(80, 20), Maximum = 800, Minimum = 0 };

        var lblUserY = new System.Windows.Forms.Label { Text = "Y:", Location = new Point(160, yPos), Size = new Size(30, 20) };
        numUserY = new NumericUpDown { Location = new Point(190, yPos), Size = new Size(70, 20), Maximum = 600, Minimum = 0 };
        yPos += 30;

        var lblUserAddr = new System.Windows.Forms.Label { Text = "Address (Optional):", Location = new Point(10, yPos), Size = new Size(260, 20) };
        yPos += 25;

        txtUserAddress = new TextBox { Location = new Point(10, yPos), Size = new Size(250, 20), PlaceholderText = "e.g., Near Main Street" };
        yPos += 30;

        var lblSportFilter = new System.Windows.Forms.Label { Text = "🎮 Sport Filter:", Location = new Point(10, yPos), Size = new Size(260, 20) };
        yPos += 25;

        txtSportFilter = new TextBox { Location = new Point(10, yPos), Size = new Size(250, 20), PlaceholderText = "e.g., Bowling, Basketball" };
        yPos += 35;

        btnSearch = new Button
        {
            Text = "🎯 Find Nearest Centers",
            Location = new Point(10, yPos),
            Size = new Size(250, 35),
            BackColor = Color.FromArgb(135, 206, 250),
            Font = new System.Drawing.Font("Arial", 9, FontStyle.Bold)
        };
        btnSearch.Click += BtnSearch_Click;
        yPos += 45;

        btnLocate = new Button { Text = "🗺️ Show on Map", Location = new Point(10, yPos), Size = new Size(120, 30), BackColor = Color.LightYellow };
        btnLocate.Click += BtnLocate_Click;

        btnShowAll = new Button { Text = "📋 Show All", Location = new Point(140, yPos), Size = new Size(120, 30), BackColor = Color.LightGreen };
        btnShowAll.Click += BtnShowAll_Click;
        yPos += 40;

        btnDeleteCenter = new Button { Text = "🗑️ Delete Selected", Location = new Point(10, yPos), Size = new Size(250, 30), BackColor = Color.LightCoral };
        btnDeleteCenter.Click += BtnDeleteCenter_Click;
        yPos += 40;

        var lblResults = new System.Windows.Forms.Label
        {
            Text = "📊 Results:",
            Location = new Point(10, yPos),
            Size = new Size(260, 20),
            Font = new System.Drawing.Font("Arial", 10, FontStyle.Bold)
        };
        yPos += 25;

        lstResults = new ListBox
        {
            Location = new Point(10, yPos),
            Size = new Size(250, 315),
            Font = new System.Drawing.Font("Consolas", 8)
        };
        lstResults.DoubleClick += LstResults_DoubleClick;

        centerPanel.Controls.AddRange(new Control[] {
                lblSearch, lblUserLocation, lblUserX, numUserX, lblUserY, numUserY,
                lblUserAddr, txtUserAddress, lblSportFilter, txtSportFilter,
                btnSearch, btnLocate, btnShowAll, btnDeleteCenter, lblResults, lstResults
            });

        // ==================== RIGHT PANEL ====================
        var rightPanel = new Panel
        {
            Location = new Point(590, 10),
            Size = new Size(590, 690),
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblMap = new System.Windows.Forms.Label
        {
            Text = "🗺️ Canumay West, Valenzuela Map",
            Location = new Point(10, 10),
            Size = new Size(400, 25),
            Font = new System.Drawing.Font("Arial", 12, FontStyle.Bold)
        };

        btnLoadMapImage = new Button
        {
            Text = "📁 Load Map",
            Location = new Point(450, 8),
            Size = new Size(120, 25),
            BackColor = Color.LightSkyBlue
        };
        btnLoadMapImage.Click += BtnLoadMapImage_Click;

        lblMapInstructions = new System.Windows.Forms.Label
        {
            Text = "📌 Load map image | 📍 Click map to place centers | 🔗 Blue lines = connections | 🔴 Red dots = centers",
            Location = new Point(10, 40),
            Size = new Size(570, 60),
            Font = new System.Drawing.Font("Arial", 9),
            ForeColor = Color.DarkBlue,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.FromArgb(255, 255, 224),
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

    // ==================== EVENT HANDLERS ====================

    private void BtnLoadMapImage_Click(object sender, EventArgs e)
    {
        using (var openFileDialog = new OpenFileDialog())
        {
            openFileDialog.Title = "Select Map Image of Canumay West";
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    mapBackgroundImage = Image.FromFile(openFileDialog.FileName);
                    mapPanel.Invalidate();
                    MessageBox.Show("✅ Map loaded! Click on the map to get coordinates.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            tooltip.Show($"✓ Coordinates: ({e.X}, {e.Y})", mapPanel, e.Location, 2000);
        }
    }

    private void BtnAddCenter_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAddress.Text))
        {
            MessageBox.Show("⚠️ Please enter name and address.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var center = new RecreationalCenter(txtName.Text, txtAddress.Text,
            new Point((int)numX.Value, (int)numY.Value));
        graph.AddCenter(center);

        txtName.Clear();
        txtAddress.Clear();
        numX.Value = 0;
        numY.Value = 0;

        UpdateCenterLists();
        UpdateMapDisplay();
        MessageBox.Show($"✅ '{center.Name}' added successfully!", "Success",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnAddSport_Click(object sender, EventArgs e)
    {
        if (lstCenters.SelectedItem == null || lstSports.SelectedItem == null)
        {
            MessageBox.Show("⚠️ Please select a center and sport.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var center = (RecreationalCenter)lstCenters.SelectedItem;
        var sportName = lstSports.SelectedItem.ToString();
        var fee = numFee.Value;

        if (center.Sports.Any(s => s.Name == sportName))
        {
            MessageBox.Show("⚠️ This sport already exists for this center.", "Warning",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var sport = new Sport(sportName, fee);
        graph.AddSportToCenter(center, sport);

        MessageBox.Show($"✅ {sportName} (₱{fee}) added to {center.Name}!", "Success",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        UpdateMapDisplay();
    }

    private void BtnAddConnection_Click(object sender, EventArgs e)
    {
        if (cmbFromCenter.SelectedItem == null || cmbToCenter.SelectedItem == null)
        {
            MessageBox.Show("⚠️ Please select two centers.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var from = (RecreationalCenter)cmbFromCenter.SelectedItem;
        var to = (RecreationalCenter)cmbToCenter.SelectedItem;

        if (from == to)
        {
            MessageBox.Show("⚠️ Cannot connect a center to itself.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        double distance = CalculateDistance(from.Location, to.Location);
        graph.AddEdge(from, to, distance);

        MessageBox.Show($"✅ Connected!\n{from.Name} ↔ {to.Name}\nDistance: {distance:F2} units",
            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        UpdateMapDisplay();
    }

    // ==================== SEARCH WITH DISTANCE CALCULATION ====================
    private void BtnSearch_Click(object sender, EventArgs e)
    {
        lstResults.Items.Clear();
        var allCenters = graph.GetAllCenters();
        var sportFilter = txtSportFilter.Text.Trim().ToLower();

        var filteredCenters = allCenters.Where(c =>
            string.IsNullOrWhiteSpace(sportFilter) ||
            c.Sports.Any(s => s.Name.ToLower().Contains(sportFilter))
        ).ToList();

        if (filteredCenters.Count == 0)
        {
            lstResults.Items.Add("❌ No centers found matching your criteria.");
            lstResults.Items.Add("");
            lstResults.Items.Add("💡 Tips:");
            lstResults.Items.Add("  • Check your sport spelling");
            lstResults.Items.Add("  • Try a different sport");
            lstResults.Items.Add("  • Clear filter to see all");

            showUserLocation = false;
            userLocationOnMap = null;
            UpdateMapDisplay();
            return;
        }

        var userLocation = new Point((int)numUserX.Value, (int)numUserY.Value);
        bool hasUserLocation = numUserX.Value > 0 || numUserY.Value > 0;

        if (hasUserLocation)
        {
            // Store user location for map display
            userLocationOnMap = userLocation;
            showUserLocation = true;

            lstResults.Items.Add("═══════════════════════════════");
            lstResults.Items.Add("📍 YOUR LOCATION");
            lstResults.Items.Add("═══════════════════════════════");
            lstResults.Items.Add($"Coordinates: ({userLocation.X}, {userLocation.Y})");
            if (!string.IsNullOrWhiteSpace(txtUserAddress.Text))
            {
                lstResults.Items.Add($"Address: {txtUserAddress.Text}");
            }
            lstResults.Items.Add("");
            lstResults.Items.Add("🎯 NEAREST RECREATIONAL CENTERS");
            lstResults.Items.Add("═══════════════════════════════");
            lstResults.Items.Add("");

            var centersWithDistance = filteredCenters.Select(c => new
            {
                Center = c,
                Distance = CalculateDistance(userLocation, c.Location)
            }).OrderBy(x => x.Distance).ToList();

            int rank = 1;
            foreach (var item in centersWithDistance)
            {
                var center = item.Center;
                var distance = item.Distance;

                lstResults.Items.Add($"┌─ RANK #{rank} ─────────────────────");
                lstResults.Items.Add($"│ 🏢 {center.Name}");
                lstResults.Items.Add($"│ 📍 {center.Address}");
                lstResults.Items.Add($"│ 📏 Distance: {distance:F2} units away");
                lstResults.Items.Add($"│ 📌 Map: ({center.Location.X}, {center.Location.Y})");
                lstResults.Items.Add($"│");

                if (center.Sports.Count > 0)
                {
                    lstResults.Items.Add($"│ 🎮 SPORTS & FEES:");
                    decimal totalFees = 0;
                    foreach (var sport in center.Sports)
                    {
                        lstResults.Items.Add($"│   • {sport.Name.PadRight(15)} ₱{sport.Fee}");
                        totalFees += sport.Fee;
                    }
                    lstResults.Items.Add($"│");
                    lstResults.Items.Add($"│ 💰 TOTAL (All Sports): ₱{totalFees}");
                }
                else
                {
                    lstResults.Items.Add($"│ 🎮 No sports added yet");
                }

                var connections = graph.GetConnections(center);
                if (connections.Count > 0)
                {
                    lstResults.Items.Add($"│ 🔗 Connected to {connections.Count} center(s)");
                }

                lstResults.Items.Add($"└────────────────────────────────");
                lstResults.Items.Add("");
                rank++;
            }

            lstResults.Items.Add("═══════════════════════════════");
            lstResults.Items.Add($"📊 SUMMARY");
            lstResults.Items.Add("═══════════════════════════════");
            lstResults.Items.Add($"✓ Found: {centersWithDistance.Count} center(s)");
            if (centersWithDistance.Count > 0)
            {
                lstResults.Items.Add($"🏆 Closest: {centersWithDistance[0].Center.Name}");
                lstResults.Items.Add($"   Distance: {centersWithDistance[0].Distance:F2} units");

                if (centersWithDistance.Count > 1)
                {
                    lstResults.Items.Add($"📍 Farthest: {centersWithDistance[centersWithDistance.Count - 1].Center.Name}");
                    lstResults.Items.Add($"   Distance: {centersWithDistance[centersWithDistance.Count - 1].Distance:F2} units");
                }
            }
            lstResults.Items.Add("═══════════════════════════════");

            // Update map to show user location and paths
            UpdateMapDisplay();
        }
        else
        {
            showUserLocation = false;
            userLocationOnMap = null;

            lstResults.Items.Add("ℹ️  Enter your coordinates above");
            lstResults.Items.Add("   to see distances & rankings!");
            lstResults.Items.Add("");
            lstResults.Items.Add("═══════════════════════════════");
            lstResults.Items.Add("📋 ALL MATCHING CENTERS");
            lstResults.Items.Add("═══════════════════════════════");
            lstResults.Items.Add("");

            foreach (var center in filteredCenters)
            {
                lstResults.Items.Add($"┌─ {center.Name} ─────────────────");
                lstResults.Items.Add($"│ 📍 {center.Address}");
                lstResults.Items.Add($"│ 📌 Location: ({center.Location.X}, {center.Location.Y})");
                lstResults.Items.Add($"│");
                lstResults.Items.Add($"│ 🎮 SPORTS & FEES:");

                if (center.Sports.Count > 0)
                {
                    decimal totalFees = 0;
                    foreach (var sport in center.Sports)
                    {
                        lstResults.Items.Add($"│   • {sport.Name.PadRight(15)} ₱{sport.Fee}");
                        totalFees += sport.Fee;
                    }
                    lstResults.Items.Add($"│");
                    lstResults.Items.Add($"│ 💰 TOTAL: ₱{totalFees}");
                }
                else
                {
                    lstResults.Items.Add($"│   No sports added yet");
                }

                lstResults.Items.Add($"└────────────────────────────────");
                lstResults.Items.Add("");
            }

            lstResults.Items.Add("═══════════════════════════════");
            lstResults.Items.Add($"Found {filteredCenters.Count} center(s)");
            lstResults.Items.Add("═══════════════════════════════");

            UpdateMapDisplay();
        }
    }

    private void BtnLocate_Click(object sender, EventArgs e)
    {
        UpdateMapDisplay();

        var sportFilter = txtSportFilter.Text.Trim().ToLower();
        var filteredCount = graph.GetAllCenters().Count(c =>
            string.IsNullOrWhiteSpace(sportFilter) ||
            c.Sports.Any(s => s.Name.ToLower().Contains(sportFilter))
        );

        MessageBox.Show($"🗺️ Map Updated!\n\n✓ Showing {filteredCount} center(s)\n" +
            $"✓ Matching your filter criteria",
            "Map Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnShowAll_Click(object sender, EventArgs e)
    {
        lstResults.Items.Clear();
        var allCenters = graph.GetAllCenters();

        lstResults.Items.Add("═══════════════════════════════");
        lstResults.Items.Add("📊 DATABASE STATUS");
        lstResults.Items.Add("═══════════════════════════════");
        lstResults.Items.Add($"Total Centers: {allCenters.Count}");
        lstResults.Items.Add("");

        foreach (var center in allCenters)
        {
            lstResults.Items.Add($"┌─ {center.Name} ─────────────────");
            lstResults.Items.Add($"│ 📍 {center.Address}");
            lstResults.Items.Add($"│ 📌 ({center.Location.X}, {center.Location.Y})");
            lstResults.Items.Add($"│");
            lstResults.Items.Add($"│ 🎮 Sports: {center.Sports.Count}");

            if (center.Sports.Count > 0)
            {
                foreach (var sport in center.Sports)
                {
                    lstResults.Items.Add($"│   • {sport.Name}: ₱{sport.Fee}");
                }
            }

            var connections = graph.GetConnections(center);
            lstResults.Items.Add($"│");
            lstResults.Items.Add($"│ 🔗 Connections: {connections.Count}");
            foreach (var edge in connections)
            {
                lstResults.Items.Add($"│   → {edge.To.Name} ({edge.Distance:F2})");
            }
            lstResults.Items.Add($"└────────────────────────────────");
            lstResults.Items.Add("");
        }
    }

    private void BtnDeleteCenter_Click(object sender, EventArgs e)
    {
        if (lstCenters.SelectedItem == null)
        {
            MessageBox.Show("⚠️ Please select a center to delete.", "Validation Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var center = (RecreationalCenter)lstCenters.SelectedItem;
        var result = MessageBox.Show(
            $"🗑️ Delete '{center.Name}'?\n\nThis will also delete:\n• All sports\n• All connections",
            "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            dbManager.DeleteCenter(center.Id);
            graph = new RecCenterGraph(dbManager);

            UpdateCenterLists();
            UpdateMapDisplay();

            MessageBox.Show($"✅ '{center.Name}' deleted!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            string result = $"🔍 SHORTEST PATHS (Dijkstra's Algorithm)\n\n";
            result += $"From: {center.Name}\n";
            result += $"━━━━━━━━━━━━━━━━━━━━━━━━━━━\n\n";

            foreach (var kvp in distances.OrderBy(x => x.Value))
            {
                if (kvp.Key != center && kvp.Value != double.MaxValue)
                {
                    result += $"→ {kvp.Key.Name}\n";
                    result += $"  Distance: {kvp.Value:F2} units\n\n";
                }
            }

            if (distances.Count(x => x.Value != double.MaxValue) == 1)
            {
                result += "⚠️ No connections to other centers yet.";
            }

            MessageBox.Show(result, "Shortest Paths Analysis",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    // ==================== MAP VISUALIZATION ====================
    private void MapPanel_Paint(object sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        if (mapBackgroundImage != null)
        {
            g.DrawImage(mapBackgroundImage, 0, 0, mapPanel.Width, mapPanel.Height);
        }

        var sportFilter = txtSportFilter.Text.Trim().ToLower();
        var filteredCenters = graph.GetAllCenters().Where(c =>
            string.IsNullOrWhiteSpace(sportFilter) ||
            c.Sports.Any(s => s.Name.ToLower().Contains(sportFilter))
        ).ToList();

        var drawn = new HashSet<string>();

        // Draw existing connections between centers
        foreach (var center in filteredCenters)
        {
            var connections = graph.GetConnections(center);
            foreach (var edge in connections)
            {
                if (!filteredCenters.Contains(edge.To)) continue;

                string key1 = $"{center.Id}-{edge.To.Id}";
                string key2 = $"{edge.To.Id}-{center.Id}";

                if (!drawn.Contains(key1) && !drawn.Contains(key2))
                {
                    using (var pen = new Pen(Color.Blue, 3))
                    {
                        g.DrawLine(pen, center.Location, edge.To.Location);
                    }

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
                    g.DrawString(distText, new System.Drawing.Font("Arial", 9, FontStyle.Bold),
                        Brushes.DarkBlue, midPoint.X - textSize.Width / 2, midPoint.Y - textSize.Height / 2);

                    drawn.Add(key1);
                }
            }
        }

        // Draw paths from user location to all filtered centers (if user location exists)
        if (showUserLocation && userLocationOnMap.HasValue)
        {
            var userLoc = userLocationOnMap.Value;

            foreach (var center in filteredCenters)
            {
                // Draw dashed green line from user to each center
                using (var pen = new Pen(Color.FromArgb(34, 139, 34), 2))
                {
                    pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    g.DrawLine(pen, userLoc, center.Location);
                }

                // Draw distance label
                var distance = CalculateDistance(userLoc, center.Location);
                var midPoint = new PointF(
                    (userLoc.X + center.Location.X) / 2f,
                    (userLoc.Y + center.Location.Y) / 2f
                );

                var distText = $"{distance:F0}";
                var textSize = g.MeasureString(distText, new System.Drawing.Font("Arial", 8, FontStyle.Bold));
                var bgRect = new RectangleF(
                    midPoint.X - textSize.Width / 2 - 2,
                    midPoint.Y - textSize.Height / 2 - 2,
                    textSize.Width + 4,
                    textSize.Height + 4
                );

                g.FillRectangle(Brushes.White, bgRect);
                g.DrawRectangle(new Pen(Color.FromArgb(34, 139, 34), 1), Rectangle.Round(bgRect));
                g.DrawString(distText, new System.Drawing.Font("Arial", 8, FontStyle.Bold),
                    Brushes.DarkGreen, midPoint.X - textSize.Width / 2, midPoint.Y - textSize.Height / 2);
            }
        }

        // Draw center markers (recreational centers)
        foreach (var center in filteredCenters)
        {
            var x = center.Location.X;
            var y = center.Location.Y;

            g.FillEllipse(Brushes.Red, x - 10, y - 10, 20, 20);
            g.DrawEllipse(new Pen(Color.DarkRed, 3), x - 10, y - 10, 20, 20);
            g.FillEllipse(Brushes.White, x - 4, y - 4, 8, 8);

            var labelText = center.Name;
            var font = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
            var textSize = g.MeasureString(labelText, font);
            var labelRect = new RectangleF(x + 15, y - 10, textSize.Width + 8, textSize.Height + 6);

            g.FillRectangle(Brushes.White, labelRect);
            g.DrawRectangle(new Pen(Color.Red, 2), Rectangle.Round(labelRect));
            g.DrawString(labelText, font, Brushes.DarkRed, x + 19, y - 7);

            if (center.Sports.Count > 0)
            {
                var badge = $"{center.Sports.Count}";
                var badgeFont = new System.Drawing.Font("Arial", 8, FontStyle.Bold);
                g.FillEllipse(Brushes.Gold, x + 6, y - 14, 18, 18);
                g.DrawEllipse(new Pen(Color.DarkGoldenrod, 2), x + 6, y - 14, 18, 18);

                var badgeSize = g.MeasureString(badge, badgeFont);
                g.DrawString(badge, badgeFont, Brushes.Black,
                    x + 15 - badgeSize.Width / 2, y - 5 - badgeSize.Height / 2);
            }
        }

        // Draw user location marker (if it exists)
        if (showUserLocation && userLocationOnMap.HasValue)
        {
            var userX = userLocationOnMap.Value.X;
            var userY = userLocationOnMap.Value.Y;

            // Draw purple/magenta marker for user
            g.FillEllipse(Brushes.MediumPurple, userX - 12, userY - 12, 24, 24);
            g.DrawEllipse(new Pen(Color.Purple, 3), userX - 12, userY - 12, 24, 24);

            // Draw person icon (simple representation)
            g.FillEllipse(Brushes.White, userX - 4, userY - 6, 8, 8); // Head
            g.FillRectangle(Brushes.White, userX - 3, userY + 2, 6, 6); // Body

            // Draw "YOU" label
            var youLabel = "YOU";
            var youFont = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
            var youSize = g.MeasureString(youLabel, youFont);
            var youRect = new RectangleF(userX + 17, userY - 10, youSize.Width + 8, youSize.Height + 6);

            g.FillRectangle(Brushes.White, youRect);
            g.DrawRectangle(new Pen(Color.Purple, 2), Rectangle.Round(youRect));
            g.DrawString(youLabel, youFont, Brushes.Purple, userX + 21, userY - 7);
        }

        DrawLegend(g, mapPanel.Width, mapPanel.Height);
    }

    private void DrawLegend(Graphics g, int width, int height)
    {
        var legendX = width - 160;
        var legendY = 10;
        var legendHeight = showUserLocation ? 125 : 95; // Increase height when user location is shown

        g.FillRectangle(new SolidBrush(Color.FromArgb(240, 255, 255, 255)), legendX, legendY, 145, legendHeight);
        g.DrawRectangle(new Pen(Color.Black, 2), legendX, legendY, 145, legendHeight);

        var fontTitle = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
        g.DrawString("LEGEND", fontTitle, Brushes.Black, legendX + 8, legendY + 8);

        int yOffset = legendY + 33;

        // Recreation Center
        g.FillEllipse(Brushes.Red, legendX + 12, yOffset, 14, 14);
        g.DrawString("Recreation Center", new System.Drawing.Font("Arial", 8),
            Brushes.Black, legendX + 32, yOffset);
        yOffset += 25;

        // Connection Path
        g.DrawLine(new Pen(Color.Blue, 3), legendX + 12, yOffset + 5, legendX + 26, yOffset + 5);
        g.DrawString("Connection Path", new System.Drawing.Font("Arial", 8),
            Brushes.Black, legendX + 32, yOffset);
        yOffset += 25;

        // Sport Count
        g.FillEllipse(Brushes.Gold, legendX + 12, yOffset, 14, 14);
        g.DrawString("Sport Count", new System.Drawing.Font("Arial", 8),
            Brushes.Black, legendX + 32, yOffset);
        yOffset += 25;

        // User Location (only show when active)
        if (showUserLocation)
        {
            g.FillEllipse(Brushes.MediumPurple, legendX + 12, yOffset, 14, 14);
            g.DrawString("Your Location", new System.Drawing.Font("Arial", 8),
                Brushes.Black, legendX + 32, yOffset);
        }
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

    // ==================== MAIN ENTRY POINT ====================
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new MainForm());
    }
}
