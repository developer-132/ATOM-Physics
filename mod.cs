using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("ATOM Physics Basic")]
[assembly: AssemblyCompany("LOOP Systems")]
[assembly: AssemblyCopyright("Copyright © LOOP Systems 2026")]
[assembly: AssemblyVersion("1.4.0.0")]

namespace AtomPhysicsBasic
{
    public enum ToolMode
    {
        SlingshotAtom,
        StaticPeg,
        GravityWell,
        SpringLink,
        PulseExplosion,
        Eraser
    }

    public class AtomBody
    {
        public float X, Y;
        public float VX, VY;
        public float Radius;
        public float Mass;
        public float Restitution;
        public Color BodyColor;
        public bool IsStatic;
        public bool IsGravityWell;
        public float WellStrength;
        public Queue<PointF> Trail = new Queue<PointF>();

        public AtomBody(float x, float y, float radius, float mass, Color color, bool isStatic = false)
        {
            X = x;
            Y = y;
            VX = 0;
            VY = 0;
            Radius = radius;
            Mass = isStatic ? 0f : mass;
            Restitution = 0.85f;
            BodyColor = color;
            IsStatic = isStatic;
            IsGravityWell = false;
            WellStrength = 0f;
        }

        public float InvMass
        {
            get { return IsStatic || Mass <= 0 ? 0f : 1f / Mass; }
        }
    }

    public class SpringJoint
    {
        public AtomBody BodyA;
        public AtomBody BodyB;
        public float RestLength;
        public float Stiffness;

        public SpringJoint(AtomBody a, AtomBody b, float stiffness = 12f)
        {
            BodyA = a;
            BodyB = b;
            float dx = b.X - a.X;
            float dy = b.Y - a.Y;
            RestLength = (float)Math.Sqrt(dx * dx + dy * dy);
            if (RestLength < 10f) RestLength = 10f;
            Stiffness = stiffness;
        }
    }

    // App Settings Data Structure saved to settings.dat
    public class AppSettings
    {
        public int DefaultThemeIndex = 0;
        public bool PowerSavingMode = false;
        public bool ShowAdvancedTelemetry = true;
        public float DefaultGravity = 650f;

        public void Save()
        {
            try
            {
                using (StreamWriter sw = new StreamWriter("settings.dat"))
                {
                    sw.WriteLine(DefaultThemeIndex);
                    sw.WriteLine(PowerSavingMode);
                    sw.WriteLine(ShowAdvancedTelemetry);
                    sw.WriteLine(DefaultGravity);
                }
            }
            catch { }
        }

        public void Load()
        {
            if (File.Exists("settings.dat"))
            {
                try
                {
                    using (StreamReader sr = new StreamReader("settings.dat"))
                    {
                        DefaultThemeIndex = int.Parse(sr.ReadLine());
                        PowerSavingMode = bool.Parse(sr.ReadLine());
                        ShowAdvancedTelemetry = bool.Parse(sr.ReadLine());
                        DefaultGravity = float.Parse(sr.ReadLine());
                    }
                }
                catch { }
            }
        }
    }

    // Persistent Settings Window (File > Settings)
    public class SettingsDialog : Form
    {
        private ComboBox cmbTheme;
        private CheckBox chkPowerSaver, chkAdvanced;
        private TextBox txtGravity;
        private AppSettings settings;

        public SettingsDialog(AppSettings currentSettings, EngineWindow parent)
        {
            settings = currentSettings;
            this.Text = "ATOM Physics - Application Settings";
            this.Size = new Size(360, 300);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(24, 27, 36);
            this.ForeColor = Color.White;

            int y = 20;

            AddLabel("Persistent App Preferences (settings.dat)", 16, ref y, true);

            Label lblTheme = new Label();
            lblTheme.Text = "Default Theme:";
            lblTheme.Location = new Point(16, y);
            lblTheme.AutoSize = true;
            this.Controls.Add(lblTheme);

            cmbTheme = new ComboBox();
            cmbTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTheme.Items.AddRange(new object[] { "Midnight Slate", "Deep Space", "Lab White" });
            cmbTheme.SelectedIndex = settings.DefaultThemeIndex;
            cmbTheme.Location = new Point(150, y - 3);
            cmbTheme.Width = 170;
            cmbTheme.BackColor = Color.FromArgb(40, 45, 58);
            cmbTheme.ForeColor = Color.White;
            this.Controls.Add(cmbTheme);
            y += 36;

            chkPowerSaver = new CheckBox();
            chkPowerSaver.Text = "Enable Power Saving Mode (30 FPS cap)";
            chkPowerSaver.Checked = settings.PowerSavingMode;
            chkPowerSaver.Location = new Point(16, y);
            chkPowerSaver.AutoSize = true;
            this.Controls.Add(chkPowerSaver);
            y += 28;

            chkAdvanced = new CheckBox();
            chkAdvanced.Text = "Show Advanced Telemetry HUD by default";
            chkAdvanced.Checked = settings.ShowAdvancedTelemetry;
            chkAdvanced.Location = new Point(16, y);
            chkAdvanced.AutoSize = true;
            this.Controls.Add(chkAdvanced);
            y += 36;

            Label lblGrav = new Label();
            lblGrav.Text = "Default Gravity:";
            lblGrav.Location = new Point(16, y);
            lblGrav.AutoSize = true;
            this.Controls.Add(lblGrav);

            txtGravity = new TextBox();
            txtGravity.Text = settings.DefaultGravity.ToString();
            txtGravity.Location = new Point(150, y - 3);
            txtGravity.Width = 170;
            txtGravity.BackColor = Color.FromArgb(40, 45, 58);
            txtGravity.ForeColor = Color.White;
            this.Controls.Add(txtGravity);
            y += 50;

            Button btnSave = new Button();
            btnSave.Text = "Save & Apply";
            btnSave.Location = new Point(80, y);
            btnSave.Size = new Size(100, 30);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.BackColor = Color.FromArgb(48, 55, 72);
            btnSave.ForeColor = Color.White;
            btnSave.Click += (s, e) => {
                settings.DefaultThemeIndex = cmbTheme.SelectedIndex;
                settings.PowerSavingMode = chkPowerSaver.Checked;
                settings.ShowAdvancedTelemetry = chkAdvanced.Checked;
                float.TryParse(txtGravity.Text, out settings.DefaultGravity);
                settings.Save();
                parent.ApplySettings(settings);
                this.Close();
            };
            this.Controls.Add(btnSave);

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(190, y);
            btnCancel.Size = new Size(100, 30);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.BackColor = Color.FromArgb(48, 55, 72);
            btnCancel.ForeColor = Color.White;
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);
        }

        private void AddLabel(string text, int x, ref int y, bool isHeader)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", isHeader ? 9.5f : 9f, isHeader ? FontStyle.Bold : FontStyle.Regular);
            lbl.ForeColor = isHeader ? Color.FromArgb(120, 180, 255) : Color.Gainsboro;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            this.Controls.Add(lbl);
            y += isHeader ? 28 : 22;
        }
    }

    public class EngineWindow : Form
    {
        private List<AtomBody> bodies = new List<AtomBody>();
        private List<SpringJoint> springs = new List<SpringJoint>();
        private Timer physicsTimer = new Timer();
        private Random rng = new Random();
        private AppSettings appSettings = new AppSettings();

        // Physics Parameters
        private float gravity = 650f;
        private float airDrag = 0.998f;
        private float globalRestitution = 0.85f;
        private float spawnRadius = 18f;
        private int subSteps = 6;
        private bool isPaused = false;
        private bool isSlowMotion = false;
        private bool powerSavingMode = false;
        private bool showTrails = true;
        private bool showVectors = false;
        private bool showGrid = true;
        private bool showAdvancedInfo = true;
        private bool atomToAtomGravity = false;
        private Color themeBackground = Color.FromArgb(18, 20, 26);
        private string activeSliderFocus = "None";
        private string customEquationText = "F = ma\nE = 0.5mv^2\n# Multiline experiment notes supported";

        // FPS Calculation
        private int frameCount = 0;
        private int currentFps = 60;
        private Timer fpsTimer = new Timer();

        // Tool & Interaction State
        private ToolMode currentTool = ToolMode.SlingshotAtom;
        private bool isDragging = false;
        private Point dragStart;
        private Point dragCurrent;
        private AtomBody selectedBodyForSpring = null;

        // UI Controls
        private MenuStrip mainMenu;
        private Panel settingsPanel;
        private Panel scrollContentPanel;
        private Button toggleMenuBtn;
        private ComboBox cmbTool, cmbPresets, cmbTheme;
        private TrackBar trkGrav, trkBounce, trkSize, trkSubSteps, trkDrag;
        private CheckBox chkTrails, chkVectors, chkGrid, chkAdvanced, chkNBody;
        private TextBox txtEquation;

        public EngineWindow(string fileToOpen = null)
        {
            appSettings.Load();
            ApplySettings(appSettings);

            this.Text = "ATOM Physics Basic v1.4";
            this.Size = new Size(1160, 740);
            this.MinimumSize = new Size(800, 550);
            this.DoubleBuffered = true;
            this.KeyPreview = true;

            if (File.Exists("logo.ico"))
            {
                try { this.Icon = new Icon("logo.ico"); } catch { }
            }

            BuildMainMenu();
            BuildSettingsMenu();

            if (!string.IsNullOrEmpty(fileToOpen) && File.Exists(fileToOpen))
            {
                LoadExperimentFile(fileToOpen);
            }
            else
            {
                LoadPreset("Newton's Cradle");
            }

            physicsTimer.Interval = powerSavingMode ? 33 : 16;
            physicsTimer.Tick += OnTick;
            physicsTimer.Start();

            fpsTimer.Interval = 1000;
            fpsTimer.Tick += (s, e) => {
                currentFps = frameCount;
                frameCount = 0;
            };
            fpsTimer.Start();

            this.Resize += (s, e) => {
                int menuHeight = mainMenu != null ? mainMenu.Height : 24;
                if (settingsPanel != null)
                {
                    settingsPanel.Location = new Point(this.ClientSize.Width - 285, menuHeight + 5);
                    settingsPanel.Size = new Size(270, this.ClientSize.Height - menuHeight - 15);
                    if (scrollContentPanel != null)
                        scrollContentPanel.Size = new Size(250, settingsPanel.ClientSize.Height - 10);
                }
                if (toggleMenuBtn != null)
                    toggleMenuBtn.Location = new Point(this.ClientSize.Width - 155, menuHeight + 2);
                this.Invalidate();
            };

            this.MouseDown += OnCanvasMouseDown;
            this.MouseMove += OnCanvasMouseMove;
            this.MouseUp += OnCanvasMouseUp;
            this.KeyDown += OnKeyDown;
        }

        public void ApplySettings(AppSettings set)
        {
            powerSavingMode = set.PowerSavingMode;
            showAdvancedInfo = set.ShowAdvancedTelemetry;
            gravity = set.DefaultGravity;
            if (physicsTimer != null) physicsTimer.Interval = powerSavingMode ? 33 : 16;

            if (set.DefaultThemeIndex == 0) themeBackground = Color.FromArgb(18, 20, 26);
            else if (set.DefaultThemeIndex == 1) themeBackground = Color.FromArgb(8, 10, 14);
            else if (set.DefaultThemeIndex == 2) themeBackground = Color.FromArgb(235, 238, 245);
            
            this.BackColor = themeBackground;
            this.Invalidate();
        }

        private void BuildMainMenu()
        {
            mainMenu = new MenuStrip();
            mainMenu.BackColor = Color.FromArgb(32, 36, 48);
            mainMenu.ForeColor = Color.White;

            ToolStripMenuItem fileMenu = new ToolStripMenuItem("&File");
            fileMenu.DropDownItems.Add("New Experiment", null, (s, e) => { bodies.Clear(); springs.Clear(); });
            fileMenu.DropDownItems.Add("Export Experiment (.aexp)...", null, (s, e) => ExportExperiment());
            fileMenu.DropDownItems.Add("-");
            fileMenu.DropDownItems.Add("Settings...", null, (s, e) => {
                SettingsDialog setDlg = new SettingsDialog(appSettings, this);
                setDlg.ShowDialog();
            });
            fileMenu.DropDownItems.Add("-");
            fileMenu.DropDownItems.Add("Exit", null, (s, e) => Application.Exit());

            ToolStripMenuItem editMenu = new ToolStripMenuItem("&Edit");
            editMenu.DropDownItems.Add("Clear Workspace [C]", null, (s, e) => { bodies.Clear(); springs.Clear(); });
            editMenu.DropDownItems.Add("Reset Preset [R]", null, (s, e) => LoadPreset(cmbPresets.SelectedItem.ToString()));

            ToolStripMenuItem viewMenu = new ToolStripMenuItem("&View");
            viewMenu.DropDownItems.Add("Toggle Settings Panel [Tab]", null, (s, e) => ToggleSettingsPanel());
            viewMenu.DropDownItems.Add("Toggle Motion Trails", null, (s, e) => { showTrails = !showTrails; if(chkTrails!=null) chkTrails.Checked = showTrails; });
            viewMenu.DropDownItems.Add("Toggle Background Grid", null, (s, e) => { showGrid = !showGrid; if(chkGrid!=null) chkGrid.Checked = showGrid; });

            ToolStripMenuItem optionsMenu = new ToolStripMenuItem("&Options");
            optionsMenu.DropDownItems.Add("Toggle Power Saving Mode", null, (s, e) => {
                powerSavingMode = !powerSavingMode;
                appSettings.PowerSavingMode = powerSavingMode;
                appSettings.Save();
                physicsTimer.Interval = powerSavingMode ? 33 : 16;
                MessageBox.Show("Power Saving Mode: " + (powerSavingMode ? "Enabled (30 FPS cap)" : "Disabled (60 FPS)"), "ATOM Physics", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            optionsMenu.DropDownItems.Add("Flip Gravity Force [F]", null, (s, e) => gravity = -gravity);

            ToolStripMenuItem helpMenu = new ToolStripMenuItem("&Help");
            helpMenu.DropDownItems.Add("Keybinds Guide", null, (s, e) => {
                MessageBox.Show("Keybinds:\n[P] Pause/Resume\n[S] Slow-Motion\n[F] Flip Gravity\n[R] Reset Preset\n[C] Clear Workspace\n[Tab] Toggle Settings Menu", "Keybinds Guide", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
            helpMenu.DropDownItems.Add("About ATOM Physics...", null, (s, e) => {
                MessageBox.Show("ATOM Physics Basic v1.4\nDeveloped by LOOP Systems\nProfessional 2D Physics Engine Simulator", "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            mainMenu.Items.Add(fileMenu);
            mainMenu.Items.Add(editMenu);
            mainMenu.Items.Add(viewMenu);
            mainMenu.Items.Add(optionsMenu);
            mainMenu.Items.Add(helpMenu);

            this.MainMenuStrip = mainMenu;
            this.Controls.Add(mainMenu);
        }

        private void BuildSettingsMenu()
        {
            int menuHeight = mainMenu != null ? mainMenu.Height : 24;

            toggleMenuBtn = new Button();
            toggleMenuBtn.Text = "Hide Settings [Tab]";
            toggleMenuBtn.Size = new Size(145, 26);
            toggleMenuBtn.Location = new Point(this.ClientSize.Width - 155, menuHeight + 2);
            toggleMenuBtn.FlatStyle = FlatStyle.Flat;
            toggleMenuBtn.BackColor = Color.FromArgb(40, 45, 58);
            toggleMenuBtn.ForeColor = Color.White;
            toggleMenuBtn.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            toggleMenuBtn.TabStop = false;
            toggleMenuBtn.Click += (s, e) => ToggleSettingsPanel();
            this.Controls.Add(toggleMenuBtn);

            settingsPanel = new Panel();
            settingsPanel.Size = new Size(270, this.ClientSize.Height - menuHeight - 15);
            settingsPanel.Location = new Point(this.ClientSize.Width - 285, menuHeight + 5);
            settingsPanel.BackColor = Color.FromArgb(24, 27, 36);
            settingsPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(settingsPanel);

            scrollContentPanel = new Panel();
            scrollContentPanel.Location = new Point(5, 5);
            scrollContentPanel.Size = new Size(250, settingsPanel.ClientSize.Height - 10);
            scrollContentPanel.AutoScroll = true;
            settingsPanel.Controls.Add(scrollContentPanel);

            int y = 5;

            AddHeader("INTERACTION TOOL", ref y);
            cmbTool = new ComboBox();
            cmbTool.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTool.Items.AddRange(new object[] {
                "1. Slingshot Atom",
                "2. Static Bumper Peg",
                "3. Gravity Attractor Well",
                "4. Spring Link (Click 2)",
                "5. Pulse / Shockwave",
                "6. Eraser (Click Object)"
            });
            cmbTool.SelectedIndex = 0;
            cmbTool.Location = new Point(8, y);
            cmbTool.Width = 220;
            cmbTool.BackColor = Color.FromArgb(40, 45, 58);
            cmbTool.ForeColor = Color.White;
            cmbTool.TabStop = false;
            cmbTool.SelectedIndexChanged += (s, e) => {
                currentTool = (ToolMode)cmbTool.SelectedIndex;
                selectedBodyForSpring = null;
            };
            scrollContentPanel.Controls.Add(cmbTool);
            y += 34;

            AddHeader("SCENE PRESETS", ref y);
            cmbPresets = new ComboBox();
            cmbPresets.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPresets.Items.AddRange(new object[] {
                "Newton's Cradle",
                "Plinko Pegboard",
                "Orbital Gravity Well",
                "Soft-Body Jelly Cube",
                "Zero-G Gas Chamber"
            });
            cmbPresets.SelectedIndex = 0;
            cmbPresets.Location = new Point(8, y);
            cmbPresets.Width = 220;
            cmbPresets.BackColor = Color.FromArgb(40, 45, 58);
            cmbPresets.ForeColor = Color.White;
            cmbPresets.TabStop = false;
            cmbPresets.SelectedIndexChanged += (s, e) => LoadPreset(cmbPresets.SelectedItem.ToString());
            scrollContentPanel.Controls.Add(cmbPresets);
            y += 38;

            AddHeader("PHYSICS CONSTANTS", ref y);

            AddSliderLabel("Gravity Force:", ref y);
            trkGrav = AddSlider(-1500, 1500, (int)Math.Max(-1500, Math.Min(1500, gravity)), ref y);
            trkGrav.Scroll += (s, e) => {
                gravity = trkGrav.Value;
                activeSliderFocus = "Gravity: " + gravity;
            };

            AddSliderLabel("Restitution (Bounce):", ref y);
            trkBounce = AddSlider(0, 100, 85, ref y);
            trkBounce.Scroll += (s, e) => {
                globalRestitution = trkBounce.Value / 100f;
                activeSliderFocus = "Restitution: " + trkBounce.Value + "%";
                foreach (var b in bodies) b.Restitution = globalRestitution;
            };

            AddSliderLabel("Spawn Object Size:", ref y);
            trkSize = AddSlider(8, 45, 18, ref y);
            trkSize.Scroll += (s, e) => {
                spawnRadius = trkSize.Value;
                activeSliderFocus = "Spawn Size: " + spawnRadius + "px";
            };

            AddSliderLabel("Simulation Sub-Steps:", ref y);
            trkSubSteps = AddSlider(1, 15, 6, ref y);
            trkSubSteps.Scroll += (s, e) => {
                subSteps = trkSubSteps.Value;
                activeSliderFocus = "Sub-Steps: " + subSteps;
            };

            AddSliderLabel("Air Friction Damping:", ref y);
            trkDrag = AddSlider(950, 1000, 998, ref y);
            trkDrag.Scroll += (s, e) => {
                airDrag = trkDrag.Value / 1000f;
                activeSliderFocus = "Air Drag: " + (airDrag * 100f).ToString("0.0") + "%";
            };

            AddHeader("MULTILINE EXPERIMENT NOTES", ref y);
            Label lblEq = new Label();
            lblEq.Text = "Notes & Equations (Saved to .aexp):";
            lblEq.Font = new Font("Segoe UI", 8f);
            lblEq.ForeColor = Color.Gainsboro;
            lblEq.Location = new Point(8, y);
            lblEq.AutoSize = true;
            scrollContentPanel.Controls.Add(lblEq);
            y += 18;

            txtEquation = new TextBox();
            txtEquation.Text = customEquationText;
            txtEquation.Multiline = true;
            txtEquation.ScrollBars = ScrollBars.Vertical;
            txtEquation.Location = new Point(8, y);
            txtEquation.Size = new Size(220, 65);
            txtEquation.BackColor = Color.FromArgb(40, 45, 58);
            txtEquation.ForeColor = Color.White;
            txtEquation.Font = new Font("Consolas", 8.5f);
            txtEquation.TextChanged += (s, e) => customEquationText = txtEquation.Text;
            scrollContentPanel.Controls.Add(txtEquation);
            y += 75;

            AddHeader("DISPLAY & PREFERENCES", ref y);
            chkTrails = AddCheckBox("Motion Trails", showTrails, ref y, (v) => showTrails = v);
            chkVectors = AddCheckBox("Velocity Vectors", showVectors, ref y, (v) => showVectors = v);
            chkGrid = AddCheckBox("Background Grid", showGrid, ref y, (v) => showGrid = v);
            chkAdvanced = AddCheckBox("Advanced Telemetry HUD", showAdvancedInfo, ref y, (v) => showAdvancedInfo = v);
            chkNBody = AddCheckBox("Mutual Atom Gravity", atomToAtomGravity, ref y, (v) => atomToAtomGravity = v);

            y += 10;
            Button btnExport = AddActionButton("Export Experiment (.aexp)", 8, y, 220, (s, e) => ExportExperiment());
            y += 34;
            Button btnReset = AddActionButton("Reset [R]", 8, y, 106, (s, e) => LoadPreset(cmbPresets.SelectedItem.ToString()));
            Button btnClear = AddActionButton("Clear [C]", 120, y, 106, (s, e) => { bodies.Clear(); springs.Clear(); });
        }

        private void AddHeader(string text, ref int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(120, 180, 255);
            lbl.Location = new Point(8, y);
            lbl.AutoSize = true;
            scrollContentPanel.Controls.Add(lbl);
            y += 20;
        }

        private void AddSliderLabel(string text, ref int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new Font("Segoe UI", 8.5f);
            lbl.ForeColor = Color.Gainsboro;
            lbl.Location = new Point(8, y);
            lbl.AutoSize = true;
            scrollContentPanel.Controls.Add(lbl);
            y += 16;
        }

        private TrackBar AddSlider(int min, int max, int val, ref int y)
        {
            TrackBar tb = new TrackBar();
            tb.Minimum = min;
            tb.Maximum = max;
            tb.Value = Math.Max(min, Math.Min(max, val));
            tb.TickStyle = TickStyle.None;
            tb.Location = new Point(4, y);
            tb.Size = new Size(224, 24);
            tb.TabStop = false;
            scrollContentPanel.Controls.Add(tb);
            y += 30;
            return tb;
        }

        private CheckBox AddCheckBox(string text, bool initial, ref int y, Action<bool> onChanged)
        {
            CheckBox cb = new CheckBox();
            cb.Text = text;
            cb.Checked = initial;
            cb.ForeColor = Color.White;
            cb.Font = new Font("Segoe UI", 8.5f);
            cb.Location = new Point(10, y);
            cb.AutoSize = true;
            cb.TabStop = false;
            cb.CheckedChanged += (s, e) => onChanged(cb.Checked);
            scrollContentPanel.Controls.Add(cb);
            y += 24;
            return cb;
        }

        private Button AddActionButton(string text, int x, int y, int width, EventHandler onClick)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(width, 28);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.FromArgb(48, 55, 72);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            btn.TabStop = false;
            btn.Click += onClick;
            scrollContentPanel.Controls.Add(btn);
            return btn;
        }

        private void ToggleSettingsPanel()
        {
            settingsPanel.Visible = !settingsPanel.Visible;
            toggleMenuBtn.Text = settingsPanel.Visible ? "Hide Settings [Tab]" : "Show Settings [Tab]";
        }

        private void ExportExperiment()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "ATOM Experiment Files (*.aexp)|*.aexp";
                sfd.FileName = "MyExperiment.aexp";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName))
                        {
                            // Escape newlines in notes for safe single-line storage
                            string safeNotes = customEquationText.Replace("\r\n", "\\n").Replace("\n", "\\n");
                            sw.WriteLine(gravity + "|" + globalRestitution + "|" + airDrag + "|" + atomToAtomGravity + "|" + safeNotes);
                            sw.WriteLine(bodies.Count);
                            foreach (var b in bodies)
                            {
                                sw.WriteLine(b.X + "," + b.Y + "," + b.VX + "," + b.VY + "," + b.Radius + "," + b.Mass + "," + b.Restitution + "," + b.BodyColor.ToArgb() + "," + b.IsStatic + "," + b.IsGravityWell + "," + b.WellStrength);
                            }
                            sw.WriteLine(springs.Count);
                            foreach (var sp in springs)
                            {
                                int idxA = bodies.IndexOf(sp.BodyA);
                                int idxB = bodies.IndexOf(sp.BodyB);
                                sw.WriteLine(idxA + "," + idxB + "," + sp.RestLength + "," + sp.Stiffness);
                            }
                        }
                        MessageBox.Show("Experiment layout and multiline notes exported successfully!", "LOOP Systems", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error saving file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void LoadExperimentFile(string filepath)
        {
            try
            {
                using (StreamReader sr = new StreamReader(filepath))
                {
                    string firstLine = sr.ReadLine();
                    string[] globals = firstLine.Split('|');
                    gravity = float.Parse(globals[0]);
                    globalRestitution = float.Parse(globals[1]);
                    airDrag = float.Parse(globals[2]);
                    atomToAtomGravity = bool.Parse(globals[3]);
                    if (globals.Length > 4)
                    {
                        customEquationText = globals[4].Replace("\\n", "\r\n");
                        if (txtEquation != null) txtEquation.Text = customEquationText;
                    }

                    if(trkGrav != null) trkGrav.Value = (int)Math.Max(trkGrav.Minimum, Math.Min(trkGrav.Maximum, gravity));

                    bodies.Clear();
                    springs.Clear();

                    int bodyCount = int.Parse(sr.ReadLine());
                    for (int i = 0; i < bodyCount; i++)
                    {
                        string[] p = sr.ReadLine().Split(',');
                        AtomBody b = new AtomBody(float.Parse(p[0]), float.Parse(p[1]), float.Parse(p[4]), float.Parse(p[5]), Color.FromArgb(int.Parse(p[7])), bool.Parse(p[8]));
                        b.VX = float.Parse(p[2]);
                        b.VY = float.Parse(p[3]);
                        b.Restitution = float.Parse(p[6]);
                        b.IsGravityWell = bool.Parse(p[9]);
                        b.WellStrength = float.Parse(p[10]);
                        bodies.Add(b);
                    }

                    int springCount = int.Parse(sr.ReadLine());
                    for (int i = 0; i < springCount; i++)
                    {
                        string[] p = sr.ReadLine().Split(',');
                        int idxA = int.Parse(p[0]);
                        int idxB = int.Parse(p[1]);
                        if (idxA >= 0 && idxA < bodies.Count && idxB >= 0 && idxB < bodies.Count)
                        {
                            SpringJoint sp = new SpringJoint(bodies[idxA], bodies[idxB], float.Parse(p[3]));
                            sp.RestLength = float.Parse(p[2]);
                            springs.Add(sp);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading experiment: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadPreset("Newton's Cradle");
            }
        }

        private void LoadPreset(string presetName)
        {
            bodies.Clear();
            springs.Clear();
            selectedBodyForSpring = null;

            float simWidth = settingsPanel.Visible ? this.ClientSize.Width - 290 : this.ClientSize.Width;

            if (presetName == "Newton's Cradle")
            {
                gravity = 700f;
                globalRestitution = 1.0f;
                float startX = simWidth * 0.35f;
                float anchorY = 140f;
                float ropeLen = 240f;
                float r = 22f;

                for (int i = 0; i < 5; i++)
                {
                    float x = startX + i * (r * 2.02f);
                    AtomBody anchor = new AtomBody(x, anchorY, 6, 0, Color.Gray, true);
                    AtomBody bob = new AtomBody(i == 0 ? x - 180 : x, i == 0 ? anchorY + 150 : anchorY + ropeLen, r, 25f, Color.FromArgb(0, 210, 255), false);
                    bob.Restitution = 1.0f;
                    bodies.Add(anchor);
                    bodies.Add(bob);
                    springs.Add(new SpringJoint(anchor, bob, 45f));
                }
            }
            else if (presetName == "Plinko Pegboard")
            {
                gravity = 650f;
                globalRestitution = 0.75f;
                for (int row = 0; row < 5; row++)
                {
                    int cols = 7 - (row % 2);
                    float offsetX = (row % 2) * 45f + 160f;
                    for (int col = 0; col < cols; col++)
                    {
                        bodies.Add(new AtomBody(offsetX + col * 90f, 180f + row * 85f, 14f, 0, Color.FromArgb(100, 115, 140), true));
                    }
                }
                for (int i = 0; i < 12; i++)
                {
                    SpawnAtom(200f + i * 42f, 60f, 13f, rng.Next(-40, 40), 0);
                }
            }
            else if (presetName == "Orbital Gravity Well")
            {
                gravity = 0f;
                AtomBody sun = new AtomBody(simWidth * 0.5f, this.ClientSize.Height * 0.5f, 32f, 0, Color.FromArgb(255, 180, 40), true);
                sun.IsGravityWell = true;
                sun.WellStrength = 180000f;
                bodies.Add(sun);

                SpawnAtom(simWidth * 0.5f, this.ClientSize.Height * 0.5f - 160f, 12f, 290f, 0f);
                SpawnAtom(simWidth * 0.5f, this.ClientSize.Height * 0.5f + 240f, 16f, -240f, 0f);
            }
            else if (presetName == "Soft-Body Jelly Cube")
            {
                gravity = 600f;
                globalRestitution = 0.8f;
                AtomBody[,] grid = new AtomBody[4, 4];
                for (int gx = 0; gx < 4; gx++)
                {
                    for (int gy = 0; gy < 4; gy++)
                    {
                        AtomBody node = new AtomBody(320 + gx * 55, 140 + gy * 55, 12, 12f, Color.FromArgb(56, 239, 125), false);
                        bodies.Add(node);
                        grid[gx, gy] = node;
                    }
                }
                for (int gx = 0; gx < 4; gx++)
                {
                    for (int gy = 0; gy < 4; gy++)
                    {
                        if (gx < 3) springs.Add(new SpringJoint(grid[gx, gy], grid[gx + 1, gy], 28f));
                        if (gy < 3) springs.Add(new SpringJoint(grid[gx, gy], grid[gx, gy + 1], 28f));
                    }
                }
            }
            else if (presetName == "Zero-G Gas Chamber")
            {
                gravity = 0f;
                globalRestitution = 1.0f;
                for (int i = 0; i < 28; i++)
                {
                    SpawnAtom(rng.Next(80, (int)simWidth - 80), rng.Next(80, this.ClientSize.Height - 80), rng.Next(10, 20), rng.Next(-260, 260), rng.Next(-260, 260));
                }
            }

            if (trkGrav != null) trkGrav.Value = (int)Math.Max(trkGrav.Minimum, Math.Min(trkGrav.Maximum, gravity));
        }

        private AtomBody SpawnAtom(float x, float y, float radius, float vx, float vy)
        {
            Color[] palette = {
                Color.FromArgb(255, 95, 109),
                Color.FromArgb(255, 195, 113),
                Color.FromArgb(56, 239, 125),
                Color.FromArgb(0, 210, 255),
                Color.FromArgb(185, 130, 255)
            };
            Color c = palette[rng.Next(palette.Length)];
            float mass = radius * radius * 0.12f;
            AtomBody b = new AtomBody(x, y, radius, mass, c, false);
            b.Restitution = globalRestitution;
            b.VX = vx;
            b.VY = vy;
            bodies.Add(b);
            return b;
        }

        private void OnTick(object sender, EventArgs e)
        {
            frameCount++;
            if (!isPaused)
            {
                float timeMultiplier = isSlowMotion ? 0.3f : 1.0f;
                float dt = (0.016f * timeMultiplier) / subSteps;
                for (int step = 0; step < subSteps; step++)
                {
                    StepPhysics(dt);
                }

                if (showTrails)
                {
                    foreach (var b in bodies)
                    {
                        if (!b.IsStatic)
                        {
                            b.Trail.Enqueue(new PointF(b.X, b.Y));
                            if (b.Trail.Count > 18) b.Trail.Dequeue();
                        }
                    }
                }
            }
            this.Invalidate();
        }

        private void StepPhysics(float dt)
        {
            float width = settingsPanel.Visible ? this.ClientSize.Width - 290 : this.ClientSize.Width;
            float height = this.ClientSize.Height;

            foreach (var sp in springs)
            {
                float dx = sp.BodyB.X - sp.BodyA.X;
                float dy = sp.BodyB.Y - sp.BodyA.Y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist < 0.001f) continue;

                float diff = dist - sp.RestLength;
                float nx = dx / dist;
                float ny = dy / dist;

                float force = diff * sp.Stiffness * 15f;
                float rvx = sp.BodyB.VX - sp.BodyA.VX;
                float rvy = sp.BodyB.VY - sp.BodyA.VY;
                float damp = (rvx * nx + rvy * ny) * 1.5f;
                float totalForce = force + damp;

                if (!sp.BodyA.IsStatic)
                {
                    sp.BodyA.VX += nx * totalForce * sp.BodyA.InvMass * dt;
                    sp.BodyA.VY += ny * totalForce * sp.BodyA.InvMass * dt;
                }
                if (!sp.BodyB.IsStatic)
                {
                    sp.BodyB.VX -= nx * totalForce * sp.BodyB.InvMass * dt;
                    sp.BodyB.VY -= ny * totalForce * sp.BodyB.InvMass * dt;
                }
            }

            for (int i = 0; i < bodies.Count; i++)
            {
                AtomBody a = bodies[i];
                if (a.IsStatic && !a.IsGravityWell) continue;

                for (int j = 0; j < bodies.Count; j++)
                {
                    if (i == j) continue;
                    AtomBody target = bodies[j];
                    if (target.IsStatic) continue;

                    if (a.IsGravityWell || atomToAtomGravity)
                    {
                        float dx = a.X - target.X;
                        float dy = a.Y - target.Y;
                        float distSq = dx * dx + dy * dy;
                        if (distSq > 400f && distSq < 450000f)
                        {
                            float dist = (float)Math.Sqrt(distSq);
                            float strength = a.IsGravityWell ? a.WellStrength : (a.Mass * 80f);
                            float accel = strength / distSq;
                            target.VX += (dx / dist) * accel * dt;
                            target.VY += (dy / dist) * accel * dt;
                        }
                    }
                }
            }

            for (int i = 0; i < bodies.Count; i++)
            {
                AtomBody b = bodies[i];
                if (b.IsStatic) continue;

                b.VY += gravity * dt;
                float dragFactor = (float)Math.Pow(airDrag, dt * 60f);
                b.VX *= dragFactor;
                b.VY *= dragFactor;

                b.X += b.VX * dt;
                b.Y += b.VY * dt;

                if (b.X - b.Radius < 0)
                {
                    b.X = b.Radius;
                    b.VX = -b.VX * b.Restitution;
                }
                else if (b.X + b.Radius > width)
                {
                    b.X = width - b.Radius;
                    b.VX = -b.VX * b.Restitution;
                }

                if (b.Y - b.Radius < 0)
                {
                    b.Y = b.Radius;
                    b.VY = -b.VY * b.Restitution;
                }
                else if (b.Y + b.Radius > height)
                {
                    b.Y = height - b.Radius;
                    b.VY = -b.VY * b.Restitution;
                    b.VX *= 0.98f;
                }
            }

            for (int i = 0; i < bodies.Count; i++)
            {
                for (int j = i + 1; j < bodies.Count; j++)
                {
                    ResolveCollision(bodies[i], bodies[j]);
                }
            }
        }

        private void ResolveCollision(AtomBody a, AtomBody b)
        {
            if (a.IsStatic && b.IsStatic) return;

            float dx = b.X - a.X;
            float dy = b.Y - a.Y;
            float distSq = dx * dx + dy * dy;
            float minDist = a.Radius + b.Radius;

            if (distSq < minDist * minDist)
            {
                float dist = (float)Math.Sqrt(distSq);
                if (dist == 0f) { dist = 0.01f; dx = 0.01f; }

                float nx = dx / dist;
                float ny = dy / dist;

                float overlap = minDist - dist;
                float totalInvMass = a.InvMass + b.InvMass;
                if (totalInvMass <= 0f) return;

                float correction = (overlap / totalInvMass) * 0.85f;
                a.X -= nx * correction * a.InvMass;
                a.Y -= ny * correction * a.InvMass;
                b.X += nx * correction * b.InvMass;
                b.Y += ny * correction * b.InvMass;

                float rvx = b.VX - a.VX;
                float rvy = b.VY - a.VY;
                float velAlongNormal = rvx * nx + rvy * ny;

                if (velAlongNormal > 0) return;

                float e = Math.Min(a.Restitution, b.Restitution);
                float jImpulse = -(1f + e) * velAlongNormal;
                jImpulse /= totalInvMass;

                a.VX -= (jImpulse * nx) * a.InvMass;
                a.VY -= (jImpulse * ny) * a.InvMass;
                b.VX += (jImpulse * nx) * b.InvMass;
                b.VY += (jImpulse * ny) * b.InvMass;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float simWidth = settingsPanel.Visible ? this.ClientSize.Width - 290 : this.ClientSize.Width;

            if (showGrid)
            {
                Color gridColor = (themeBackground.R > 200) ? Color.FromArgb(215, 220, 230) : Color.FromArgb(28, 32, 42);
                using (Pen gridPen = new Pen(gridColor, 1))
                {
                    for (int x = 0; x < simWidth; x += 40) g.DrawLine(gridPen, x, 0, x, Height);
                    for (int y = 0; y < Height; y += 40) g.DrawLine(gridPen, 0, y, simWidth, y);
                }
            }

            foreach (var sp in springs)
            {
                using (Pen springPen = new Pen(Color.FromArgb(160, 180, 210), 2f))
                {
                    g.DrawLine(springPen, sp.BodyA.X, sp.BodyA.Y, sp.BodyB.X, sp.BodyB.Y);
                }
            }

            if (showTrails)
            {
                foreach (var b in bodies)
                {
                    if (b.Trail.Count > 1)
                    {
                        PointF[] pts = b.Trail.ToArray();
                        using (Pen trailPen = new Pen(Color.FromArgb(90, b.BodyColor), 3f))
                        {
                            g.DrawLines(trailPen, pts);
                        }
                    }
                }
            }

            float totalKE = 0f;
            foreach (var b in bodies)
            {
                if (!b.IsStatic)
                {
                    float speedSq = b.VX * b.VX + b.VY * b.VY;
                    totalKE += 0.5f * b.Mass * speedSq * 0.001f;
                }

                if (b.IsGravityWell)
                {
                    using (Pen aura = new Pen(Color.FromArgb(90, 255, 180, 40), 2))
                    {
                        g.DrawEllipse(aura, b.X - b.Radius * 2.2f, b.Y - b.Radius * 2.2f, b.Radius * 4.4f, b.Radius * 4.4f);
                    }
                }

                using (SolidBrush brush = new SolidBrush(b.BodyColor))
                {
                    g.FillEllipse(brush, b.X - b.Radius, b.Y - b.Radius, b.Radius * 2, b.Radius * 2);
                }

                if (b.IsStatic)
                {
                    using (Pen ring = new Pen(Color.White, 1.5f))
                    {
                        g.DrawEllipse(ring, b.X - b.Radius, b.Y - b.Radius, b.Radius * 2, b.Radius * 2);
                    }
                }

                if (showVectors && !b.IsStatic)
                {
                    using (Pen vecPen = new Pen(Color.Yellow, 1.5f))
                    {
                        g.DrawLine(vecPen, b.X, b.Y, b.X + b.VX * 0.15f, b.Y + b.VY * 0.15f);
                    }
                }
            }

            if (selectedBodyForSpring != null)
            {
                using (Pen selPen = new Pen(Color.Cyan, 2.5f))
                {
                    g.DrawEllipse(selPen, selectedBodyForSpring.X - selectedBodyForSpring.Radius - 4,
                        selectedBodyForSpring.Y - selectedBodyForSpring.Radius - 4,
                        (selectedBodyForSpring.Radius + 4) * 2, (selectedBodyForSpring.Radius + 4) * 2);
                }
            }

            if (isDragging && currentTool == ToolMode.SlingshotAtom)
            {
                using (Pen aimPen = new Pen(Color.White, 2))
                {
                    aimPen.DashStyle = DashStyle.Dash;
                    g.DrawLine(aimPen, dragStart, dragCurrent);
                }
                g.DrawEllipse(Pens.Cyan, dragStart.X - spawnRadius, dragStart.Y - spawnRadius, spawnRadius * 2, spawnRadius * 2);
            }

            using (Font titleFont = new Font("Consolas", 10.5f, FontStyle.Bold))
            using (Font subFont = new Font("Consolas", 9f))
            using (SolidBrush textBrush = new SolidBrush((themeBackground.R > 200) ? Color.FromArgb(30, 35, 45) : Color.FromArgb(230, 235, 245)))
            {
                string state = isPaused ? "[PAUSED]" : (isSlowMotion ? "[SLOW-MO]" : "[LIVE]");
                int menuHeight = mainMenu != null ? mainMenu.Height : 24;
                g.DrawString("ATOM PHYSICS v1.4 " + state, titleFont, textBrush, 12, menuHeight + 6);
                
                string hudText = "FPS: " + currentFps + " | Bodies: " + bodies.Count + " | Springs: " + springs.Count;
                if (showAdvancedInfo)
                {
                    hudText += " | Energy: " + totalKE.ToString("0.0") + " kJ | Grav: " + gravity;
                }
                if (activeSliderFocus != "None")
                {
                    hudText += " | [" + activeSliderFocus + "]";
                }
                g.DrawString(hudText, subFont, textBrush, 12, menuHeight + 25);
            }
        }

        private AtomBody GetBodyAt(float x, float y)
        {
            for (int i = bodies.Count - 1; i >= 0; i--)
            {
                float dx = bodies[i].X - x;
                float dy = bodies[i].Y - y;
                if (dx * dx + dy * dy <= (bodies[i].Radius + 6) * (bodies[i].Radius + 6))
                    return bodies[i];
            }
            return null;
        }

        private void OnCanvasMouseDown(object sender, MouseEventArgs e)
        {
            float simWidth = settingsPanel.Visible ? this.ClientSize.Width - 290 : this.ClientSize.Width;
            if (e.X > simWidth) return;

            if (e.Button == MouseButtons.Right)
            {
                bodies.Add(new AtomBody(e.X, e.Y, spawnRadius, 0, Color.FromArgb(100, 115, 140), true));
                return;
            }

            if (e.Button != MouseButtons.Left) return;

            if (currentTool == ToolMode.SlingshotAtom)
            {
                isDragging = true;
                dragStart = e.Location;
                dragCurrent = e.Location;
            }
            else if (currentTool == ToolMode.StaticPeg)
            {
                bodies.Add(new AtomBody(e.X, e.Y, spawnRadius, 0, Color.FromArgb(100, 115, 140), true));
            }
            else if (currentTool == ToolMode.GravityWell)
            {
                AtomBody well = new AtomBody(e.X, e.Y, spawnRadius * 1.5f, 0, Color.FromArgb(255, 180, 40), true);
                well.IsGravityWell = true;
                well.WellStrength = 160000f;
                bodies.Add(well);
            }
            else if (currentTool == ToolMode.SpringLink)
            {
                AtomBody clicked = GetBodyAt(e.X, e.Y);
                if (clicked != null)
                {
                    if (selectedBodyForSpring == null) selectedBodyForSpring = clicked;
                    else if (selectedBodyForSpring != clicked)
                    {
                        springs.Add(new SpringJoint(selectedBodyForSpring, clicked, 25f));
                        selectedBodyForSpring = null;
                    }
                }
            }
            else if (currentTool == ToolMode.PulseExplosion)
            {
                foreach (var b in bodies)
                {
                    if (b.IsStatic) continue;
                    float dx = b.X - e.X;
                    float dy = b.Y - e.Y;
                    float distSq = dx * dx + dy * dy;
                    if (distSq < 40000f && distSq > 1f)
                    {
                        float dist = (float)Math.Sqrt(distSq);
                        float push = (250f / dist) * 180f;
                        b.VX += (dx / dist) * push;
                        b.VY += (dy / dist) * push;
                    }
                }
            }
            else if (currentTool == ToolMode.Eraser)
            {
                AtomBody clicked = GetBodyAt(e.X, e.Y);
                if (clicked != null)
                {
                    springs.RemoveAll(sp => sp.BodyA == clicked || sp.BodyB == clicked);
                    bodies.Remove(clicked);
                }
            }
        }

        private void OnCanvasMouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging) dragCurrent = e.Location;
        }

        private void OnCanvasMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && isDragging)
            {
                isDragging = false;
                float vx = (dragStart.X - dragCurrent.X) * 4.5f;
                float vy = (dragStart.Y - dragCurrent.Y) * 4.5f;
                SpawnAtom(dragStart.X, dragStart.Y, spawnRadius, vx, vy);
            }
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.P) isPaused = !isPaused;
            else if (e.KeyCode == Keys.S) isSlowMotion = !isSlowMotion;
            else if (e.KeyCode == Keys.F) gravity = -gravity;
            else if (e.KeyCode == Keys.Tab) { ToggleSettingsPanel(); e.Handled = true; e.SuppressKeyPress = true; }
            else if (e.KeyCode == Keys.R) LoadPreset(cmbPresets.SelectedItem.ToString());
            else if (e.KeyCode == Keys.C) { bodies.Clear(); springs.Clear(); }
            else if (e.KeyCode == Keys.D1) cmbTool.SelectedIndex = 0;
            else if (e.KeyCode == Keys.D2) cmbTool.SelectedIndex = 1;
            else if (e.KeyCode == Keys.D3) cmbTool.SelectedIndex = 2;
            else if (e.KeyCode == Keys.D4) cmbTool.SelectedIndex = 3;
            else if (e.KeyCode == Keys.D5) cmbTool.SelectedIndex = 4;
            else if (e.KeyCode == Keys.D6) cmbTool.SelectedIndex = 5;
        }

        [STAThread]
        public static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string fileArg = (args != null && args.Length > 0) ? args[0] : null;
            Application.Run(new EngineWindow(fileArg));
        }
    }
}