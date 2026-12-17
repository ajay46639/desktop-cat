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
* Treats your PC as home and open non-maximized windows as "rooms":
  - Walks, sits, loafs, stretches, grooms, and naps curled up on the taskbar or window tops.
  - Climbs vertically up/down left and right window edges.
  - Rides along if you drag a window; gets startled and lands on its feet if you shake
    or close the window!
  - Walks THROUGH window borders and screen edges (visually clipped behind the edge),
    hides briefly inside, then peeks out from a different window or edge.
* Real cat mischief (safe & undoable!):
  - Scratches window/screen edges, leaving temporary fading claw marks.
  - Leaves soft fading paw prints while trotting/running.
  - Walks to the bottom-right Windows 11 notification bell area and boops it
    (triggers Win+N occasionally when Mischief Mode is ON, with a long cooldown).
  - Spawns and slowly knocks a tiny cartoon coffee mug off window corners!
  - Walks over to real desktop icons and bats them playfully (gently nudges them when
    Mischief Mode is ON; click "Tidy Up Nudged Icons" in the tray menu anytime to put
    them right back! Note: if Windows "Auto arrange icons" is ON, Windows snaps them back).
* Always interactive with your mouse:
  - Elusive Mode (ON by default): fast mouse sweeps startle it into darting away or
    diving into another window room so it is hard to catch!
  - Move your mouse slowly over it (or quick left-click) to pet it for hearts & purrs.
  - Grab & drag it by the scruff, then drop it onto any open window or the taskbar.
  - Periodic playful cursor stalking/wiggling/chasing.
* Extras via right-clicking the cat or the system tray icon:
  - Call Marmalade Here / Drop Fish Treat / Toss Yarn Ball / Laser Dot Play / Nap / Zoomies
  - Toggles: Mischief Mode, Elusive Mode, Meow & Purr Sounds (synthesized in RAM, OFF by
    default), Pause in Fullscreen Apps, Start with Windows, Cat Size (75% / 100% / 130%),
    Tidy Up Nudged Icons, Exit.

UNINSTALL
---------
1. Right-click the tray icon -> Exit Marmalade.
2. Run uninstall_startup.bat (removes HKCU\...\Run entry).
3. Delete this folder (and optionally %APPDATA%\MarmaladeCat).
