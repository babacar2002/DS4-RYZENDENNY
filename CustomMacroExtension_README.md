# CustomMacroExtension System Overview

## Introduction

The CustomMacroExtension system is a plugin architecture for DS4Windows that allows developers to create custom macro functionality for game controllers.

## Project Structure

```
CustomMacroExtension.sln                   # Main solution file for all macro plugins
├── CustomMacroPlugin1/                    # Sample plugin with examples
│   ├── CustomMacroPlugin1.csproj
│   ├── README.md
│   └── MacroSample/
│       ├── Game_Sample0.cs                # Basic toggle button example
│       ├── Game_Sample1.cs                # Flow controller examples (V0, V1, V2)
│       └── Game_Sample2.cs                # UI controls (Slider, ComboBox)
├── CustomMacroPlugin2/                    # Empty plugin template
│   ├── CustomMacroPlugin2.csproj
│   └── README.md
├── CustomMacroPluginGamepadMixer/         # Gamepad mixing plugin
│   ├── CustomMacroPluginGamepadMixer.csproj
│   └── README.md
├── CustomMacroPluginTouchPadMapper/       # Touchpad mapping plugin
│   ├── CustomMacroPluginTouchPadMapper.csproj
│   └── README.md
└── SharedLibs/                            # Shared utilities library
    ├── SharedLibs.csproj
    └── README.md
```

## Technical Details

### Target Framework
- .NET 5.0 Windows (net5.0-windows)
- WPF enabled
- C# 9.0 language features
- Nullable reference types enabled
- Unsafe code blocks allowed

### Build Configuration
- Platform: x64
- Configuration: Debug | Release
- Output: `bin\x64\Release\`

### Dependencies
All macro plugins depend on `CustomMacroBase.dll` which should be present in:
```
..\DS4Windows\bin\x64\Release\net5.0-windows\CustomMacroBase.dll
```

## Creating Custom Macros

### Basic Template

```csharp
using CustomMacroBase;
using CustomMacroBase.Helper.Attributes;

namespace YourNamespace
{
    [SortIndex(N)]  // Controls display order in UI
    partial class YourMacro : MacroBase
    {
        public override void Init()
        {
            // Initialize UI controls
            MainGate.Text = "Your Macro Name";
            MainGate.Add(CreateTVN("Toggle Option 1"));
        }

        public override void UpdateState()
        {
            // Called every frame
            if (MainGate.Enable is false) { return; }
            
            if (MainGate[0].Enable)
            {
                // Your macro logic here
            }
        }
    }
}
```

### Key Components

1. **MainGate**: Main toggle control for your macro
2. **CreateTVN()**: Creates toggle button controls
3. **SortIndex**: Attribute to control display order
4. **UpdateState()**: Main execution loop, called every frame
5. **Init()**: One-time initialization

## Building and Deployment

### Build Steps

1. Open `CustomMacroExtension.sln` in Visual Studio
2. Select **Release | x64** configuration
3. Build the solution
4. Plugin DLLs will be generated in each project's `bin\x64\Release\` folder

### Running

1. Build DS4Windows main project in Release | x64
2. Build CustomMacroExtension plugins
3. Launch DS4Windows.exe
4. Macro controls will appear in the left sidebar

## Sample Implementations

### Sample 0: Basic Toggle Buttons
Demonstrates adding simple toggle buttons to the UI without complex logic.

### Sample 1: Flow Controllers
Three versions of flow control implementations:
- **V0**: Basic state machine with frame counters
- **V1**: State machine with idle, active, and cooldown states
- **V2**: Advanced combo system with input timing windows

### Sample 2: UI Controls
Demonstrates slider and combobox integration for configurable macros:
- Slider controls for timing/intensity
- ComboBox for mode selection
- Combined control usage

## License

CustomMacroExtension is licensed under GNU GPL v3.
See `CustomMacroExtension_LICENSE.txt` for full license text.

## Contributing

To contribute new macro plugins:

1. Create a new project in the `CustomMacroExtension.sln`
2. Follow the project structure of existing plugins
3. Reference `CustomMacroBase.dll`
4. Implement macros following the template above
5. Test with DS4Windows
6. Submit for review

## Support

For issues or questions about CustomMacroExtension:
- Check individual project README files
- Review sample implementations in CustomMacroPlugin1
- Refer to main DS4Windows documentation

## Version Information

- Initial release: Integrated with DS4Windows
- Target DS4Windows version: 3.3.3+
- .NET version: 5.0
