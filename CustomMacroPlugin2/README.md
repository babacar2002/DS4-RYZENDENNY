# CustomMacroPlugin2

This is an empty plugin template for creating your own custom macros.

## Getting Started

1. Add your macro classes to this project
2. Each macro should inherit from `CustomMacroBase.MacroBase`
3. Implement the required methods:
   - `Init()`: Initialize UI controls and settings
   - `UpdateState()`: Implement macro logic executed every frame

## Example

```csharp
using CustomMacroBase;
using CustomMacroBase.Helper.Attributes;

namespace CustomMacroPlugin2
{
    [SortIndex(300)]
    partial class MyCustomMacro : MacroBase
    {
        public override void Init()
        {
            MainGate.Text = "My Custom Macro";
            MainGate.Add(CreateTVN("Enable Feature"));
        }

        public override void UpdateState()
        {
            if (MainGate.Enable is false) { return; }
            
            if (MainGate[0].Enable)
            {
                // Your macro logic here
            }
        }
    }
}
```

## Building

Build in **Release | x64** configuration to generate the plugin DLL.
