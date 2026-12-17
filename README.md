# 🐱 Marmalade — Native Windows Desktop Cat

A lightweight, zero-dependency **orange tabby desktop companion** written in pure C# (Win32 + GDI+) that lives on your Windows 10/11 desktop, treats open windows as real rooms, chases your cursor, hops across desktop icons, and naps along your taskbar.

> **Zero bloat:** No Python, no Node.js, no Electron, no external DLLs. Compiles natively in ~2 seconds using Windows' built-in `.NET Framework 4.x` compiler into a tiny **~93 KB** standalone `DesktopCat.exe`.

---

## ⚡ Simple 1-Click Install (Windows 10 / 11)

### Option 1: Download & Double-Click (No Terminal Needed)
1. **[⬇️ Download ZIP](https://github.com/ajay46639/desktop-cat/archive/refs/heads/main.zip)** from this repository.
2. Extract the folder to a permanent location (for example, `C:\Users\<You>\Apps\desktop-cat`).
   > Keeping it in a permanent folder ensures **Start with Windows** can always find `DesktopCat.exe`.
3. Double-click **`build.bat`**.
   - Windows compiles `DesktopCat.cs` → `DesktopCat.exe` automatically.
   - Marmalade launches right away and adds a small orange cat icon to your system tray.

### Option 2: 1-Line PowerShell Install
Open **PowerShell** and run:
```powershell
$d="$env:USERPROFILE\Apps\MarmaladeDesktopCat"; mkdir $d -Force|Out-Null; irm "https://github.com/ajay46639/desktop-cat/archive/refs/heads/main.zip" -OutFile "$d\cat.zip"; Expand-Archive "$d\cat.zip" "$d" -Force; rm "$d\cat.zip"; & "$d\desktop-cat-main\build.bat"
```

### Option 3: Clone with Git
```powershell
git clone https://github.com/ajay46639/desktop-cat.git
cd desktop-cat
.\build.bat
```

---

## 🐾 What Marmalade Does

### 🏠 Desktop Home & Window "Rooms"
- **Desktop Home bias (~75–80%):** Mostly patrols, loafs, and naps along your taskbar and desktop icons, visiting open windows for short adventures.
- **Strict small-window climbing:** Only climbs onto small restored floating windows (`!IsZoomed`, within `82%` width / `85%` height, with top headroom and unoccluded edges) — never climbs onto maximized, fullscreen, or snapped full-height windows.
- **True Z-order occlusion & room ownership:**
  - Switching apps naturally occludes Marmalade behind the window on top (and passes mouse clicks cleanly through to your apps).
  - Minimizing Marmalade's active window makes it **vanish with that window** — restoring it within ~25–40s wakes Marmalade right back inside; leaving it minimized slips Marmalade quietly back to Desktop Home.
- **4-edge border entry:** Peeks and slips into windows from the **left, right, top, or bottom** edge using pixel-exact clipping against `DWMWA_EXTENDED_FRAME_BOUNDS`.

### 🐈 Real Feline Physics & Behavior
- **Zero fake levitation:** Every jump is a true 3-phase ballistic parabola (**crouch anticipation → gravity arc → landing recovery**).
- **Dedicated wall climbing:** Walks/jumps to the base of a small window's side edge, climbs paw-over-paw with grip pauses and a swaying counterbalance tail, and mantles over the top corner.
- **4 cozy sleep poses:** Curled cinnamon roll, loaf nap, chin-down flat nap, and belly stretch — with gentle breathing, occasional ear twitches, dream paw flicks, and sparse `z` bubbles.
- **Anti-repetition Utility AI:** Internal drives (*sleepiness*, *curiosity*, *playfulness*, *mischief*) + per-action cooldowns + 5-action history buffer keep behavior organic and unrepetitive.

### 🖱️ Mouse & Mischief Interactions
- **Continuous gaze & ear tracking:** Eyes, pupils, and ears smoothly follow your cursor — even while loafing or napping.
- **Cursor hunting & vertical pursuit:** Stalks, wiggles, pounces with real jumps, bats upward at a hovering cursor, and hops across visible desktop icons or climbs small windows to reach it.
- **Petting & dragging:** Hover slowly or left-click to pet for slow blinks, hearts, and purrs; drag by the scruff onto any small window ledge or the taskbar.
- **Elusive Mode (ON by default):** Dodges direct fast grab lunges or repeated grab clicks without fleeing from playful cursor movement.
- **Safe & undoable mischief:**
  - Hops across and playfully nudges real desktop icons (click **Tidy Up Nudged Icons** in the tray menu anytime to put them back).
  - Occasionally taps the bottom-right notification bell area (`Win+N` on a long cooldown when **Mischief Mode** is ON).
  - Leaves fading paw prints and claw scratches, and rarely knocks a tiny cartoon coffee mug off a small window corner!

---

## 🎛️ Controls (Right-Click Cat or System Tray Icon)

| Action / Setting | Description |
| --- | --- |
| **Call Marmalade Here** | Drops Marmalade right above your cursor |
| **Drop Fish Treat** | Drops a fish treat for Marmalade to eat |
| **Toss Yarn Ball** | Launches a bouncy yarn ball across the desktop & window roofs |
| **Laser Dot Play (12s)** | Spawns a moving red laser dot to chase and leap after |
| **Take a Nap / Zoomies!** | Immediately nap or trigger zoomies |
| **Personality Mood** | *Natural Cat (Balanced)*, *Sleepy Loaf*, or *Playful Hunter* |
| **Mischief Mode** | Toggle icon nudging, bell taps (`Win+N`), and mug knocking |
| **Elusive Mode** | Toggle dodging direct grab attempts |
| **Meow & Purr Sounds** | In-memory synthesized WAV audio (OFF by default) |
| **Pause in Fullscreen Apps** | Automatically hides & pauses during games or fullscreen video |
| **Start with Windows** | Toggle `HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run` |
| **Cat Size** | `Small (75%)` / `Medium (100%)` / `Large (130%)` |
| **Tidy Up Nudged Icons** | Restores any desktop icons Marmalade nudged |
| **Debug / Behavior Info** | Shows live room, state, energy, and AI drive values |

---

## 🗑️ Uninstall

1. Right-click the tray icon → **Exit Marmalade**.
2. Double-click **`uninstall_startup.bat`** (cleanly removes the `HKCU\...\Run` entry).
3. Delete the folder (and optionally `%APPDATA%\MarmaladeCat`).

---

## 🛠️ Tech Stack

- **Language:** Strict C# 5 (`DesktopCat.cs`, single file)
- **Compiler:** Built-in Windows `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`
- **Rendering:** Win32 `UpdateLayeredWindow` per-pixel alpha, `WS_EX_NOACTIVATE`, Per-Monitor V2 DPI awareness, Z-order `Region` occlusion clipping, and a dirty-rect FX overlay
