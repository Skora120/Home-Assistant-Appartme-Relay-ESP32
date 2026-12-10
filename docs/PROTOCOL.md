# Appartme Relay Bluetooth protocol

These notes come from reading one Relay over Bluetooth, pressing its wall panel and using the official
Appartme app. They are not official documentation, and other firmware versions may differ.

**Observed device:** manufacturer `S-LABS`, model number `02`, firmware revision `01 05 08`, software
revision `01 05 06`.

## Connection

- Bluetooth Low Energy, public address, advertised name `Relay`.
- The Relay is always visible, but it refuses connections from unknown devices until
  **Reset/Function** gets a short press. The window stays open for roughly a minute.
- Pairing uses a fixed 6-digit passkey. Appartme
  [publishes it](https://bazawiedzy.appartme.com/docs/jaki-jest-pin-aktywacyjny-do-urzadzen/):
  `705227` for every Relay and Sensor.
- Once paired, a device can reconnect without the button.
- Without pairing, the Relay's own characteristics return ATT error 5 (insufficient authentication).
- After pairing, the values are plain bytes. There is no extra encryption, checksum or counter.

## Characteristics

All of them share the base `xxxxxxxx-6620-443c-b587-185f80947450`. The names are the Relay's own labels
(descriptor `0x2901`).

| UUID starts with | Label | Access |
|---|---|---|
| **Service `02020000`** | | |
| `02020100` | Error status | read |
| `02020200` | Error notification | read, notify |
| **Service `02030000`** | | |
| `02030100` | **Relay status** | read |
| `02030200` | Relay status notification (a counter) | read, notify |
| `02030300` | **Relay CP** (control point, takes commands) | read, write, notify |
| `02030400` | Relay configuration | read |
| `02030500` | Relay configuration CP | write |
| **Service `02040000`** | | |
| `02040100` | Calendar lights status | read |
| `02040200` | Calendar sockets status | read |
| `02040300` | Calendar regulator status | read |
| `02040400` | Calendar valve status | read |
| `02040500` | Calendar CP | write |
| `02040600` | Calendar notification | read, notify |

There is no power or energy value. In the Appartme system, metering is done by a separate module.

## Relay status (`02030100`), 12 bytes

Temperatures are in tenths of a degree, **high byte first**: `00 EB` = 235 = 23.5 °C.

| Byte | Meaning | Confidence |
|---|---|---|
| 0 | Heating mode: `00` Comfort, `01` Eco | confirmed |
| 1–2 | Room temperature | confirmed, matches the app |
| 3–4 | Comfort temperature | confirmed |
| 5–6 | Eco temperature | confirmed |
| 7 | Lights: `01` on, `00` off | confirmed |
| 8 | Sockets: `01` on, `00` off | confirmed |
| 9 | Water: `01` open, `00` closed | confirmed against the wall panel |
| 10 | Heating demand | probable |
| 11 | Unknown, always `00` so far | – |

Example: `00 00EB 00E6 00A0 01 01 01 00 00` is Comfort mode, room 23.5 °C, Comfort 23.0 °C, Eco 16.0 °C,
lights, sockets and water on, no heating demand.

## Commands (write to `02030300`, with response)

| Bytes | Action | Source |
|---|---|---|
| `01 00` / `01 01` | Comfort mode / Eco mode | seen from the Appartme app |
| `02 hi lo` | Set the Comfort temperature | seen from the Appartme app |
| `03 hi lo` | Set the Eco temperature | seen from the Appartme app |
| `04 01` / `04 00` | Lights on / off | seen from the Appartme app |
| `05 01` / `05 00` | Sockets on / off | seen from the Appartme app |
| `06 01` / `06 00` | Water open / close | found by testing; the app offered no water switch |

Reading `02030300` returns the last command written. Only the first bytes are current: the rest are
leftovers of older, longer commands. The wall panel changes the status but not this value.

## Not explored

- Relay configuration and Relay configuration CP
- The calendar (schedule) format. Home Assistant automations do this job better.

**Don't write guessed values to these.** This device switches mains circuits and water.
