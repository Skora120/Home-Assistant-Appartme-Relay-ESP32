using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Windows.Foundation;

static class RelayAddress
{
    // Reads the Bluetooth address from the first argument. Prints the usage and returns false if it's missing or wrong.
    public static bool TryRead(string[] args, string usage, out ulong address)
    {
        address = 0;
        if (args.Length == 0 || !Regex.IsMatch(args[0], "^([0-9A-Fa-f]{2}:){5}[0-9A-Fa-f]{2}$"))
        {
            Console.WriteLine("Usage: " + usage);
            Console.WriteLine("The address is your Relay's Bluetooth address: six pairs separated by colons.");
            return false;
        }
        address = Convert.ToUInt64(args[0].Replace(":", ""), 16);
        return true;
    }
}

// The C# compiler built into Windows can't await WinRT operations directly, so poll them instead.
static class WinRt
{
    public static async Task<T> Wait<T>(IAsyncOperation<T> operation)
    {
        while (operation.Status == AsyncStatus.Started) await Task.Delay(20);
        return operation.GetResults(); // throws if the operation failed
    }
}
