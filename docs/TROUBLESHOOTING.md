# Troubleshooting

Find what you see, then try the fixes in order.

- [Validate shows an error](#validate-shows-an-error)
- [The computer doesn't see the ESP32](#the-computer-doesnt-see-the-esp32)
- [Installed, but the ESP32 stays offline](#installed-but-the-esp32-stays-offline)
- [The ESP32 is online, but "Relay connected" is off](#the-esp32-is-online-but-relay-connected-is-off)
- [The Relay's light blinks yellow](#the-relays-light-blinks-yellow)
- [It connects and disconnects all the time](#it-connects-and-disconnects-all-the-time)
- [The Appartme app can't connect any more](#the-appartme-app-cant-connect-any-more)
- [The water doesn't stop](#the-water-doesnt-stop)
- [I turned the sockets off and now nothing works](#i-turned-the-sockets-off-and-now-nothing-works)
- [Asking for help](#asking-for-help)

## Validate shows an error

| The message mentions | Fix |
|---|---|
| `MAC Address must consist of 6 : (colon) separated parts` | Put your Relay's address in the `relay_mac` line ([step 2](../README.md#step-2-find-your-relays-bluetooth-address)). It needs six pairs separated by colons. |
| `Secret 'wifi_ssid' not defined` | Your Wi-Fi details weren't saved. In the `wifi:` section, replace `!secret wifi_ssid` with `"YourWiFiName"` and `!secret wifi_password` with `"YourPassword"`, including the quotes. |
| `'esphome' section missing from configuration` | The part created by Device Builder was overwritten. Delete the device, create it again, and paste **below** what's there. |
| `Duplicate key`, for example `"substitutions"` or `"sensor"` | That section exists twice. If you pasted the file twice, delete one copy. If the section was already there, merge the two under one heading. |
| `ESP32S2 does not support Bluetooth` | This board can't work here. If your chip is a different one, correct the `esp32:` section ([step 4](../README.md#step-4-create-the-device)). |
| Indentation, mapping or a tab character | The spaces at the start of the lines were changed. Delete the pasted part and paste it again. On GitHub, use the **Copy raw file** button. |

## The computer doesn't see the ESP32

1. Try **another USB cable**. Many only charge and carry no data.
2. Use **Chrome or Edge**. Other browsers may not have the USB access this needs.
3. Close other programs or browser tabs that might be using the board.
4. Install the driver for the USB chip on the board, usually **CP210x** or **CH340**. ESPHome has
   [links to them](https://esphome.io/guides/physical_device_connection/).

## Installed, but the ESP32 stays offline

**Most likely: the firmware was built for a different chip.** Everything seems to install, but the board
can't start.

1. Open the configuration and look at the `esp32:` section. For an ESP32-DevKitC or any `ESP32-WROOM-32`
   board it must say `board: esp32dev`, **not** `variant: esp32c3`.
2. If you change it, click **Save**, then **Clean build files** in the **⋮** menu.
3. Build and download again. Delete the old file first, so you don't install it by mistake.

To see whether this is the problem, connect the ESP32 by USB and open its logs at
[web.esphome.io](https://web.esphome.io). `invalid header`, repeated over and over, means it has the wrong
firmware. The board isn't damaged.

**If the log looks normal but there's no Wi-Fi:**
- Check the Wi-Fi name and password, including capital letters.
- Make sure it's a **2.4 GHz** network.
- Move the ESP32 closer to the router.

## The ESP32 is online, but "Relay connected" is off

Open **Logs** in Device Builder and compare:

| In the log | Meaning | Fix |
|---|---|---|
| No `Found device` line | It can't see the Relay | Check the address. Move the ESP32 closer to the panel. |
| `Found device`, then `Connection open error, status=133`, repeating | The Relay refuses it, because it isn't paired | Give **Reset/Function** one **short** press, with your phone's Bluetooth off ([step 6](../README.md#step-6-pair-it-with-the-relay)). |
| `auth fail` | Pairing was rejected | Check that `relay_pin` is `705227`, then do step 6 again. |
| `auth success` | Pairing works | Wait 10 seconds. One `Error reading char ... status=5` just before it is normal. |

Also check that **Bluetooth link** is turned on in Home Assistant.

## The Relay's light blinks yellow

The button was held too long, and the Relay is in firmware update mode. **Don't press anything and don't
cut the power.** Appartme's manual says to wait about 5 minutes until the blinking stops. Then try again
with a short press.

## It connects and disconnects all the time

The signal is probably too weak. Metal panel doors block a lot of it.

- Move the ESP32 closer to the panel. A few metres can make a big difference.
- Keep it away from metal, the router and USB 3 devices.
- In the log, look for `RSSI`. Around -72 worked well in testing. Below about -85, expect problems.

## The Appartme app can't connect any more

1. Turn off **Bluetooth link** in Home Assistant, wait 10 seconds, and try the app again.
2. If that helps, the Relay is simply busy with the ESP32. Turn the link back on when you're done.
3. If it doesn't help, the Relay may have forgotten your phone. Add the Relay again in the app: choose
   **Relay**, **add by Bluetooth**, give **Reset/Function** a short press, and enter `705227`.
4. Turn **Bluetooth link** on again and check that the ESP32 still connects.

## The water doesn't stop

See [Water: read this first](../README.md#water-read-this-first). Some Appartme versions can't control
water, and this project can't change that. If yours should be able to, contact Appartme or the developer
of your building.

## I turned the sockets off and now nothing works

The ESP32, the router or the Home Assistant machine is on the circuit you switched off. Turn the sockets
back on at the **wall panel**, then move that device to a socket the Relay doesn't control.

## Asking for help

Open an issue and include:
- the board you use, and what is printed on the chip
- your ESPHome version
- what you see, and which step you're on
- the log from Device Builder

**Remove these before you post:** your Wi-Fi name and password, the `api:` encryption key, the fallback
hotspot password, and your Relay's Bluetooth address.
