namespace PocketXR.Core;

/// <summary>
/// Unreleased (Chortlier on Reddit, 6 Dec 2026, an XREAL Aura's puck streaming this PC: "none of the PC controls for
/// spawning more monitors or recentering/moving the screens work", and whether "Let my phone stream this PC" meant his
/// phone or the Aura). Your screens and Place drive this app's own floating screens, for glasses plugged into this PC.
/// The screens a phone or the puck streams are Pocket XR's windows there, added, moved and recentered there. The control
/// panel now says so where it matters.
/// </summary>
public static class PhoneScreensWords
{
    /// <summary>The phone card's line while the switch is off.</summary>
    public const string Off =
        "Off. When it is on, Pocket XR on your phone or an XREAL Aura's puck shows this PC's screens in your glasses, pairs with no typing and can start SteamVR.";

    /// <summary>Added under the phone card's status while it is on.</summary>
    public const string WhereTheyMove =
        "Add, move and recenter those screens in Pocket XR on the phone or puck. Your screens and Place above are for glasses plugged into this PC.";

    /// <summary>The phone card's line: the status, and while it is on, where its screens are moved.</summary>
    public static string PhoneLine(bool on, string? status) =>
        !on ? Off : (status ?? "Starting…") + "\n" + WhereTheyMove;

    /// <summary>
    /// "Your screens" with no floating screen yet: as before, and with phone streaming on, that the phone's or puck's
    /// screens are not counted or placed here.
    /// </summary>
    public static string NoFloatingScreens(bool phoneStreams) => phoneStreams
        ? "Floating screens appear when your glasses are plugged into this PC. Screens your phone or puck streams are added there, not here."
        : "Floating screens appear when your glasses are plugged in.";
}
