MARMALADE - Lightweight Custom Windows Desktop Cat (.exe)
==========================================================

Zero installs, zero Python/Node/Electron bloat. Compiles natively on Windows 10/11
using the built-in .NET Framework 4.x C# compiler into a tiny ~40 KB DesktopCat.exe.

QUICK START
-----------
1. Extract this folder somewhere permanent (e.g. C:\Users\<You>\Apps\MarmaladeCat).
   (Keep the folder there if you want Start with Windows to find DesktopCat.exe.)
2. Double-click  build.bat
   - Compiles DesktopCat.cs -> DesktopCat.exe in ~2 seconds.
   - Launches Marmalade right away and puts a tiny orange cat icon in your system tray.
3. On future restarts, Marmalade starts automatically with Windows (toggle anytime
   from the system tray icon -> "Start with Windows", or run uninstall_startup.bat).

WHAT MARMALADE DOES
-------------------
* Treats Desktop Home as home (~75-80% of the time) and open windows as "rooms":
  - Walks, sits, loafs, stretches, belly-rolls, grooms, and naps across 4 cozy sleep poses
    (curled cinnamon roll, loaf nap, chin-down flat, and belly stretch) with subtle breathing,
    ear twitches, and dream paw flicks.
  - Real feline physics: true 3-phase parabolic jumps (crouch, gravity arc, landing balance)
    and dedicated vertical paw-over-paw climbing + top-corner mantle onto small restored
    floating windows (never maximized, snapped full-height, or off-screen windows).
  - True per-window room ownership & Z-order occlusion: switching apps naturally occludes
    Marmalade behind foreground windows (with automatic click-through), and minimizing a
    room window makes Marmalade vanish with it (waking inside if restored soon, or slipping
    back to Desktop Home).
  - Enters open windows from any unoccluded edge (left, right, top, or bottom) using crisp
    border clipping, visits briefly, then slips back to Desktop Home.
* Real cat mischief & desktop icon play (safe & undoable!):
  - Treats real desktop icons as stepping-stone platforms to hop across, sit on, or bat
    (nudging gently when Mischief Mode is ON; click "Tidy Up Nudged Icons" anytime).
  - Leaves soft fading paw prints & temporary fading claw marks (occluded per room).
  - Occasionally taps the bottom-right Windows notification bell area (Win+N on a long
    cooldown when Mischief Mode is ON).
  - Rarely spawns and knocks a tiny cartoon coffee mug off a small window corner!
* Always interactive with your mouse:
  - Continuous cursor awareness: eyes, pupils, and ears track your cursor smoothly!
  - Stalks, wiggles, pounces with real jumps, bats upward at hovering cursors, and hops/climbs
    upward to pursue elevated cursors.
  - Elusive Mode (ON by default): dodges direct fast grab lunges or repeated click grabs
    without running away from normal playful cursor movement.
  - Move slowly over it (or quick left-click) to pet it for slow blinks, hearts, and purrs,
    or drag it by the scruff onto any small window ledge or the taskbar.
* Extras via right-clicking the cat or the system tray icon:
  - Call Marmalade Here / Drop Fish Treat / Toss Yarn Ball / Laser Dot Play / Nap / Zoomies
  - Personality Mood: Natural Cat (Balanced) / Sleepy Loaf / Playful Hunter
  - Toggles: Mischief Mode, Elusive Mode, Meow & Purr Sounds (synthesized in RAM, OFF by
    default), Pause in Fullscreen Apps, Start with Windows, Cat Size (75% / 100% / 130%),
    Tidy Up Nudged Icons, Debug / Behavior Info, Exit.

UNINSTALL
---------
1. Right-click the tray icon -> Exit Marmalade.
2. Run uninstall_startup.bat (removes HKCU\...\Run entry).
3. Delete this folder (and optionally %APPDATA%\MarmaladeCat).
