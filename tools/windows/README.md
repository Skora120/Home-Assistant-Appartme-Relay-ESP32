# Windows tools for examining a Relay

**You don't need these to use the project.** They are for developers who want to look at a Relay with
different firmware, or check the [protocol notes](../../docs/PROTOCOL.md).

| Tool | What it does |
|---|---|
| `PairRelay` | Pairs this PC with the Relay. Windows often doesn't list the Relay in its own menu. |
| `ReadRelay` | Prints every value and label. Read-only. |
| `WatchRelay` | Prints status changes while you use the wall panel or the app. Read-only. |

None of them can switch anything.

## Build

You need Windows 10 or 11 (64-bit) with Bluetooth. There is nothing to install: the script uses the C#
compiler that comes with Windows. In this folder, run:

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

The programs end up in `bin`.

## Use

Replace `60:15:92:XX:XX:XX` with your Relay's address. If an ESP32 is already connected to the Relay, turn
off **Bluetooth link** in Home Assistant first.

Pair once. Type the code (`705227`), then give **Reset/Function** one short press:

```powershell
.\bin\PairRelay.exe 60:15:92:XX:XX:XX
```

Print everything:

```powershell
.\bin\ReadRelay.exe 60:15:92:XX:XX:XX
```

Watch for 5 minutes while you press the wall panel:

```powershell
.\bin\WatchRelay.exe 60:15:92:XX:XX:XX 300
```

Watch while you use the Appartme app. `share` disconnects between reads, so the phone can connect. Wait 20
seconds between taps, because the Relay only remembers the last command:

```powershell
.\bin\WatchRelay.exe 60:15:92:XX:XX:XX 300 share
```
