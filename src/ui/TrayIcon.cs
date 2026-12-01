using System;
using System.Drawing;
using System.IO;
using System.Windows;
using Forms = System.Windows.Forms;

// ZKidz tray icon: the window hides here while the cheats keep running.
public sealed class TrayIcon : IDisposable {
  readonly Forms.NotifyIcon icon;
  bool hintShown;

  public TrayIcon(Stream iconStream, Action show, Action exit) {
    var menu = new Forms.ContextMenuStrip();
    menu.Items.Add("Show DoW4 Cheats", null, (s, e) => show());
    menu.Items.Add("Exit (restores your units)", null, (s, e) => exit());
    icon = new Forms.NotifyIcon { Icon = new Icon(iconStream), Text = "DoW4 Cheats — running", ContextMenuStrip = menu, Visible = false };
    icon.MouseClick += (s, e) => { if (e.Button == Forms.MouseButtons.Left) show(); };
  }

  public void Show() {
    icon.Visible = true;
    if (hintShown) return;
    hintShown = true;
    icon.ShowBalloonTip(3000, "DoW4 Cheats is still running", "Click the tray icon to bring the window back.", Forms.ToolTipIcon.None);
  }

  public void Hide() { icon.Visible = false; }

  public void Dispose() { icon.Visible = false; icon.Dispose(); }
}
