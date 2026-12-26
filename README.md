# KeyboardSound

Low-latency mechanical keyboard & mouse sound daemon/app with shared sound profiles for **Linux** (Wayland, X11, NixOS, systemd & non-systemd) and **Windows** (10/11).

## Tính năng chính / Features

- **12 keyboard sound profiles** (`hayyoth`, `rainy-75`, `lubed-tactile`, `thocky`, `topre`, `mx-blue`, `holy-panda`, `black-ink`, `marbly`, `typewriter`, `silent-boba`, `custom`).
- **7 mouse click profiles** (`default`, `gaming-omron`, `silent-soft`, `creamy-thock`, `heavy-retro`, `crystal-pop`, `custom`).
- **Low-latency 48 kHz audio engine** with Hermite pitch-shifted variants, soft limiter, and 0–200% volume control.
- **Global Mute hotkey**: `Ctrl + Shift + M`.
- **Full CLI & IPC** on both platforms (Unix domain socket on Linux, Named Pipe on Windows).
- **Audio device hot-swap & reconnect**: PulseAudio/PipeWire reconnect on Linux; COM `IMMNotificationClient` + `WM_DEVICECHANGE` + `waveOut` error recovery on Windows.
- **Custom WAV support** with auto-generated defaults and leading-silence trimming.

---

## Linux

### Dependencies

- **Ubuntu / Debian**:
  ```bash
  sudo apt install build-essential pkg-config libpulse-dev libsystemd-dev libnotify-bin xdg-utils
  ```
- **Arch Linux**:
  ```bash
  sudo pacman -S base-devel pkgconf libpulse systemd-libs libnotify xdg-utils
  ```
- **Fedora**:
  ```bash
  sudo dnf install gcc-c++ make pkgconf-pkg-config pulseaudio-libs-devel systemd-devel libnotify xdg-utils
  ```
- **Non-systemd (Alpine / Void / OpenRC)**: Only `libpulse` dev headers, `g++`, `make`, and `pkg-config` are needed when building with `ENABLE_TRAY=0`.

### Build & Install (Makefile)

```bash
# Full build (includes StatusNotifierItem system tray via sd-bus)
make -C linux
sudo make -C linux install PREFIX=/usr/local

# Headless build (no libsystemd dependency)
make -C linux ENABLE_TRAY=0
sudo make -C linux install PREFIX=/usr/local ENABLE_TRAY=0

# Uninstall
sudo make -C linux uninstall PREFIX=/usr/local
```

`make install` installs:
- Binary: `<PREFIX>/bin/keyboardsound`
- Sound assets: `<PREFIX>/share/keyboardsound/sounds/{profiles,mouse}`
- Tray SVG icons: `<PREFIX>/share/keyboardsound/icons`
- Systemd user unit: `<PREFIX>/lib/systemd/user/keyboardsound.service`
- XDG desktop entry: `<PREFIX>/share/applications/keyboardsound.desktop`

### NixOS / Nix Flakes

Supports both `x86_64-linux` and `aarch64-linux`:

```bash
nix build .#default     # Full daemon + tray
nix build .#headless    # Without libsystemd
nix run .#default -- self-test --offline
```

### Permissions (`evdev` on Wayland & X11)

Add your user to the `input` group, then **log out and log back in**:

```bash
sudo usermod -aG input "$USER"
```

### Autostart

- **systemd user service**:
  ```bash
  systemctl --user daemon-reload
  systemctl --user enable --now keyboardsound
  ```
- **XDG autostart (non-systemd DEs/WMs)**:
  ```bash
  mkdir -p ~/.config/autostart
  cp /usr/local/share/applications/keyboardsound.desktop ~/.config/autostart/
  ```

### Configuration & Custom WAVs (Linux)

- Config file: `${XDG_CONFIG_HOME:-~/.config}/keyboardsound/settings.cfg`
- Custom WAV directory: `${XDG_CONFIG_HOME:-~/.config}/keyboardsound/sounds/`

---

## Windows (10 / 11)

### Build from Source

Run `build.bat` — it automatically locates `csc.exe` (64-bit .NET Framework 4.x, 32-bit fallback, or `PATH`) and compiles `KeyboardSound.cs` with zero external SDK dependencies:

```bat
build.bat
```

> **Note:** After pulling updates to `KeyboardSound.cs`, run `build.bat` on Windows to rebuild `KeyboardSound.exe`.

### Usage & Autostart

- Launch `KeyboardSound.exe` for the WinForms control panel + system tray icon.
- Start minimized with `KeyboardSound.exe --minimized`, or enable **"Khởi động cùng Windows"** inside the UI / tray menu.
- If the executable folder is writable (portable mode), `settings.cfg` and custom WAVs stay next to `KeyboardSound.exe`.
- If installed in a read-only folder (e.g. `C:\Program Files\KeyboardSound`), config and custom WAVs automatically fall back to `%APPDATA%\KeyboardSound\`.
- When you switch default audio devices (headphones / Bluetooth / USB), output channels automatically reopen. You can also click **"Kết nối lại âm thanh"** in the tray menu or run `KeyboardSound.exe audio-reset`.
- Running `KeyboardSound.exe` a second time brings the existing window back from the system tray.

---

## CLI Reference (Linux & Windows)

Replace `keyboardsound` with `.\KeyboardSound.exe` on Windows (in PowerShell, pipe to `Out-Host` if needed for WinExe stdout).

| Command | Description |
| --- | --- |
| `status` | Show active profiles, volume, mute state, audio state, and paths |
| `monitor` | Stream live keyboard/mouse events |
| `toggle` / `mute` / `unmute` | Toggle or set global mute (`Ctrl+Shift+M`) |
| `profile [list \| <name>]` | List or switch keyboard sound profile |
| `mouse [list \| <name>]` | List or switch mouse click sound profile |
| `volume [<0-200 \| +N \| -N>]` | Get or adjust volume percentage (0–200%) |
| `set keypress <on\|off>` | Enable/disable key press sound |
| `set keyup <on\|off>` | Enable/disable key release sound |
| `set mouseclick <on\|off>` | Enable/disable mouse click sound |
| `set keyhold <off\|backspace\|all>` | Set hold repeat behavior |
| `preview [mouse]` | Play a typing + click (or mouse-only) preview |
| `reload` | Reload custom WAV files and switch to `custom` profile |
| `sounds-dir [--open]` | Ensure default custom WAVs exist and print/open directory |
| `audio-reset` | Force reopen audio output channels *(Windows)* |
| `show` | Restore window from tray *(Windows)* |
| `quit` / `stop` | Stop the running daemon/app |
| `self-test [--offline]` | Verify WAV assets and loader (`--offline` skips audio/input) |

Override paths with `--config <path>`, `--profiles-dir <path>`, `--mouse-dir <path>`, and `--sounds-dir <path>`. On Linux, also available: `--socket <path>`, `--icons-dir <path>`, `--no-tray`.
