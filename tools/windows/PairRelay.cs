// Pairs this PC with one specific Bluetooth LE device: the Appartme Relay.
// The PIN is typed by the user at run time and is not stored anywhere.
// Pairing only: this program never reads or writes the Relay's controls.
using System;
using System.Threading;
using System.Threading.Tasks;
using Windows.Devices.Bluetooth;
using Windows.Devices.Enumeration;

static class PairRelay
{
    static readonly TimeSpan RetryFor = TimeSpan.FromMinutes(5);

    static int Main(string[] args)
    {
        ulong address;
        if (!RelayAddress.TryRead(args, "PairRelay.exe <address>", out address)) return 1;

        Console.Write("Relay pairing code (6 digits): ");
        string pin = (Console.ReadLine() ?? "").Replace(" ", "").Trim();
        int ignored;
        if (pin.Length != 6 || !int.TryParse(pin, out ignored))
        {
            Console.WriteLine("The code must be exactly 6 digits. Nothing was done.");
            return 1;
        }
        Console.WriteLine();
        Console.WriteLine("Now press Reset/Function on the Relay once, briefly.");
        Console.WriteLine("Trying to pair for up to 5 minutes. Press Ctrl+C to stop.");
        try { return Run(address, pin).GetAwaiter().GetResult(); }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.GetBaseException().Message);
            return 2;
        }
    }

    static async Task<int> Run(ulong address, string pin)
    {
        DateTime end = DateTime.Now + RetryFor;
        while (DateTime.Now < end)
        {
            using (BluetoothLEDevice device = await WinRt.Wait(BluetoothLEDevice.FromBluetoothAddressAsync(address)))
            {
                if (device == null)
                {
                    Log("Relay not seen yet");
                }
                else if (device.DeviceInformation.Pairing.IsPaired)
                {
                    Log("PAIRED: this PC is already paired with the Relay.");
                    return 0;
                }
                else
                {
                    DeviceInformationCustomPairing custom = device.DeviceInformation.Pairing.Custom;
                    bool pinSent = false;
                    custom.PairingRequested += (sender, args) =>
                    {
                        Log("Relay asks for: " + args.PairingKind);
                        if (args.PairingKind == DevicePairingKinds.ProvidePin)
                        {
                            pinSent = true;
                            args.Accept(pin);
                        }
                    };
                    DevicePairingResult result = await WinRt.Wait(custom.PairAsync(
                        DevicePairingKinds.ProvidePin,
                        DevicePairingProtectionLevel.EncryptionAndAuthentication));
                    Log("Result: " + result.Status + " (protection: " + result.ProtectionLevelUsed + ")");

                    if (result.Status == DevicePairingResultStatus.Paired ||
                        result.Status == DevicePairingResultStatus.AlreadyPaired)
                    {
                        Log("PAIRED: done. You can close this window.");
                        return 0;
                    }
                    if (pinSent && result.Status == DevicePairingResultStatus.AuthenticationFailure)
                    {
                        Log("The Relay rejected the code. Stopping, so it isn't retried over and over.");
                        return 3;
                    }
                }
            }
            Thread.Sleep(1000);
        }
        Log("Gave up after 5 minutes. Nothing was changed.");
        return 4;
    }

    static void Log(string text)
    {
        Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "  " + text);
    }
}
