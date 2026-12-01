namespace PocketXR.Core;

/// <summary>
/// 0.4.15 (a Minisforum mini PC with the XREAL Aura as its only screen, 1 Dec 2026: the glasses showed black with the
/// pointer repeated without end): what Pocket XR does when the glasses are the PC's only screen. With no floating
/// screens it used to show "this PC's screen", which was the glasses' own display, so the Space drew itself into itself.
/// </summary>
public static class GlassesOnlyScreen
{
    public enum Plan
    {
        /// <summary>The PC has a screen of its own: as before.</summary>
        AsBefore,
        /// <summary>Only the glasses, no floating screens yet: the Space is not drawn, the desktop stays on the glasses.</summary>
        LeaveDesktop,
        /// <summary>Only the glasses, with floating screens: they are shown, one of them made Windows' main display.</summary>
        FloatingOnly,
    }

    /// <summary>Whether the glasses are the only screen: no screen of the PC's own was found.</summary>
    public static bool Is(bool hasOwnScreen) => !hasOwnScreen;

    public static Plan Decide(bool glassesOnly, int floatingScreens) =>
        !glassesOnly ? Plan.AsBefore : floatingScreens > 0 ? Plan.FloatingOnly : Plan.LeaveDesktop;

    /// <summary>0.4.16: the glasses must be in 2D: Windows' desktop is on them as it is (nothing drawn per eye).</summary>
    public static bool Needs2D(Plan plan) => plan == Plan.LeaveDesktop;
}
