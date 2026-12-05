# Pocket XR for Windows 0.4.18

- **VITURE glasses' cameras are known, so hands are no longer mirrored.** VITURE's cameras carry their chip maker's USB
  id (Sonix, 0C45), not VITURE's, so Pocket XR took a Luma Pro, Luma Cyber or Luma Ultra (0C45:636B) or a Beast
  (0C45:6368) for a webcam facing you and flipped its picture. They are now known by those ids, taken from VITURE's own
  SDK, and **Glasses camera** picks them. Only XREAL's cameras use the Aura's width of view; other glasses' cameras use a
  common webcam's until theirs is measured. Found on the Mac from corvusmod's Luma Ultra report
  ([pocket-xr-mac #21](https://github.com/pocket-xr/pocket-xr-mac/issues/21)).

**Not yet tried:** VITURE glasses with this version on Windows. The change is checked with the core checks. If your
VITURE camera still looks mirrored, use **Send logs to Mike** in the menu.

Everything else is as in 0.4.17.

## Install

1. Download `PocketXR-Windows-0.4.18.zip` and unzip it anywhere (over an older version is fine: your settings are kept).
2. Open `PocketXR.exe`; it closes an older Pocket XR that is still running. It is not signed yet, so Windows may say
   "Windows protected your PC": choose **More info**, then **Run anyway**.

Pocket XR is a community project, not made by or affiliated with XREAL, VITURE, Parsec, Google, Moonlight, Sunshine or
Apollo.
