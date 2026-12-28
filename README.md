# Quick Google

A small C# search box for the Windows 11 taskbar. Hover over the empty field for five seconds to see the shortcuts. Type a query, use the arrow keys to select a suggestion and press Enter. Esc dismisses results or clears the field.

| Try | Result |
| --- | --- |
| weather hyderabad | Google search in the default browser |
| yt lofi music | YouTube search |
| reddit best games | Reddit search |
| ai explain gravity | Opens a ChatGPT prompt URL |
| g ai news | Forces a Google search |
| 25*48 or 1250 × 18% | Inline calculation |
| 100 USD to INR or ₹ 500 USD | Currency conversion |
| ip | Public IP after Enter |

## Run on Windows

1. Double-click **build.cmd** on a PC with the .NET Framework 4.8 compiler.
2. Open **bin/QuickGoogle.exe**. Only one instance runs at a time.
3. For automatic startup, press Win+R, enter **shell:startup** and place a shortcut to the executable there.

Right-click the magnifying glass to toggle suggestions or exit. To uninstall, exit the app, remove any startup shortcut and delete the build directory.

The overlay is designed for a centered, bottom taskbar on the primary display. It estimates the Start button position and may overlap other layouts. The source build uses the default executable icon.

## Network and privacy

Google suggestions are enabled on launch. Eligible input goes to Google after a 260 ms pause, even before Enter. Disable suggestions before typing sensitive information. Browser searches and prompts appear in URLs and may enter browser history.

Math runs locally. Currency calculations use a USD rate table from [ExchangeRate-API](https://www.exchangerate-api.com/) cached in memory for one hour. Rates are indicative. The ip command contacts [ipify](https://www.ipify.org/) on Enter.

## Checks

From PowerShell, run `./bin/QuickGoogle.exe --guide | Out-String` for four hover checks. All should print True. Run `./bin/QuickGoogle.exe --test | Out-String` to print sample URLs and calculations and check the currency and public IP services. This second check requires internet access.
