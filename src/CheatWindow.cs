using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

// One window: tick what you want, it applies every 250 ms to your army while the game runs.
public sealed class CheatWindow : Form {
  const int RescanSeconds = 90;
  readonly CheatOptions options = new CheatOptions();
  readonly Label status = new Label { AutoSize = false, Height = 54, Dock = DockStyle.Top, Padding = new Padding(8), Font = new Font("Segoe UI", 9) };
  readonly Label activity = new Label { AutoSize = false, Height = 40, Dock = DockStyle.Bottom, Padding = new Padding(8), ForeColor = Color.DimGray };
  volatile bool closing, rescanRequested;

  CheatWindow() {
    Text = "DoW4 Cheats";
    AutoScaleMode = AutoScaleMode.Dpi; Font = new Font("Segoe UI", 10);
    Width = 380; Height = 470; FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; TopMost = true;
    // right edge, vertically centred: clear of the resource HUD (top-left) and build menu (bottom-right)
    StartPosition = FormStartPosition.Manual;
    var screen = Screen.PrimaryScreen.WorkingArea;
    Location = new Point(screen.Right - Width - 16, screen.Top + (screen.Height - Height) / 3);
    var list = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(10, 4, 10, 4) };
    list.Controls.Add(Toggle("Infinite Requisition && Power", true, v => options.InfiniteResources = v));
    var amount = new NumericUpDown { Minimum = 1000, Maximum = 1000000, Increment = 10000, Value = 50000, Width = 120, Margin = new Padding(24, 0, 0, 6) };
    amount.ValueChanged += (s, e) => options.ResourceAmount = (float)amount.Value;
    list.Controls.Add(amount);
    list.Controls.Add(Toggle("Instant unit training", true, v => options.InstantTrain = v));
    list.Controls.Add(Toggle("Instant building construction", true, v => options.InstantBuild = v));
    list.Controls.Add(Toggle("Instant research", true, v => options.InstantResearch = v));
    list.Controls.Add(Toggle("Instant upgrades / wargear", true, v => options.InstantUpgrades = v));
    list.Controls.Add(Toggle("No unit upkeep", true, v => options.NoUpkeep = v));
    list.Controls.Add(Toggle("No resource taxes", true, v => options.NoTaxes = v));
    list.Controls.Add(Toggle("Unlock all units, buildings && research (experimental)", false, v => options.UnlockEverything = v));
    var rescan = new Button { Text = "Rescan now (new match)", Width = 200, Margin = new Padding(0, 10, 0, 0) };
    rescan.Click += (s, e) => rescanRequested = true;
    list.Controls.Add(rescan);
    Controls.Add(list); Controls.Add(activity); Controls.Add(status);
    FormClosing += (s, e) => closing = true;
    new Thread(Run) { IsBackground = true }.Start();
  }

  CheckBox Toggle(string text, bool initial, Action<bool> apply) {
    var box = new CheckBox { Text = text, Checked = initial, AutoSize = true, Margin = new Padding(0, 4, 0, 4) };
    apply(initial);
    box.CheckedChanged += (s, e) => apply(box.Checked);
    return box;
  }

  void Show(Label label, string text) { if (!closing && IsHandleCreated) BeginInvoke((Action)(() => label.Text = text)); }

  void Run() {
    while (!closing) {
      GameMemory memory = GameMemory.TryAttach();
      if (memory == null) { Show(status, "Waiting for Dawn of War IV to start..."); Thread.Sleep(2000); continue; }
      try { RunAttached(memory); }
      catch (Exception error) { Show(status, "Error: " + error.Message + "\nRetrying..."); Thread.Sleep(3000); }
      finally { memory.Close(); }
    }
  }

  void RunAttached(GameMemory memory) {
    var engine = new CheatEngine(memory);
    Show(status, "Game found. Reading game data (first time ~30 s)...");
    if (!engine.Initialize()) { Show(status, "Couldn't read the game data (game updated?)."); Thread.Sleep(10000); return; }
    int trained = 0, built = 0, researched = 0, upgraded = 0;
    while (!closing && memory.IsAlive) {
      if (rescanRequested || (DateTime.Now - engine.LastScan).TotalSeconds > RescanSeconds) {
        rescanRequested = false;
        Show(status, "Scanning for the current match...");
        engine.Rescan();
      }
      var report = engine.Tick(options);
      trained += report.Trained; built += report.Built; researched += report.Researched; upgraded += report.Upgraded;
      Show(status, report.HumanSlot < 0
        ? "Attached. Start or load a match (then press Rescan)."
        : string.Format("Active on your army (slot {0}).\nNext rescan in {1:0} s.", report.HumanSlot, RescanSeconds - (DateTime.Now - engine.LastScan).TotalSeconds));
      Show(activity, string.Format("Finished instantly: {0} units, {1} buildings, {2} research, {3} upgrades", trained, built, researched, upgraded));
      Thread.Sleep(250);
    }
  }

  [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

  [STAThread]
  static void Main() {
    SetProcessDPIAware();
    Application.EnableVisualStyles();
    Application.Run(new CheatWindow());
  }
}
