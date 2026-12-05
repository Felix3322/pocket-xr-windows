using System;
using System.Linq;

namespace PocketXR.Core;

// Which of Windows' cameras is a pair of glasses' camera, from its name and its device id, which for a USB camera reads
// like "\?\USB#VID_0C45&PID_636B&MI_00#...". Kept in the core so the checks can run it.

public static class GlassesCamera
{
    /// <summary>The names a pair of glasses' camera goes by.</summary>
    private static readonly string[] Names = { "xreal", "aura", "viture", "rokid" };

    /// <summary>The glasses makers' USB vendor numbers as Windows writes them in a camera's id: XREAL 3318, VITURE 35CA.</summary>
    private static readonly string[] Vendors = { "vid_3318", "vid_35ca" };

    /// <summary>VITURE's cameras carry the camera maker's vendor number (Sonix, 0C45), not VITURE's, so they are known
    /// by vendor and product together, as VITURE's own SDK knows them (viture_camera_provider.h, SDK 2.4.3): the Luma
    /// Pro, Luma Cyber and Luma Ultra 0C45:636B, the Beast 0C45:6368. Pocket XR for Mac 0.5.19 found a Luma Ultra's
    /// camera this way after a user's glasses report (pocket-xr-mac issue #21, 25 Nov 2026).</summary>
    private static readonly string[] VitureCameras = { "vid_0c45&pid_636b", "vid_0c45&pid_6368" };

    /// <summary>Whether a camera is a pair of glasses' camera: a glasses name, a glasses maker's vendor number, or one
    /// of VITURE's cameras by its USB ids. Such a camera faces away from the person, so its picture is never mirrored.</summary>
    public static bool IsGlasses(string name, string id)
    {
        string n = name.ToLowerInvariant(), i = id.ToLowerInvariant();
        return Names.Any(n.Contains) || Vendors.Any(i.Contains) || VitureCameras.Any(i.Contains);
    }

    /// <summary>Whether a glasses camera is XREAL's, whose width of view is the Aura's (measured on Android). Other
    /// glasses' cameras are taken as a common webcam's width until theirs is known.</summary>
    public static bool IsXreal(string name, string id)
    {
        string n = name.ToLowerInvariant();
        return n.Contains("xreal") || n.Contains("aura") || id.ToLowerInvariant().Contains("vid_3318");
    }
}
