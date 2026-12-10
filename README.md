# Appartme Relay for Home Assistant

Control an **Appartme Relay** from Home Assistant with a cheap **ESP32** board. It works over Bluetooth,
inside your home, without the Appartme cloud and without changing any wiring.

The [official Appartme integration](https://github.com/Appartme/Appartme-System-HACI) supports the newer
Main Module, but not the older Relay. This project fills that gap.

| You get in Home Assistant | |
|---|---|
| **Lights**, **Sockets** | on/off switches |
| **Comfort mode** | on = Comfort, off = Eco |
| **Comfort / Eco temperature** | 16–26 °C |
| **Room temperature**, **Heating demand** | sensors |
| **Water** | on = open, off = closed ([read this first](#water-read-this-first)) |
| **Relay connected**, **Bluetooth link** | connection status, and a switch to release the Relay |

The wall panel and the Appartme app keep working, and Home Assistant follows their changes within a few
seconds.

![The Appartme Relay device page in Home Assistant: switches for comfort mode, lights, sockets and water, comfort and eco temperature settings, heating demand and room temperature sensors, and recent activity](docs/images/home-assistant-device.png)

*The device page in Home Assistant. Your entity names may differ slightly.*

> **Unofficial project.** Not made, approved or supported by Appartme. You use it at your own risk.

**Contents:** [Is this for me?](#is-this-for-me) · [What you need](#what-you-need) ·
[Step 1](#step-1-install-esphome-device-builder) · [Step 2](#step-2-find-your-relays-bluetooth-address) ·
[Step 3](#step-3-the-pairing-code-pin) · [Step 4](#step-4-create-the-device) ·
[Step 5](#step-5-put-it-on-the-esp32) · [Step 6](#step-6-pair-it-with-the-relay) ·
[Step 7](#step-7-add-it-to-home-assistant) · [Step 8](#step-8-test-it) ·
[Problems?](docs/TROUBLESHOOTING.md)

---

## Is this for me?

**Yes**, if the Appartme app shows a device called **Relay**, and it only works when your phone is near it.

**No**, if you have:
- a **Main Module** (Moduł Mieszkaniowy), which uses Wi-Fi: use the
  [official integration](https://github.com/Appartme/Appartme-System-HACI) instead
- only a **Sensor** or **Connect**: not supported here

**It does not measure power.** The Relay has no such reading. For energy use you need a separate meter.

## What you need

- **Home Assistant** that can run apps (called add-ons in older versions), such as Home Assistant OS.
- **An ESP32 board with Bluetooth.** Look at the text printed on the metal cover of the chip:

  | Printed on the chip | Works? |
  |---|---|
  | `ESP32-WROOM-32`, `ESP32-WROVER` (for example ESP32-DevKitC) | ✅ **Tested. Buy this one if unsure.** |
  | `ESP32-C3`, `ESP32-S3`, `ESP32-C6` | Should work, not tested |
  | `ESP32-S2`, `ESP8266` | ❌ No Bluetooth |

- **A USB data cable.** Some cables only charge. If your computer doesn't react to the board, try another one.
- **A computer with Chrome or Edge**, for the first installation only.
- **2.4 GHz Wi-Fi.** The ESP32 can't use 5 GHz.
- **A permanent place for the ESP32**, within Bluetooth range of your electrical panel, on a socket that
  **the Relay does not switch off**.

> ### ⚠️ Pick the right socket
> If the ESP32 is plugged into a socket the Relay controls, then switching the sockets off also switches
> off the ESP32, and Home Assistant **can't switch them back on**. The same goes for your router and your
> Home Assistant machine.
>
> **To check:** turn the sockets off on the wall panel and see which ones lose power. Use one that stays on.

> ### ⚠️ Electrical safety
> You need to press one small button on the front of the Relay, in your electrical panel. **Only do this
> if you can reach it without removing the inner cover.** The wiring behind that cover is live. If you
> can't reach the button, ask an electrician.

---

## Step 1: Install ESPHome Device Builder

1. In Home Assistant, open **Settings → Apps** (or **Add-ons**) and go to the store.
2. Search for **ESPHome Device Builder** and install it.
3. Click **Start**, and turn on **Show in sidebar**.

Button names can differ a little between versions.

## Step 2: Find your Relay's Bluetooth address

It looks like `60:15:92:XX:XX:XX`: six pairs of digits and letters. Use **one** of these ways.

### Way A: Android phone that already uses the Appartme app (easiest)
1. Open the phone's **Settings → Bluetooth**.
2. Find **Relay** in the list of paired devices and tap the gear icon next to it.
3. The address is usually at the bottom of that screen.

### Way B: Android phone with the nRF Connect app
1. Install **nRF Connect for Mobile** (by Nordic Semiconductor).
2. Stand right next to your electrical panel and scan.
3. Find **Relay**. The address is shown under the name.

### Way C: use the ESP32 itself (for iPhone users)
iPhones hide Bluetooth addresses, so let the ESP32 find it:
1. Do steps 4 and 5 below, but paste [`esphome/find-relay.yaml`](esphome/find-relay.yaml) instead of
   `appartme-relay.yaml`.
2. Put the ESP32 near your electrical panel.
3. In Device Builder, open the device's **Logs** and look for `RELAY FOUND`. Write the address down.
4. Go back to step 4.4 and replace the pasted part with `appartme-relay.yaml`. This time you can install
   it over Wi-Fi.

> ### ⚠️ Make sure it's YOUR Relay
> In a block of flats your neighbours may have one too. If you see several, yours is the one whose signal
> is clearly the strongest right next to your panel. The number is negative, so **-50 is stronger than
> -80**. A wrong address can't control your neighbour's flat, because pairing needs a press of the button
> on that Relay, but yours won't work.

## Step 3: The pairing code (PIN)

**The code is `705227`.** It's the same for every Appartme Relay, and it's already filled in for you.

It isn't printed on the device, and it isn't your Appartme password. Appartme publishes it in its
knowledge base:
[Jaki jest PIN aktywacyjny do urządzeń?](https://bazawiedzy.appartme.com/docs/jaki-jest-pin-aktywacyjny-do-urzadzen/)
If Appartme ever changes it, use the code from that page. (`123456` on the same page is for a different
device, the Connect.)

Knowing the code isn't enough to get into your Relay. Someone also has to press the button in your panel.

## Step 4: Create the device

1. In ESPHome Device Builder, click **Create device** and choose **New Device Setup**.
2. Name it `appartme-relay` and enter your **2.4 GHz** Wi-Fi name and password.
3. **Choose the board that matches your chip.** For an ESP32-DevKitC or any `ESP32-WROOM-32` board, pick
   **ESP32-DevKitC** or **esp32dev**. If it offers to install now, skip that.
4. Click **Edit** on the new device. **Leave everything that is already there.** Go to the very end, start
   a new line, and paste the whole content of
   [`esphome/appartme-relay.yaml`](esphome/appartme-relay.yaml).
5. Find this line in the part you pasted:
   ```yaml
     relay_mac: "PUT-YOUR-RELAY-ADDRESS-HERE"
   ```
   Put your address from step 2 between the quotes. Keep the two spaces at the start of the line.
6. **Check the board once more.** Near the top there is an `esp32:` section. For an ESP32-DevKitC or
   `ESP32-WROOM-32` it must look like this:
   ```yaml
   esp32:
     board: esp32dev
     framework:
       type: esp-idf
   ```
   If it says `variant: esp32c3` and your chip is **not** a C3, replace the section with the one above.
   This is the most common mistake: everything installs, but the ESP32 never comes online.
7. Click **Save**, then **Validate** (it may be in the **⋮** menu). It must finish without errors. If it
   doesn't, see [Troubleshooting](docs/TROUBLESHOOTING.md#validate-shows-an-error).

Your file should now have this shape:

```yaml
esphome:            # ┐
esp32:              # │
logger:             # │  created by Device Builder: keep it
api:                # │
ota:                # │
wifi:               # ┘

substitutions:      # ┐
  relay_mac: "..."  # │  pasted from this project
...                 # ┘
```

## Step 5: Put it on the ESP32

The first installation goes over USB. Later updates work over Wi-Fi.

1. In Device Builder, click **Install** and choose **Manual download**. The first build can take
   **5–15 minutes**. Leave the window open.
2. Choose **Factory format** and save the file. If the browser warns about the download, keep the file.
3. Connect the ESP32 to your computer with the USB cable.
4. Open **[web.esphome.io](https://web.esphome.io)** in **Chrome or Edge** and click **Connect**.
5. Pick the ESP32. It's usually called **CP210x**, **CH340** or **USB Serial**.
6. Click **Install** and select the file you downloaded.
   - Choose **Install**, not "Prepare for first use".
   - If you downloaded more than once, take the **newest** file. Browsers add `(1)`, `(2)` to the name.
7. Wait until it says it's finished, then close the page.

If it can't connect to the board, hold the **BOOT** button on the ESP32 while it tries.

## Step 6: Pair it with the Relay

You only do this once.

1. Plug the ESP32 in at its permanent place and wait a minute.
2. **Turn Bluetooth off on your phone**, so it doesn't get in the way.
3. On the Relay, press **Reset/Function** once, **briefly**. The **Status** light should blink **blue**.
4. Wait a minute. The ESP32 enters the code by itself.

To check, open **Logs** in Device Builder. `auth success` means it worked.

> ### ⚠️ Short press only
> A long press starts the Relay's firmware update mode, and the light blinks **yellow**. If that happens,
> don't touch anything for about 5 minutes until the blinking stops, then try again.

## Step 7: Add it to Home Assistant

1. Open **Settings → Devices & services**. `appartme-relay` should be listed as discovered. Click **Add**.
2. If it isn't there, click **Add integration**, search for **ESPHome**, and enter `appartme-relay.local`
   or the ESP32's IP address.
3. If it asks for an encryption key, copy it from the `api:` section of your configuration in Device
   Builder. **Never post this key online.**

Until Home Assistant connects, the ESP32 restarts about every 15 minutes. That's normal and stops
afterwards.

## Step 8: Test it

**First compare, without switching anything:**
- [ ] **Relay connected** is on.
- [ ] **Comfort** and **Eco temperature** match the Appartme app.
- [ ] **Lights**, **Sockets** and **Comfort mode** match the wall panel.
- [ ] Press **Lights** on the wall panel. Home Assistant follows within a few seconds.

The room temperature takes up to a minute to appear.

**Then try the controls, in this order:**
- [ ] **Lights** off and on
- [ ] **Comfort temperature** up by 0.5 °C and back
- [ ] **Comfort mode** off and on
- [ ] **Sockets** off and on. First shut down anything on them that shouldn't lose power suddenly.

**Finally**, turn your phone's Bluetooth back on and check that the Appartme app still works. If it can't
connect, turn off **Bluetooth link** in Home Assistant while you use the app, and turn it on again
afterwards.

Done! If you use schedules in the Appartme app, turn them off there before creating Home Assistant
automations, so the two don't compete.

---

## Water: read this first

**The Water switch shows what the Relay was told to do, not whether the water really stopped.**

- **Some Appartme versions can't control water at all.** Appartme says that in the **Silver** version water
  valve control isn't available and the water button does nothing
  ([source, in Polish](https://bazawiedzy.appartme.com/docs/jaka-wersje-systemu-appartme-posiadam-2/)).
- In the flat where this project was developed, the Relay and the wall panel showed "closed" while the
  water kept running.

**Test it:** turn **Water** off, wait two minutes, and open both a hot and a cold tap. If water still runs,
the switch does nothing in your flat. To remove it, delete the `id: water` block under `switch:` and the
one line containing `id(water)` in the `sensor:` section.

**Don't use it as your only protection against leaks**, even if the test passes.

## Is it safe?

- The ESP32 is not connected to your electrical installation. It only talks to the Relay over Bluetooth.
- It sends only the commands listed in [docs/PROTOCOL.md](docs/PROTOCOL.md).
- It never switches anything by itself when it restarts.
- If the ESP32 or Home Assistant stops working, the wall panel still works as before.

## Tested with

| | |
|---|---|
| Relay | S-LABS, model `02`, firmware 1.5.8 |
| ESP32 | ESP32-DevKitC (ESP32-D0WD-V3, 4 MB flash) |
| ESPHome | 2026.11.2 |

One flat and one Relay so far. If it works for you with something else, please open an issue and say so.

## More

- [Troubleshooting](docs/TROUBLESHOOTING.md)
- [How the Bluetooth protocol works](docs/PROTOCOL.md)
- [Windows tools for examining a Relay](tools/windows/README.md) (for developers, not needed for the
  installation)

## License

[MIT](LICENSE). "Appartme" is a trademark of its owner and is used here only to say what this project
works with.
