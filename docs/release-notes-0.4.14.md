# Pocket XR for Windows 0.4.14

- **PC screens 2 and up come back by themselves.** With PC screens set up, a task Windows starts at sign-in keeps
  each extra PC screen's Apollo running. If that task stopped (on one PC it was ended right after a restart), PC
  screens 2 and up had nothing to connect to until the PC was restarted again, and a phone or puck kept trying to
  connect. Pocket XR for Windows now checks every 30 seconds and starts the task again when it has stopped. Running
  the PC screens setup again also asks Windows to restart the task by itself.

**Not yet tried:** Windows restarting the task by itself (only after running the setup again). Pocket XR starting it
again was tried on a PC: the task was running again 21 seconds after Pocket XR started.

Everything else is as in 0.4.13.

## Install

1. Download `PocketXR-Windows-0.4.14.zip` and unzip it anywhere (over an older version is fine: your settings are kept).
2. Open `PocketXR.exe`; it closes an older Pocket XR that is still running. It is not signed yet, so Windows may say
   "Windows protected your PC": choose **More info**, then **Run anyway**.

Pocket XR is a community project, not made by or affiliated with XREAL, VITURE, Parsec, Google, Moonlight, Sunshine or
Apollo.
