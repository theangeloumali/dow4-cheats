using System;
using System.Threading;

public enum WorkerState { Waiting, Scanning, Active, Error }

// Owns the game connection on a background thread: attach, scan, then apply the cheats every 250 ms.
public sealed class CheatWorker {
  const int TickMilliseconds = 250, RescanSeconds = 90, MinSecondsBetweenAutoRescans = 30;

  public readonly CheatOptions Options = new CheatOptions();
  public event Action<WorkerState, string> StateChanged;
  public event Action<string> ActivityChanged;

  volatile bool stopping, rescanRequested;
  CheatEngine engine;
  Thread thread;
  int trained, built, researched, upgraded;

  public void Start() { thread = new Thread(Run) { IsBackground = true, Name = "CheatWorker" }; thread.Start(); }
  public void RequestRescan() { rescanRequested = true; }

  // Puts every scaled stat back (damage, defense, cooldowns) before the app exits.
  public void StopAndRestore() {
    stopping = true;
    if (thread != null) thread.Join(3000);
    var current = engine;
    if (current == null) return;
    var restore = new CheatOptions();
    try { for (int pass = 0; pass < 9; pass++) current.Tick(restore); } catch { /* game already closed: nothing to restore */ }
  }

  void Report(WorkerState state, string detail) { var handler = StateChanged; if (handler != null) handler(state, detail); }

  void Run() {
    while (!stopping) {
      GameMemory memory = GameMemory.TryAttach();
      if (memory == null) { Report(WorkerState.Waiting, "Waiting for Dawn of War IV to start."); Thread.Sleep(2000); continue; }
      try { RunAttached(memory); }
      catch (Exception error) { Report(WorkerState.Error, "Lost the game data (" + error.Message + "). Retrying..."); Thread.Sleep(3000); }
      // on shutdown the connection stays open so StopAndRestore can still write
      finally { if (!stopping) { engine = null; memory.Close(); } }
    }
  }

  void RunAttached(GameMemory memory) {
    var attached = new CheatEngine(memory);
    Report(WorkerState.Scanning, "Reading game data...");
    if (!attached.Initialize()) { Report(WorkerState.Error, "Couldn't read this game version. A patch may have changed it."); Thread.Sleep(10000); return; }
    engine = attached;
    while (!stopping && memory.IsAlive) {
      double sinceScan = (DateTime.Now - attached.LastScan).TotalSeconds;
      bool newMatchLikely = attached.MatchLooksEnded && sinceScan > MinSecondsBetweenAutoRescans;
      if (rescanRequested || newMatchLikely || sinceScan > RescanSeconds) {
        rescanRequested = false;
        Report(WorkerState.Scanning, "Finding the current match...");
        attached.Rescan();
      }
      var report = attached.Tick(Options);
      if (report.HumanSlot < 0) Report(WorkerState.Waiting, "Start or load a match, then press Rescan now.");
      else Report(WorkerState.Active, string.Format("Applied to your army (slot {0}). Next rescan in {1:0} s.", report.HumanSlot, RescanSeconds - (DateTime.Now - attached.LastScan).TotalSeconds));
      trained += report.Trained; built += report.Built; researched += report.Researched; upgraded += report.Upgraded;
      var activity = ActivityChanged;
      if (activity != null) activity(string.Format("Finished instantly: {0} units · {1} buildings · {2} research · {3} upgrades", trained, built, researched, upgraded));
      Thread.Sleep(TickMilliseconds);
    }
  }
}
