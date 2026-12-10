// Read-only dump of the Appartme Relay's Bluetooth controls, values and labels.
// It never writes a value, never subscribes to notifications and never pairs.
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Security.Cryptography;

static class ReadRelay
{

    static int Main(string[] args)
    {
        ulong address;
        if (!RelayAddress.TryRead(args, "ReadRelay.exe <address>", out address)) return 1;
        Console.OutputEncoding = new UTF8Encoding(false);
        try { return Run(address).GetAwaiter().GetResult(); }
        catch (Exception e)
        {
            Console.WriteLine("Error: " + e.GetBaseException().Message);
            return 2;
        }
    }

    static async Task<int> Run(ulong address)
    {
        using (BluetoothLEDevice device = await WinRt.Wait(BluetoothLEDevice.FromBluetoothAddressAsync(address)))
        {
            if (device == null) { Console.WriteLine("Relay not seen"); return 3; }
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "  '" + device.Name + "'  paired: " + device.DeviceInformation.Pairing.IsPaired);

            GattDeviceServicesResult services = null;
            for (int attempt = 1; attempt <= 4; attempt++)
            {
                services = await WinRt.Wait(device.GetGattServicesAsync(BluetoothCacheMode.Uncached));
                Console.WriteLine("Attempt " + attempt + ": " + services.Status);
                if (services.Status == GattCommunicationStatus.Success) break;
                await Task.Delay(1500);
            }
            if (services.Status != GattCommunicationStatus.Success) return 4;

            foreach (GattDeviceService service in services.Services)
            {
                using (service)
                {
                    Console.WriteLine();
                    Console.WriteLine("SERVICE " + service.Uuid);
                    GattCharacteristicsResult chars = await WinRt.Wait(service.GetCharacteristicsAsync(BluetoothCacheMode.Uncached));
                    if (chars.Status != GattCommunicationStatus.Success)
                    {
                        Console.WriteLine("  " + chars.Status + " " + chars.ProtocolError);
                        continue;
                    }
                    foreach (GattCharacteristic c in chars.Characteristics)
                    {
                        Console.WriteLine("  CHAR " + c.Uuid + "  0x" + c.AttributeHandle.ToString("X4") + "  [" + c.CharacteristicProperties + "]");
                        if (c.CharacteristicProperties.HasFlag(GattCharacteristicProperties.Read))
                            Console.WriteLine("       value = " + Format(await WinRt.Wait(c.ReadValueAsync(BluetoothCacheMode.Uncached))));
                        GattDescriptorsResult descriptors = await WinRt.Wait(c.GetDescriptorsAsync(BluetoothCacheMode.Uncached));
                        if (descriptors.Status != GattCommunicationStatus.Success) continue;
                        foreach (GattDescriptor d in descriptors.Descriptors)
                            Console.WriteLine("       desc " + d.Uuid.ToString().Substring(4, 4) + " = " + Format(await WinRt.Wait(d.ReadValueAsync(BluetoothCacheMode.Uncached))));
                    }
                }
            }
        }
        return 0;
    }

    static string Format(GattReadResult r)
    {
        if (r.Status != GattCommunicationStatus.Success)
            return "(" + r.Status + ", error " + r.ProtocolError + ")";
        byte[] bytes;
        CryptographicBuffer.CopyToByteArray(r.Value, out bytes);
        if (bytes == null || bytes.Length == 0) return "(empty)";
        string text = new string(bytes.Select(b => b >= 32 && b < 127 ? (char)b : '.').ToArray());
        return BitConverter.ToString(bytes) + "  '" + text + "'";
    }
}
