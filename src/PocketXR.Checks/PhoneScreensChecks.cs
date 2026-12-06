using PocketXR.Core;

namespace PocketXR.Checks;

/// <summary>
/// Unreleased (Chortlier, an XREAL Aura's puck streaming this PC): the control panel says the phone's or puck's screens
/// are added and moved there, and that Your screens and Place are for glasses plugged into this PC.
/// </summary>
public static class PhoneScreensChecks
{
    public static void Run()
    {
        string off = PhoneScreensWords.PhoneLine(false, null);
        Check.That(off.StartsWith("Off.") && off.Contains("puck"), "off: names the phone and the Aura's puck");
        Check.That(!off.Contains(PhoneScreensWords.WhereTheyMove), "off: no note on moving screens");

        string on = PhoneScreensWords.PhoneLine(true, "On. Your phone finds this PC as DESK Pocket XR.");
        Check.That(on.StartsWith("On. Your phone finds this PC as DESK Pocket XR.\n"), "on: the status first");
        Check.That(on.EndsWith(PhoneScreensWords.WhereTheyMove), "on: then where its screens are moved");
        Check.That(PhoneScreensWords.PhoneLine(true, null).StartsWith("Starting…\n"), "on, no status yet: Starting…");

        Check.That(PhoneScreensWords.NoFloatingScreens(false) == "Floating screens appear when your glasses are plugged in.",
            "no floating screens, phone off: as before");
        Check.That(PhoneScreensWords.NoFloatingScreens(true).Contains("plugged into this PC")
            && PhoneScreensWords.NoFloatingScreens(true).Contains("puck"), "no floating screens, phone on: says the puck's are not here");
        foreach (string s in new[] { off, on, PhoneScreensWords.NoFloatingScreens(true) })
            Check.That(!s.Contains("recentre"), "says recenter, not recentre");
    }
}
