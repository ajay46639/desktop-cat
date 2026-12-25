MINKY - Lightweight Custom Windows Desktop Cat (.exe)
======================================================

Zero installs, zero Python/Node/Electron bloat. Compiles natively on Windows 10/11
using the built-in .NET Framework 4.x C# compiler into a tiny ~190.5 KB DesktopCat.exe.

DOWNLOADS
---------
* v3.0.0 (Latest - AI Voice & Chat): https://github.com/ajay46639/desktop-cat/releases/tag/v3.0.0
* v2.0.0 (Stable fallback):          https://github.com/ajay46639/desktop-cat/releases/tag/v2.0.0
* v1.0.0 (Original fallback):        https://github.com/ajay46639/desktop-cat/releases/tag/v1.0.0

  - Exit any running previous version from the system tray before launching another
    version (all versions share the same single-instance mutex).
  - GitHub Releases automatically attaches Source code (zip) and Source code (tar.gz)
    for each tag.

QUICK START
-----------
1. Extract this folder somewhere permanent (e.g. C:\Users\<You>\Apps\MinkyCat).
   (Keep the folder there if you want Start with Windows to find DesktopCat.exe.)
2. Double-click  build.bat
   - Compiles DesktopCat.cs -> DesktopCat.exe in ~2 seconds.
   - Launches Minky right away and puts a tiny orange cat icon in your system tray.
3. On future restarts, Minky starts automatically with Windows (toggle anytime
   from the system tray icon -> "Start with Windows", or run uninstall_startup.bat).

WHAT MINKY DOES
---------------
* Treats Desktop Home as home (~75-80% of the time) and open windows as "rooms":
  - Walks, sits, loafs, stretches, belly-rolls, grooms, and naps across 4 cozy sleep poses
    (curled cinnamon roll, loaf nap, chin-down flat, and belly stretch) with subtle breathing,
    ear twitches, and dream paw flicks.
  - Real feline physics: true 3-phase parabolic jumps (crouch, gravity arc, landing balance),
    smooth eased turn-around pivots with cursor-crossing deadzone hysteresis, front-paw
    window/tab-bar edge hanging (HangEdge) on both small floating windows and maximized
    browser/app tab strips (with contact shadows, re-grips, pendulum swing, and jump-off/drop
    exits), the full Edge Parkour Loop (long ground run-up -> side-edge wall-kick support ->
    top/tab hang -> alternating hand-over-hand sideways shimmy across side-by-side windows ->
    drop/arc to ground), and opposite-side edge portals (slip inside a left/right screen or
    window edge and peek back out from the opposite side).
  - True per-window room ownership & Z-order occlusion: switching apps naturally occludes
    Minky behind foreground windows (with automatic click-through), while dragging, jumping,
    falling, pouncing, and cursor grabs stay clearly visible above open windows. Minimizing
    a room window makes Minky vanish with it (waking inside if restored soon, or slipping
    back to Desktop Home).
  - Enters open windows from any unoccluded edge (left, right, top, or bottom) using crisp
    border clipping, visits briefly, then slips back to Desktop Home.
* Natural formant-synthesized cat voices (in-memory 22050 Hz WAV, no external audio files):
  - Soft Meow (3 cached variants), playful Trill/Chirp, soft Purr, sleepy Sigh, and tiny
    Squeak with non-overlapping Interlocked playback and infrequent contextual triggers
    (long cooldowns; silent while asleep or paused in fullscreen). Toggle anytime via
    "Meow Voice (Natural)" in the tray menu.
* Real cat mischief & desktop icon play (safe & undoable!):
  - Treats real desktop icons as stepping-stone platforms to hop across, sit on, or bat
    (nudging gently when Mischief Mode is ON; click "Tidy Up Nudged Icons" anytime).
  - Leaves soft fading paw prints & temporary fading claw marks (occluded per room).
  - Occasionally taps the bottom-right Windows notification bell area (Win+N on a long
    cooldown when Mischief Mode is ON).
  - Rarely spawns and knocks a tiny cartoon coffee mug off a small window corner!
* Always interactive with your mouse:
  - Smooth neck-pivoted head rotation, ear swivel, and pupil tracking within cursor radius
    (anti-owl angle clamps, smooth relaxation outside radius, smart facing flip when behind).
  - Stable-cursor pounce: leave your mouse still in range (~1.8-3.6s) and Minky may
    lock on, step back if tight, butt-wiggle, sprint run-up, and launch a parabolic pounce
    (showing "?" if you move the cursor mid-air).
  - Cursor grab-and-run: stalks, runs up, leaps over desktop or any open window, carries
    your cursor for 3-5s, then brakes and releases it cleanly. Press Escape, click a mouse
    button, or pull away (>120px) to drop immediately (grabcursor=1 in settings.ini; no ClipCursor).
    Note: Windows UIPI blocks moving the cursor over elevated (Administrator) windows unless
    Minky is also run as Administrator; normal apps and the desktop work directly.
  - Hover CPU/RAM tag: hovering briefly over Minky displays a compact "CPU xx%  RAM xx%"
    pill tag above its head (sampled via lightweight Win32 GetSystemTimes +
    GlobalMemoryStatusEx; toggleable via "Show CPU/RAM Tag on Hover").
  - Minky AI Voice & Chat (v3.0.0):
    * Always-on wake word ("Minky", "Hey Minky", "Hi Minky", "Hello Minky", "Okay Minky",
      "Wake up Minky", phonetic variants) + Alt+M hotkey: offline System.Speech listener
      with auto-restart watchdog, then short WAV recording via winmm.dll (full 16kHz 16-bit
      mono PCM format with automatic default-format fallback; press Alt+M again to submit
      early; temp WAV always deleted immediately).
    * Typed chat (Ctrl+Alt+M / tray "Ask Minky..."): compact floating warm-cream box with
      Enter to send, Escape to close, Clear, Keys, and expandable detail view for longer
      answers.
    * English OneCore TTS: always speaks English using Windows OneCore (prefers Indian
      English male Microsoft Ravi if installed, else Microsoft Zira; pauses mic while
      speaking so it never re-triggers itself).
    * Local zero-quota commands (no API key needed): CPU/RAM stats, time/date, nap, zoomies,
      parkour, steal cursor, hang, portal, yarn, fish/treat, laser, tidy icons, wave/hi,
      mute/unmute, clear chat.
    * Free-tier fallback AI router: Gemini -> Groq -> OpenRouter (direct Gemini audio
      inlineData or Groq Whisper STT fallback; rolling 6-turn RAM history).

HOW TO ADD FREE API KEYS (OPTIONAL FOR GENERAL QUESTIONS)
---------------------------------------------------------
1. Get one (or all three for automatic fallback):
   - Gemini:     https://aistudio.google.com/apikey  (default: gemini-3.5-flash-lite)
   - Groq:       https://console.groq.com/keys       (default: openai/gpt-oss-20b / whisper-large-v3-turbo)
   - OpenRouter: https://openrouter.ai/keys          (default: openrouter/free)
2. Right-click Minky (or tray icon) -> "AI Settings..." (or Ctrl+Alt+M -> Keys).
3. Paste your key(s) (masked by default; editable model IDs) and click Save.
4. Keys stay strictly local in %APPDATA%\MinkyCat\settings.ini (aienabled, aivoiceinput,
   aivoiceoutput, gemini_key, gemini_model, groq_key, groq_model, groq_stt_model,
   openrouter_key, openrouter_model). Never committed to GitHub; never printed in logs.
   Free-tier APIs may log prompts - avoid entering passwords or private files.
5. Tip: enable "Debug / Behavior Info" to check live mic level [lvl=...], wake status,
   active OneCore TTS voice, and AI provider/latency. Check Windows Privacy -> Microphone
   if desktop apps are blocked from the mic. build.bat auto-references System.Speech.dll
   and System.Web.Extensions.dll.
  - Elusive Mode (ON by default): dodges direct fast grab lunges or repeated click grabs
    without running away from normal playful cursor movement.
  - Move slowly over it (or quick left-click) to pet it for slow blinks, hearts, and purrs,
    or drag it by the scruff onto any small window ledge or the taskbar.
* Extras via right-clicking the cat or the system tray icon:
  - Call Minky Here / Ask Minky... (Ctrl+Alt+M) / Say Hi (Test Wave & Bubble) / Hang on Active Window Edge / Do Edge Parkour Loop / Edge-to-Edge Portal / Steal My Cursor! / Drop Fish Treat / Toss Yarn Ball / Laser Dot Play / Nap / Zoomies
  - Personality Mood: Natural Cat (Balanced) / Sleepy Loaf / Playful Hunter
  - Toggles: Mischief Mode, Elusive Mode, Allow Cursor Grabbing, Meow Voice (Natural), Voice Wake ("Hey Minky"), Agent Voice Reply ("Hi!"), AI Settings..., Show CPU/RAM Tag on Hover,
    Pause in Fullscreen Apps, Start with Windows, Cat Size (75% / 100% / 130%),
    Tidy Up Nudged Icons, Debug / Behavior Info, Exit.

TUNING CONSTANTS IN DesktopCat.cs
---------------------------------
* Voice cooldowns & variants: CatAudio + CatForm.TrySpeak() / voiceGlobalCooldown (~120-300s)
* Head & ear tracking radius: CatForm.OnTick() (innerDead = 16px, minTrackR = 42px,
  maxTrackR = 360px, headAngleDeg clamped to -26..+22 deg, flip delay 0.55s)
* Stable-cursor pounce: CatForm.OnTick() / CanStartStableCursorPounce() / BeginStableCursorPounce()
  (stableThresholdSec = 1.8-3.6s, <= 8px jitter, 110-420px range, 35-85s cooldown)
* Hover CPU/RAM tag: CatForm.OnTick() (hoverStatsTime >= 0.22s, linger 0.22s, 1.0s poll)
  and FxOverlay.RenderIfNeeded() (Segoe UI 8pt pill font, clamped inside WorkingArea)

UNINSTALL
---------
1. Right-click the tray icon -> Exit Minky.
2. Run uninstall_startup.bat (removes HKCU\...\Run entry).
3. Delete this folder (and optionally %APPDATA%\MinkyCat).
