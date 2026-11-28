# Third-party notices

ByteGPU's own code and content are licensed under the [PolyForm Strict License 1.0.0](LICENSE.md). The components below are not covered by that license; each stays under its own license, as listed.

## Bundled assets

| Component | License | License text |
| --- | --- | --- |
| Rajdhani font (Indian Type Foundry) | SIL Open Font License 1.1 | [Assets/Fonts/Rajdhani-OFL.txt](Assets/Fonts/Rajdhani-OFL.txt) |
| JetBrains Mono font (JetBrains) | SIL Open Font License 1.1 | [Assets/Fonts/JetBrainsMono-OFL.txt](Assets/Fonts/JetBrainsMono-OFL.txt) |
| Lucide icon font | ISC License | [Assets/Fonts/lucide-LICENSE.txt](Assets/Fonts/lucide-LICENSE.txt) |

## Libraries (restored from NuGet at build time)

| Package | License |
| --- | --- |
| Avalonia, Avalonia.Desktop, Avalonia.Themes.Fluent | MIT |
| Avalonia.Fonts.Inter (includes the Inter font, SIL Open Font License 1.1) | MIT |
| Silk.NET.OpenAL | MIT |
| Velopack (installer and auto-updater) | MIT |
| Silk.NET.OpenAL.Soft.Native (OpenAL Soft) | GNU LGPL 2.1 |

### OpenAL Soft

ByteGPU plays sound through [OpenAL Soft](https://openal-soft.org), which is licensed under the GNU Lesser General Public License, version 2.1. It ships as a separate, dynamically loaded library (`libopenal.so` on Linux, `soft_oal.dll` on Windows, `libopenal.dylib` on macOS). You may replace that library with your own build of OpenAL Soft. Nothing in ByteGPU's license restricts the rights the LGPL gives you for OpenAL Soft. Its source code is available at <https://github.com/kcat/openal-soft>.
