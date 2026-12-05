# Pocket XR for Windows 0.4.19

- **PC screens no longer get stuck reconnecting.** The phone could cycle between "lost connection" and "starting control
  stream establishment" without end. This PC's Pocket XR streams on UDP ports 50998 to 51000, which Windows also lends
  to other programs for a moment. When one of them held the control port, the start failed and every try after it
  reused the broken start. Now a taken port is swapped for a free one, a failed start is cleaned up so the next try
  starts fresh, and both are written to the log. Checked with a Galaxy Z Flip 7 while another program held the port:
  the PC screen opened on the first try.

Everything else is as in 0.4.18.

## Install

1. Download `PocketXR-Windows-0.4.19.zip` and unzip it anywhere (over an older version is fine: your settings are kept).
2. Open `PocketXR.exe`; it closes an older Pocket XR that is still running. It is not signed yet, so Windows may say
   "Windows protected your PC": choose **More info**, then **Run anyway**.

Pocket XR is a community project, not made by or affiliated with XREAL, VITURE, Parsec, Google, Moonlight, Sunshine or
Apollo.
