// Read-only watcher: polls the Relay's status and control values and prints every change.
// It never writes a value and never pairs.
//
//   WatchRelay.exe <address> <seconds>          stay connected (use with the wall buttons)
//   WatchRelay.exe <address> <seconds> share    disconnect between reads, so the phone app can connect
//
// Without "share", stops early once a change was seen and nothing changed for 90 seconds.
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Security.Cryptography;

static class WatchRelay
{
    static readonly Guid RelayService = new Guid("02030000-6620-443c-b587-185f80947450");
    static readonly Dictionary<Guid, string> Watched = new Dictionary<Guid, string>
    {
        { new Guid("02030100-6620-443c-b587-185f80947450"), "STATUS " },
        { new Guid("02030300-6620-443c-b587-185f80947450"), "CONTROL" },
        { new Guid("02030400-6620-443c-b587-185f80947450"), "CONFIG " },
    };
    static readonly Dictionary<Guid, byte[]> last = new Dictionary<Guid, byte[]>();
    static int changes, reads, connects;
    static bool shareMode;
    static DateTime lastChange;

    static int Main(string[] args)
    {
        Console.OutputEncoding = new UTF8Encoding(false);
        ulong address;
        int seconds = 300;
        if (!RelayAddress.TryRead(args, "WatchRelay.exe <address> [seconds] [share]", out address)) return 1;
        if (args.Length > 1 && !int.TryParse(args[1], out seconds))
        {
            Console.WriteLine("The second value must be a number of seconds.");
            return 1;
        }
        bool share = shareMode = args.Length > 2 && args[2] == "share";
        Run(address, DateTime.Now.AddSeconds(seconds), share).GetAwaiter().GetResult();
        Log("Finished: " + connects + " connections, " + reads + " reads, " + changes + " changes");
        return reads > 0 ? 0 : 4;
    }

    static bool Done(DateTime end)
    {
        return DateTime.Now >= end || (!shareMode && changes > 0 && (DateTime.Now - lastChange).TotalSeconds > 90);
    }

    static async Task Run(ulong address, DateTime end, bool share)
    {
        bool reportedOffline = false;
        while (!Done(end))
        {
            try
            {
                using (BluetoothLEDevice device = await WinRt.Wait(BluetoothLEDevice.FromBluetoothAddressAsync(address)))
                {
                    if (device == null) throw new Exception("Relay not seen");
                    GattDeviceServicesResult found = await WinRt.Wait(device.GetGattServicesForUuidAsync(RelayService, BluetoothCacheMode.Uncached));
                    if (found.Status != GattCommunicationStatus.Success || found.Services.Count == 0) throw new Exception("connect: " + found.Status);
                    using (GattDeviceService service = found.Services[0])
                    {
                        GattCharacteristicsResult chars = await WinRt.Wait(service.GetCharacteristicsAsync(BluetoothCacheMode.Uncached));
                        if (chars.Status != GattCommunicationStatus.Success) throw new Exception("list: " + chars.Status);
                        connects++;
                        if (reads == 0 || reportedOffline) Log("Connected");
                        reportedOffline = false;
                        do
                        {
                            foreach (GattCharacteristic c in chars.Characteristics)
                                if (Watched.ContainsKey(c.Uuid)) Compare(c.Uuid, await WinRt.Wait(c.ReadValueAsync(BluetoothCacheMode.Uncached)));
                            await Task.Delay(300);
                        } while (!share && !Done(end));
                    }
                }
            }
            catch (Exception e)
            {
                if (!reportedOffline) Log("Not connected (" + e.GetBaseException().Message + "), retrying");
                reportedOffline = true;
            }
            if (!Done(end)) await Task.Delay(share ? 5000 : 1000);
        }
    }

    static void Compare(Guid id, GattReadResult r)
    {
        if (r.Status != GattCommunicationStatus.Success) throw new Exception("read: " + r.Status + " " + r.ProtocolError);
        byte[] now;
        CryptographicBuffer.CopyToByteArray(r.Value, out now);
        now = now ?? new byte[0];
        reads++;
        byte[] old;
        if (!last.TryGetValue(id, out old))
        {
            Log(Watched[id] + " start  " + BitConverter.ToString(now));
        }
        else
        {
            var diff = new StringBuilder();
            for (int i = 0; i < Math.Max(old.Length, now.Length); i++)
            {
                string a = i < old.Length ? old[i].ToString("X2") : "--", b = i < now.Length ? now[i].ToString("X2") : "--";
                if (a != b) diff.Append("  byte" + i + ":" + a + ">" + b);
            }
            if (diff.Length == 0) return;
            changes++;
            lastChange = DateTime.Now;
            Log(Watched[id] + " change " + BitConverter.ToString(now) + diff);
        }
        last[id] = now;
    }

    static void Log(string text)
    {
        Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "  " + text);
    }
}
