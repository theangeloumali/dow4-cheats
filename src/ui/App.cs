using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

public static class App {
  static readonly Color Gold = Color.FromRgb(0xD5, 0xB1, 0x3A), Steel = Color.FromRgb(0x8E, 0xA9, 0xC4), Quiet = Color.FromRgb(0x95, 0xA3, 0xB3), Alert = Color.FromRgb(0xE0, 0x7A, 0x6A);
  static readonly Color OpaqueTint = Color.FromRgb(0x0C, 0x11, 0x17);

  [STAThread]
  static void Main() {
    var app = new Application { ShutdownMode = ShutdownMode.OnMainWindowClose };
    var window = LoadWindow();
    var worker = new CheatWorker();
    Wire(window, worker);
    window.SourceInitialized += (s, e) => {
      // no acrylic available: the tint goes opaque so text keeps its contrast over the game
      if (!GlassBackdrop.TryApply(window)) ((SolidColorBrush)window.FindName("Tint")).Color = OpaqueTint;
    };
    window.Loaded += (s, e) => { PlaceOnRightEdge(window); Enter(window); worker.Start(); };
    app.Run(window);
  }

  static Window LoadWindow() {
    string xaml;
    using (var stream = Resource("MainWindow.xaml")) using (var reader = new StreamReader(stream)) xaml = reader.ReadToEnd();
    // Windows "Show animations" off: switches jump instead of sliding
    if (!SystemParameters.ClientAreaAnimation) xaml = xaml.Replace("KeyTime=\"0:0:0.16\"", "KeyTime=\"0:0:0\"");
    var window = (Window)XamlReader.Parse(xaml);
    var logo = new BitmapImage();
    logo.BeginInit(); logo.StreamSource = Resource("zkidz-mark.png"); logo.CacheOption = BitmapCacheOption.OnLoad; logo.EndInit();
    ((Image)window.FindName("Logo")).Source = logo;
    window.Icon = logo;
    return window;
  }

  static Stream Resource(string name) { return Assembly.GetExecutingAssembly().GetManifestResourceStream(name); }

  static T Find<T>(Window window, string name) where T : class { return (T)window.FindName(name); }

  static void Wire(Window window, CheatWorker worker) {
    var options = worker.Options;
    Toggle(window, "InfiniteResources", v => options.InfiniteResources = v);
    Toggle(window, "NoUpkeep", v => options.NoUpkeep = v);
    Toggle(window, "NoTaxes", v => options.NoTaxes = v);
    Toggle(window, "InstantTrain", v => options.InstantTrain = v);
    Toggle(window, "InstantBuild", v => options.InstantBuild = v);
    Toggle(window, "InstantResearch", v => options.InstantResearch = v);
    Toggle(window, "InstantUpgrades", v => options.InstantUpgrades = v);
    Toggle(window, "InstantCooldowns", v => options.InstantCooldowns = v);
    Toggle(window, "InstantVeterancy", v => options.InstantVeterancy = v);
    Toggle(window, "RaisePopulationCap", v => options.RaisePopulationCap = v);
    Toggle(window, "UnlockEverything", v => options.UnlockEverything = v);
    Slide(window, "AmountSlider", "AmountValue", v => options.ResourceAmount = (float)v, v => v.ToString("N0"));
    Slide(window, "PopulationSlider", "PopulationValue", v => options.PopulationCap = (float)v, v => v.ToString("N0"));
    Slide(window, "DamageSlider", "DamageValue", v => options.DamageMultiplier = (float)v, Multiplier);
    Slide(window, "DefenseSlider", "DefenseValue", v => options.DefenseMultiplier = (float)v, Multiplier);
    Slide(window, "XpSlider", "XpValue", v => options.XpMultiplier = (float)v, Multiplier);
    Slide(window, "CaptureSlider", "CaptureValue", v => options.CaptureSpeedMultiplier = (float)v, Multiplier);
    Slide(window, "VisionSlider", "VisionValue", v => options.VisionMultiplier = (float)v, Multiplier);

    Find<Button>(window, "RescanButton").Click += (s, e) => worker.RequestRescan();
    Find<Button>(window, "CloseButton").Click += (s, e) => window.Close();
    var tray = new TrayIcon(Resource("zkidz.ico"), () => { window.Show(); window.Activate(); }, () => window.Close());
    window.IsVisibleChanged += (s, e) => { if (window.IsVisible) tray.Hide(); };
    Find<Button>(window, "MinimizeButton").Click += (s, e) => { window.Hide(); tray.Show(); };
    window.Closing += (s, e) => { worker.StopAndRestore(); tray.Dispose(); };
    Find<Grid>(window, "Header").MouseLeftButtonDown += (s, e) => window.DragMove();

    var dot = Find<Ellipse>(window, "StatusDot");
    var status = Find<TextBlock>(window, "StatusText");
    var detail = Find<TextBlock>(window, "StatusDetail");
    var activity = Find<TextBlock>(window, "Activity");
    worker.StateChanged += (state, text) => window.Dispatcher.BeginInvoke((Action)(() => {
      // gold lands once: only the "active" dot uses it
      dot.Fill = new SolidColorBrush(state == WorkerState.Active ? Gold : state == WorkerState.Scanning ? Steel : state == WorkerState.Error ? Alert : Quiet);
      status.Text = state == WorkerState.Active ? "Active" : state == WorkerState.Scanning ? "Scanning" : state == WorkerState.Error ? "Problem" : "Waiting";
      detail.Text = text;
    }));
    worker.ActivityChanged += text => window.Dispatcher.BeginInvoke((Action)(() => activity.Text = text));
  }

  static string Multiplier(double value) { return value == 1 ? "off" : value.ToString("0.##") + "×"; }

  static void Toggle(Window window, string name, Action<bool> apply) {
    var box = Find<CheckBox>(window, name);
    apply(box.IsChecked == true);
    box.Checked += (s, e) => apply(true);
    box.Unchecked += (s, e) => apply(false);
  }

  static void Slide(Window window, string sliderName, string readoutName, Action<double> apply, Func<double, string> format) {
    var slider = Find<Slider>(window, sliderName);
    var readout = Find<TextBlock>(window, readoutName);
    Action update = () => { apply(slider.Value); readout.Text = format(slider.Value); };
    update();
    slider.ValueChanged += (s, e) => update();
  }

  // top-right under the game's settings gear: clear of the resource HUD (top-left) and the unit panel (bottom-right)
  const double GearClearance = 72;
  static void PlaceOnRightEdge(Window window) {
    var area = SystemParameters.WorkArea;
    window.MaxHeight = area.Height - GearClearance - 16;
    window.Left = area.Right - window.ActualWidth - 16;
    window.Top = area.Top + GearClearance;
  }

  // ZKidz "arrive" curve (0.16, 1, 0.3, 1), 320 ms; skipped when Windows animations are off
  static void Enter(Window window) {
    if (!SystemParameters.ClientAreaAnimation) return;
    var arrive = new KeySpline(0.16, 1, 0.3, 1);
    var glass = Find<FrameworkElement>(window, "Glass");
    var shift = new TranslateTransform(0, 10);
    glass.RenderTransform = shift;
    var fade = new DoubleAnimationUsingKeyFrames();
    fade.KeyFrames.Add(new SplineDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
    fade.KeyFrames.Add(new SplineDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(320)), arrive));
    var rise = new DoubleAnimationUsingKeyFrames();
    rise.KeyFrames.Add(new SplineDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(320)), arrive));
    glass.BeginAnimation(UIElement.OpacityProperty, fade);
    shift.BeginAnimation(TranslateTransform.YProperty, rise);
  }
}
