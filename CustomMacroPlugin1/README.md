# CustomMacroPlugin1

This plugin contains sample macro implementations demonstrating the CustomMacroExtension framework.

## Samples Included

### Game_Sample0.cs
Basic toggle button demonstration showing how to add UI controls without complex macro logic.

### Game_Sample1.cs
Advanced flow control patterns with three different FlowController implementations:
- **FlowControllerV0**: Basic state machine with frame-based timing
- **FlowControllerV1**: State machine with actions and cooldowns
- **FlowControllerV2**: Advanced combo system with input windows

### Game_Sample2.cs
UI controls demonstration including:
- Slider controls for timing and intensity adjustment
- ComboBox controls for mode selection
- Combined control usage examples

## Development

To create your own macros:
1. Create a new class inheriting from `MacroBase`
2. Override `Init()` to set up your UI controls
3. Override `UpdateState()` to implement your macro logic
4. Use `[SortIndex(N)]` attribute to control display order

## Building

Build in **Release | x64** configuration to generate the plugin DLL.
The output will be placed in `bin\x64\Release\`.
