using System.Net;
using System.Net.Sockets;
using PocketXR.Core;

namespace PocketXR.PcHost;

/// <summary>
/// The host's UDP ports for video, control and sound. Sunshine's layout puts them at 50998 to 51000, inside Windows'
/// range for temporary ports (49152 and up), where any program's outgoing traffic can hold one for a moment. On 5 Dec
/// 2026 the control port could not be opened and the PC screen never started. The phone takes each stream's port from
/// the SETUP answer (moonlight-common-c parseServerPortFromTransport), so a taken port is swapped for a free one.
/// </summary>
internal static class HostPorts
{
    /// <summary>[wanted] when it is free, else a port Windows picks; logged when it differs.</summary>
    public static int Choose(string stream, int wanted)
    {
        if (Free(wanted)) return wanted;
        int got = Any();
        Log.P($"host: UDP port {wanted} for {stream} is taken; using {got}");
        return got;
    }

    /// <summary>Whether a UDP socket can be bound on [port] on all IPv4 addresses now.</summary>
    public static bool Free(int port)
    {
        try
        {
            using var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp) { ExclusiveAddressUse = true };
            s.Bind(new IPEndPoint(IPAddress.Any, port));
            return true;
        }
        catch (SocketException)
        {
            return false;
        }
    }

    private static int Any()
    {
        using var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp) { ExclusiveAddressUse = true };
        s.Bind(new IPEndPoint(IPAddress.Any, 0));
        return ((IPEndPoint)s.LocalEndPoint!).Port;
    }
}
