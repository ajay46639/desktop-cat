# 🐱 Minky — Native Windows Desktop Cat

A lightweight, zero-dependency **orange tabby desktop companion** written in pure C# (Win32 + GDI+) that lives on your Windows 10/11 desktop, treats open windows as real rooms, chases your cursor, hops across desktop icons, and naps along your taskbar.

> **Zero bloat:** No Python, no Node.js, no Electron, no external DLLs. Compiles natively in ~2 seconds using Windows' built-in `.NET Framework 4.x` compiler into a tiny **~190.5 KB** standalone `DesktopCat.exe`.

---

## Downloads

| Version | Status | Download |
| :--- | :--- | :--- |
| **v3.0.0** | Latest (AI Voice & Chat) | [Download v3.0.0](https://github.com/ajay46639/desktop-cat/releases/tag/v3.0.0) |
| **v2.0.0** | Stable fallback | [Download v2.0.0](https://github.com/ajay46639/desktop-cat/releases/tag/v2.0.0) |
| **v1.0.0** | Original fallback | [Download v1.0.0](https://github.com/ajay46639/desktop-cat/releases/tag/v1.0.0) |

> - Exit any running previous version from the system tray before launching another version (all versions share the same single-instance mutex).
> - GitHub Releases automatically attaches `Source code (zip)` and `Source code (tar.gz)` for each tag.

---

## ⚡ Simple 1-Click Install (Windows 10 / 11)

### Option 1: Download & Double-Click (No Terminal Needed)
1. **[⬇️ Download ZIP](https://github.com/ajay46639/desktop-cat/archive/refs/heads/main.zip)** from this repository.
2. Extract the folder to a permanent location (for example, `C:\Users\<You>\Apps\desktop-cat`).
   > Keeping it in a permanent folder ensures **Start with Windows** can always find `DesktopCat.exe`.
3. Double-click **`build.bat`**.
   - Windows compiles `DesktopCat.cs` → `DesktopCat.exe` automatically.
   - Minky launches right away and adds a small orange cat icon to your system tray.

### Option 2: 1-Line PowerShell Install
Open **PowerShell** and run:
```powershell
$d="$env:USERPROFILE\Apps\MinkyDesktopCat"; mkdir $d -Force|Out-Null; irm "https://github.com/ajay46639/desktop-cat/archive/refs/heads/main.zip" -OutFile "$d\cat.zip"; Expand-Archive "$d\cat.zip" "$d" -Force; rm "$d\cat.zip"; & "$d\desktop-cat-main\build.bat"
```

### Option 3: Clone with Git
```powershell
git clone https://github.com/ajay46639/desktop-cat.git
cd desktop-cat
.\build.bat
```

---

## 🐾 What Minky Does

### 🏠 Desktop Home & Window "Rooms"
- **Desktop Home bias (~75–80%):** Mostly patrols, loafs, and naps along your taskbar and desktop icons, visiting open windows for short adventures.
- **Strict small-window climbing:** Only climbs onto small restored floating windows (`!IsZoomed`, within `82%` width / `85%` height, with top headroom and unoccluded edges) — never climbs onto maximized, fullscreen, or snapped full-height windows.
- **True Z-order occlusion & room ownership:**
  - Switching apps naturally occludes Minky behind the window on top (and passes mouse clicks cleanly through to your apps), while **dragging, jumping, falling, pouncing, and cursor grabs stay clearly visible above open windows**.
  - Minimizing Minky's active window makes it **vanish with that window** — restoring it within ~25–40s wakes Minky right back inside; leaving it minimized slips Minky quietly back to Desktop Home.
- **4-edge border entry:** Peeks and slips into windows from the **left, right, top, or bottom** edge using pixel-exact clipping against `DWMWA_EXTENDED_FRAME_BOUNDS`.

### 🐈 Real Feline Physics & Behavior
- **Zero fake levitation:** Every jump is a true 3-phase ballistic parabola (**crouch anticipation → gravity arc → landing recovery**).
- **Top-edge & tab-bar hanging + parkour traverse loop:** Walks back for a long ground runway, crouches, sprints into a side-edge wall-kick support brace (`ParkourTraverse`), pushes up onto the top/tab bar lip, hangs with both front paws (`HangEdge`), contact shadows, subtle re-grips & pendulum swing, shimmies hand-over-hand sideways (even across side-by-side windows), then drops or arcs safely back to the ground.
- **Opposite-side edge portals:** Slips smoothly into a left/right screen or window edge using pixel-exact clipping, pauses briefly out of sight, then peeks and emerges from the **opposite** side edge.
- **Smooth natural turning:** Eased pivot turns with velocity braking and cursor-crossing deadzone hysteresis prevent instant mirror flips or ping-ponging.
- **Natural formant cat voices:** In-memory 22050 Hz PCM formant synthesis (soft meows, trills, purrs, sleepy sighs, squeaks) with non-overlapping playback and long contextual cooldowns.
- **4 cozy sleep poses:** Curled cinnamon roll, loaf nap, chin-down flat nap, and belly stretch — with gentle breathing, occasional ear twitches, dream paw flicks, and sparse `z` bubbles.
- **Anti-repetition Utility AI:** Internal drives (*sleepiness*, *curiosity*, *playfulness*, *mischief*) + per-action cooldowns + 5-action history buffer keep behavior organic and unrepetitive.

### 🖱️ Mouse & Mischief Interactions
- **Radius neck-pivoted head & ear tracking:** Head rotates smoothly around the neck joint (`-26°..+22°`), ears swivel, and pupils track your cursor within `42–360px` (turning around smoothly if your cursor stays behind it).
- **Stable-cursor run-up pounce:** Leave your mouse still in range (`1.8–3.6s`) and Minky locks on, butt-wiggles, sprints a short run-up, and launches a parabolic jump pounce (looking around with `?` if you move away mid-air!).
- **Playful cursor grab-and-run:** Occasionally stalks, runs up, leaps over any desktop area or open window, carries your cursor in its paws for `3–5s` (even descending from high windows to sprint across the taskbar), then brakes smoothly and drops it cleanly. Press `Escape`, click a mouse button, or pull your cursor away hard (`>120px`) to release immediately (`grabcursor=1` in `settings.ini`; zero `ClipCursor`). Note: Windows UIPI blocks moving the cursor over elevated **(Administrator)** windows unless Minky is also run as Administrator; normal apps and the desktop work directly.
- **Hover CPU & RAM tag:** Hovering briefly over Minky displays a compact `CPU xx%  RAM xx%` pill tag above its head (lightweight Win32 `GetSystemTimes` + `GlobalMemoryStatusEx`, zero `PerformanceCounter` overhead).
- **Minky AI Voice & Chat (`v3.0.0`):**
  - **Always-on voice wake (`"Minky"` / `"Hey Minky"` / `Alt+M`):** Offline `System.Speech` listener stays continuously active with auto-restart watchdog and phonetic variants (`"Minky"`, `"Minki"`, `"Minkey"`, `"Hey Minky"`, `"Hi Minky"`, `"Hello Minky"`, `"Okay Minky"`, `"Wake up Minky"`). Captures a short WAV clip via `winmm.dll` (16 kHz 16-bit mono PCM with automatic fallback format, press `Alt+M` again to send early, temp WAV deleted immediately).
  - **Floating typed chat (`Ctrl+Alt+M` / `Ask Minky…`):** Compact warm-cream chat box (`Enter` to send, `Escape` to close, `Clear`, `Keys`, plus an expandable detail box for longer explanations).
  - **English OneCore TTS:** Always replies in English using Windows OneCore (`Microsoft Ravi` Indian English male if installed, else `Microsoft Zira` — no registry hacks, no extra DLLs), automatically pausing the mic while speaking so Minky never triggers itself.
  - **Zero-quota local commands:** Instant offline responses for CPU/RAM, time/date, `nap`, `zoomies`, `parkour`, `steal cursor`, `hang`, `portal`, `yarn`, `fish`/`treat`, `laser`, `tidy icons`, `wave`/`hi`, `mute`/`unmute`, and `clear chat`.
  - **Free-tier fallback AI router:** Automatically tries **Gemini → Groq → OpenRouter** (skipping blank keys, retrying on HTTP `429`/5xx/timeouts; sends voice clips directly to Gemini audio or falls back to Groq Whisper STT). Keeps up to 6 turns in RAM only.
- **Petting & dragging:** Hover slowly or left-click to pet for slow blinks, hearts, and purrs; drag by the scruff onto any small window ledge or the taskbar.
- **Elusive Mode (ON by default):** Dodges direct fast grab lunges or repeated grab clicks without fleeing from playful cursor movement.
- **Safe & undoable mischief:**
  - Hops across and playfully nudges real desktop icons (click **Tidy Up Nudged Icons** in the tray menu anytime to put them back).
  - Occasionally taps the bottom-right notification bell area (`Win+N` on a long cooldown when **Mischief Mode** is ON).
  - Leaves fading paw prints and claw scratches, and rarely knocks a tiny cartoon coffee mug off a small window corner!

---

## 🤖 How to Use Minky AI & Add Free API Keys

Minky's **local commands** work right away with **no API key at all**. To answer general questions by voice or chat, add **one or more free API keys** (adding multiple gives automatic fallback if one hits a rate limit).

### Step 1: Get a Free API Key (Pick Any One — or All Three)
1. **Google Gemini (Recommended — handles text + voice directly):**
   - Sign in at https://aistudio.google.com/apikey → click **Create API key** → copy the key.
   - Default model: `gemini-3.5-flash-lite`
2. **Groq (Fast fallback + Whisper speech-to-text):**
   - Sign in at https://console.groq.com/keys → click **Create API Key** → copy the key.
   - Default models: `openai/gpt-oss-20b` (chat), `whisper-large-v3-turbo` (voice STT)
3. **OpenRouter (Extra free fallback):**
   - Sign in at https://openrouter.ai/keys → click **Create Key** → copy the key.
   - Default model: `openrouter/free`

> Provider dashboards occasionally update free model names — every model ID is editable right inside **`AI Settings…`** without recompiling.

### Step 2: Add Your Key(s) in Minky
1. Right-click Minky (or the system tray icon) → **`AI Settings…`** (or press **`Ctrl+Alt+M`** and click **Keys**).
2. Paste your key(s) into **Gemini API Key**, **Groq API Key**, and/or **OpenRouter API Key** (masked by default; check **Show keys** to double-check).
3. Make sure **Enable Minky AI**, **Voice Questions after "Hey Minky" / Alt+M**, and **Speak AI Replies** are checked as desired.
4. Click **Save**.

> **Privacy & Security:** Keys are stored strictly on your PC inside `%APPDATA%\MinkyCat\settings.ini` (never committed to GitHub, never printed in logs/bubbles). Free-tier APIs may log prompts — avoid sharing passwords or sensitive private files.

### Step 3: Talk or Type to Minky
- **By Voice:** Say **`"Hey Minky"`** or **`"Minky"`** (or press **`Alt+M`**). Wait for the **`Listening…`** bubble, ask your question clearly in English, and Minky will think, reply in a warm-cream speech bubble, and speak back using **Windows OneCore** (`Microsoft Ravi` if installed, else `Microsoft Zira`). Press **`Alt+M`** again right after speaking to send the clip immediately.
- **By Typing:** Press **`Ctrl+Alt+M`** (or tray → **`Ask Minky…`**), type your question, and press **`Enter`**. Longer explanations (e.g., `"explain how DNS works"`) automatically open an expandable scrollable detail box. Press **`Escape`** to close and stop speech.
- **Troubleshooting:**
  - *Wake word not reacting?* Enable **Debug / Behavior Info** in the tray menu and confirm `Voice: Listening (en-US) [lvl=...]` shows `[lvl=...]` rising when you speak. Check **Windows Settings → Privacy & security → Microphone** if desktop apps are blocked.
  - *Want Indian English male voice (`Ravi`)?* Open **Windows Settings → Time & language → Speech → Manage voices → Add voices → English (India)** and restart Minky — it switches automatically.

### Zero-Quota Local Commands (No API Needed)
| Say or Type | What Minky Does |
| :--- | :--- |
| `"what's my cpu"` / `"ram"` / `"usage"` | Reads live CPU & RAM % |
| `"what time is it"` / `"date"` | Reads current clock time or date |
| `"take a nap"` / `"sleep"` | Lies down for a nap |
| `"zoomies"` / `"run fast"` | Triggers zoomies |
| `"parkour"` | Runs the 6-phase edge parkour loop |
| `"steal cursor"` / `"grab cursor"` | Runs the cursor grab-and-run sequence |
| `"hang"` / `"tab edge"` | Hangs on the active window / tab bar edge |
| `"portal"` | Slips into one side edge and emerges opposite |
| `"yarn"` / `"fish"` / `"treat"` / `"laser"` | Starts yarn ball, fish treat, or laser play |
| `"tidy icons"` / `"reset icons"` | Restores nudged desktop icons |
| `"hi"` / `"hello"` / `"wave"` | Waves front paw (`WaveHi`) |
| `"mute"` / `"unmute"` / `"clear chat"` | Stops/resumes TTS or clears rolling chat memory |

---

## 🎛️ Controls (Right-Click Cat or System Tray Icon)

| Action / Setting | Description |
| --- | --- |
| **Call Minky Here** | Drops Minky right above your cursor |
| **Ask Minky…** | Opens the floating typed chat box (`Ctrl+Alt+M`) with expandable detail view |
| **Say Hi (Test Wave & Bubble)** | Triggers the `WaveHi` paw-wave animation, speech bubble preview, and optional `"Hi!"` voice reply |
| **Hang on Active Window Edge** | Hangs Minky by its front paws from the active/nearest window top lip or browser tab bar |
| **Do Edge Parkour Loop** | Runs the full runway → wall-kick brace → top/tab hang → sideways shimmy → drop sequence |
| **Edge-to-Edge Portal** | Slips inside the nearer side edge and peeks back out from the opposite side |
| **Steal My Cursor!** | Triggers an on-demand cursor grab-and-run sequence (`Escape` or pull away to drop) |
| **Drop Fish Treat** | Drops a fish treat for Minky to eat |
| **Toss Yarn Ball** | Launches a bouncy yarn ball across the desktop & window roofs |
| **Laser Dot Play (12s)** | Spawns a moving red laser dot to chase and leap after |
| **Take a Nap / Zoomies!** | Immediately nap or trigger zoomies |
| **Personality Mood** | *Natural Cat (Balanced)*, *Sleepy Loaf*, or *Playful Hunter* |
| **Mischief Mode** | Toggle icon nudging, bell taps (`Win+N`), and mug knocking |
| **Elusive Mode** | Toggle dodging direct grab attempts |
| **Allow Cursor Grabbing** | Toggle cursor grab-and-run (`grabcursor=1` in `%APPDATA%\MinkyCat\settings.ini`) |
| **Meow Voice (Natural)** | In-memory 22050 Hz formant-synthesized cat voices (ON by default, infrequent) |
| **Voice Wake ("Hey Minky")** | Toggle offline wake-word listener (`voicewake=1` in `%APPDATA%\MinkyCat\settings.ini`) |
| **Agent Voice Reply ("Hi!")** | Toggle local TTS `"Hi!"` reply (`voicereply=1` in `%APPDATA%\MinkyCat\settings.ini`) |
| **AI Settings…** | Configure masked Gemini / Groq / OpenRouter keys, editable model IDs, and AI toggles (`settings.ini`) |
| **Show CPU/RAM Tag on Hover** | Toggle compact `CPU xx%  RAM xx%` hover pill tag (ON by default) |
| **Pause in Fullscreen Apps** | Automatically hides & pauses during games or fullscreen video |
| **Start with Windows** | Toggle `HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run` |
| **Cat Size** | `Small (75%)` / `Medium (100%)` / `Large (130%)` |
| **Tidy Up Nudged Icons** | Restores any desktop icons Minky nudged |
| **Debug / Behavior Info** | Shows live room, state, energy, and AI drive values |

---

## 🗑️ Uninstall

1. Right-click the tray icon → **Exit Minky**.
2. Double-click **`uninstall_startup.bat`** (cleanly removes the `HKCU\...\Run` entry).
3. Delete the folder (and optionally `%APPDATA%\MinkyCat`).

---

## 🛠️ Tech Stack

- **Language:** Strict C# 5 (`DesktopCat.cs`, single file)
- **Compiler:** Built-in Windows `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe` (automatically references built-in `System.Speech.dll` and `System.Web.Extensions.dll`)
- **Rendering:** Win32 `UpdateLayeredWindow` per-pixel alpha, `WS_EX_NOACTIVATE`, Per-Monitor V2 DPI awareness, Z-order `Region` occlusion clipping, and a dirty-rect FX overlay
