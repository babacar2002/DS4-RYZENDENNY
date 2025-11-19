using CustomMacroBase;
using CustomMacroBase.Helper.Attributes;
using CustomMacroBase.Helper;
using System;
using System.Collections.Generic;

//This sample demonstrates UI controls integration: Sliders and ComboBoxes.
//It shows how to create interactive controls for macro configuration.
namespace CustomMacroPlugin1.MacroSample
{
    [SortIndex(202)]
    partial class Game_Sample2 : MacroBase
    {
        private int sliderValue1 = 50;
        private int sliderValue2 = 75;
        private string selectedOption = "Option1";
        private int executionCounter = 0;

        public override void Init()
        {
            MainGate.Text = "UI_Controls_Demo";

            // Add toggle buttons
            MainGate.Add(CreateTVN("Enable_Slider_Control"));
            MainGate.Add(CreateTVN("Enable_ComboBox_Control"));
            MainGate.Add(CreateTVN("Enable_Combined_Mode"));

            // Note: In a real implementation, sliders and comboboxes would be created
            // using the CustomMacroBase framework's UI helper methods
            // Example: CreateSlider("Speed", 0, 100, 50)
            // Example: CreateComboBox("Mode", new[] { "Fast", "Normal", "Slow" })
        }

        public override void UpdateState()
        {
            if (MainGate.Enable is false) { return; }

            executionCounter++;

            // Slider Control Demo
            if (MainGate[0].Enable)
            {
                // Use slider value to control macro timing or intensity
                int delayFrames = sliderValue1;
                
                if (executionCounter % delayFrames == 0)
                {
                    // Execute macro action based on slider timing
                    ExecuteSliderBasedAction();
                }
            }

            // ComboBox Control Demo
            if (MainGate[1].Enable)
            {
                // Execute different macro based on selected option
                switch (selectedOption)
                {
                    case "Option1":
                        ExecuteOption1Macro();
                        break;
                    case "Option2":
                        ExecuteOption2Macro();
                        break;
                    case "Option3":
                        ExecuteOption3Macro();
                        break;
                }
            }

            // Combined Mode Demo
            if (MainGate[2].Enable)
            {
                // Combine slider and combobox values for advanced control
                int intensity = sliderValue2;
                ExecuteCombinedMacro(selectedOption, intensity);
            }
        }

        private void ExecuteSliderBasedAction()
        {
            // Slider-controlled macro implementation
            // The slider value (sliderValue1) controls the frequency or intensity
        }

        private void ExecuteOption1Macro()
        {
            // ComboBox Option 1 macro implementation
        }

        private void ExecuteOption2Macro()
        {
            // ComboBox Option 2 macro implementation
        }

        private void ExecuteOption3Macro()
        {
            // ComboBox Option 3 macro implementation
        }

        private void ExecuteCombinedMacro(string mode, int intensity)
        {
            // Combined macro implementation using both controls
            // mode: selected from combobox
            // intensity: value from slider
        }

        // Configuration helper classes
        private class SliderConfig
        {
            public string Name { get; set; } = string.Empty;
            public int MinValue { get; set; }
            public int MaxValue { get; set; }
            public int DefaultValue { get; set; }
            public int CurrentValue { get; set; }

            public SliderConfig(string name, int min, int max, int defaultVal)
            {
                Name = name;
                MinValue = min;
                MaxValue = max;
                DefaultValue = defaultVal;
                CurrentValue = defaultVal;
            }
        }

        private class ComboBoxConfig
        {
            public string Name { get; set; } = string.Empty;
            public List<string> Options { get; set; } = new List<string>();
            public string SelectedOption { get; set; } = string.Empty;

            public ComboBoxConfig(string name, string[] options, string defaultOption)
            {
                Name = name;
                Options = new List<string>(options);
                SelectedOption = defaultOption;
            }
        }
    }
}
