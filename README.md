# Auto Clicker

A simple Windows Forms auto clicker application built with C# and .NET Framework 4.8.1.

## Features

- **Customizable Click Interval**: Set click intervals using hours, minutes, seconds, and milliseconds
- **Left/Right Click Support**: Choose between left or right mouse button clicks
- **Global Hotkey**: Toggle clicking on/off with F6 key from anywhere
- **Click Counter**: Tracks the total number of clicks performed
- **Visual Status Indicator**: Clear status display showing when the auto clicker is running or stopped

## Requirements

- Windows OS
- .NET Framework 4.8.1 or higher
- Visual Studio 2022 (for building from source)

## Building

To build the project:

```bash
msbuild "auto clicker.sln" /p:Configuration=Release /p:Platform=AnyCPU
```

Or open the solution in Visual Studio and build using the IDE.

## Usage

1. Launch the application
2. Select the mouse button type (Left Click or Right Click)
3. Set your desired click interval using the time controls
4. Click the "Start" button or press F6 to begin auto-clicking
5. Press F6 or click "Stop" to halt the auto clicker
6. Use the "Reset" button to reset the click counter

## Controls

- **Start/Stop Button**: Toggle the auto clicker on/off
- **F6 Hotkey**: Global hotkey to start/stop clicking from anywhere
- **Click Type**: Radio buttons to select left or right click
- **Time Interval**: Numeric inputs for hours, minutes, seconds, and milliseconds
- **Reset Button**: Reset the click counter to zero

## Technical Details

- Built with Windows Forms
- Uses Win32 API (`user32.dll`) for mouse event simulation
- Implements global hotkey registration for F6 key
- Timer-based click execution

## License

This project is provided as-is for educational purposes.

## Disclaimer

This tool is intended for legitimate automation tasks. Use responsibly and in accordance with the terms of service of any applications or games you use it with.
