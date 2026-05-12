# Setup Guide
* Install the Microsoft Visual Studio 2019 or newer (Community Edition is fine)
* Install the latest .NET Framework and Core (VS Installer should let you do that, otherwise check [here](https://dotnet.microsoft.com/download/dotnet-framework) for Framework, and [here](https://dotnet.microsoft.com/download/dotnet-core) for Core)
* Install Editor Guidelines (https://marketplace.visualstudio.com/items?itemName=PaulHarrington.EditorGuidelinesPreview)
  * This is optional

# Download the game client
* This project was made using the 4.20 version of League game client. You need to have this version of the game if you want run in your machine

# Build the Solution
* Open the solution GameServer.sln on Visual Studio
* Be sure you have installed all the dependencies (SDK, etc).
  * Otherwise, click [here](https://dotnet.microsoft.com/en-us/download/dotnet/6.0) and install .NET Desktop Runtime 6.0.x -> Baixe o x86
* Set the project GameServerConsole as Startup Project
* Change the build setting to x86 (it's very important)
* Click the right button right in the solution and Build the Solution
* After building, go to the directory:
  * `GameServerConsole/bin/x86/Debug/Settings/GameServerSettings.json.`
  * Paste the client dir into settings: Example: `C:\\Games\\League 4.20\\RADS\\solutions\\lol_game_client_sln\\releases\\0.0.1.68\\deploy`


# License

This repository is under the [AGPL-3.0](LICENSE) license.
This repository is an independent project forked from https://github.com/LeagueSandbox
This essentially means that all changes that are made on top of this repository are required to be made public, regardless of where the code is being ran.
