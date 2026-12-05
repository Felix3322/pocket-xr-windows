# Pocket XR for Windows 0.4.17

- **The first XREAL Air's display is found.** Windows names the Air's display just "Air", the same as its USB name.
  Pocket XR matched a display to the glasses' USB name only when that name was 4 letters or longer, so it found the Air
  over USB but said none of the PC's displays was theirs, and nothing showed in the glasses. A short USB name now counts
  when it is the display's whole name. A monitor whose name only contains "Air" is still not taken, and neither is a
  display named "Air" with no glasses plugged in. Reported by thaerdr ([#31](https://github.com/pocket-xr/pocket-xr-windows/issues/31)).

**Not yet tried:** an XREAL Air with this version. The change is checked with the core checks, from the issue's log.
If your Air still shows nothing, use **Send logs to Mike** in the menu.

Everything else is as in 0.4.16.

## Install

1. Download `PocketXR-Windows-0.4.17.zip` and unzip it anywhere (over an older version is fine: your settings are kept).
2. Open `PocketXR.exe`; it closes an older Pocket XR that is still running. It is not signed yet, so Windows may say
   "Windows protected your PC": choose **More info**, then **Run anyway**.

Pocket XR is a community project, not made by or affiliated with XREAL, VITURE, Parsec, Google, Moonlight, Sunshine or
Apollo.
