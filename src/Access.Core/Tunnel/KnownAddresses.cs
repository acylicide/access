using System.Collections.Concurrent;

namespace Access.Core.Tunnel;

/// <summary>
/// The last IPv4 address each proxy host resolved to (from pings and connects). Used only when a lookup fails,
/// e.g. after moving to another network while connected, so a server change can still find the new server.
/// </summary>
public static class KnownAddresses
{
    static readonly ConcurrentDictionary<string, string> Map = new(StringComparer.OrdinalIgnoreCase);

    public static void Remember(string hostname, string address) => Map[hostname] = address;

    static readonly ConcurrentDictionary<string, int> Pings = new(StringComparer.OrdinalIgnoreCase);

    public static void RememberPing(string hostname, int ms) => Pings[hostname] = ms;

    /// <summary>The host's last measured ping; unmeasured hosts sort last.</summary>
    public static int PingOrMax(string hostname) => Pings.TryGetValue(hostname, out var ms) ? ms : int.MaxValue;

    public static string? Get(string hostname) => Map.TryGetValue(hostname, out var a) ? a : null;
}
