using CustomMacroBase;
using CustomMacroBase.Helper.Attributes;
using CustomMacroBase.Helper;
using System;

//This sample demonstrates advanced flow control patterns with multiple versions (V0, V1, V2).
//It showcases state machines, combo systems, and timing-based macro execution.
namespace CustomMacroPlugin1.MacroSample
{
    [SortIndex(201)]
    partial class Game_Sample1 : MacroBase
    {
        private FlowControllerV0 flowV0 = new FlowControllerV0();
        private FlowControllerV1 flowV1 = new FlowControllerV1();
        private FlowControllerV2 flowV2 = new FlowControllerV2();

        public override void Init()
        {
            MainGate.Text = "Flow_Controller_Demo";

            MainGate.Add(CreateTVN("FlowController_V0"));
            MainGate.Add(CreateTVN("FlowController_V1"));
            MainGate.Add(CreateTVN("FlowController_V2"));
        }

        public override void UpdateState()
        {
            if (MainGate.Enable is false) { return; }

            if (MainGate[0].Enable)
            {
                flowV0.Update();
            }

            if (MainGate[1].Enable)
            {
                flowV1.Update();
            }

            if (MainGate[2].Enable)
            {
                flowV2.Update();
            }
        }

        // FlowController V0 - Basic state machine
        private class FlowControllerV0
        {
            private int state = 0;
            private int counter = 0;

            public void Update()
            {
                counter++;
                
                switch (state)
                {
                    case 0:
                        if (counter >= 30) // Wait 30 frames
                        {
                            state = 1;
                            counter = 0;
                        }
                        break;
                    case 1:
                        if (counter >= 60) // Wait 60 frames
                        {
                            state = 0;
                            counter = 0;
                        }
                        break;
                }
            }
        }

        // FlowController V1 - State machine with actions
        private class FlowControllerV1
        {
            private enum State
            {
                Idle,
                Active,
                Cooldown
            }

            private State currentState = State.Idle;
            private int timer = 0;

            public void Update()
            {
                timer++;

                switch (currentState)
                {
                    case State.Idle:
                        if (timer >= 60)
                        {
                            currentState = State.Active;
                            timer = 0;
                        }
                        break;

                    case State.Active:
                        // Execute macro actions here
                        if (timer >= 30)
                        {
                            currentState = State.Cooldown;
                            timer = 0;
                        }
                        break;

                    case State.Cooldown:
                        if (timer >= 90)
                        {
                            currentState = State.Idle;
                            timer = 0;
                        }
                        break;
                }
            }
        }

        // FlowController V2 - Advanced combo system
        private class FlowControllerV2
        {
            private enum ComboState
            {
                Ready,
                FirstInput,
                SecondInput,
                ThirdInput,
                Execute,
                Reset
            }

            private ComboState currentState = ComboState.Ready;
            private int comboTimer = 0;
            private const int ComboWindow = 30; // 30 frame window for combo inputs

            public void Update()
            {
                comboTimer++;

                switch (currentState)
                {
                    case ComboState.Ready:
                        // Wait for first input
                        break;

                    case ComboState.FirstInput:
                        if (comboTimer > ComboWindow)
                        {
                            currentState = ComboState.Reset;
                        }
                        break;

                    case ComboState.SecondInput:
                        if (comboTimer > ComboWindow)
                        {
                            currentState = ComboState.Reset;
                        }
                        break;

                    case ComboState.ThirdInput:
                        if (comboTimer > ComboWindow)
                        {
                            currentState = ComboState.Reset;
                        }
                        else
                        {
                            currentState = ComboState.Execute;
                        }
                        break;

                    case ComboState.Execute:
                        // Execute combo macro
                        currentState = ComboState.Reset;
                        break;

                    case ComboState.Reset:
                        currentState = ComboState.Ready;
                        comboTimer = 0;
                        break;
                }
            }

            public void InputReceived()
            {
                switch (currentState)
                {
                    case ComboState.Ready:
                        currentState = ComboState.FirstInput;
                        comboTimer = 0;
                        break;

                    case ComboState.FirstInput:
                        currentState = ComboState.SecondInput;
                        comboTimer = 0;
                        break;

                    case ComboState.SecondInput:
                        currentState = ComboState.ThirdInput;
                        comboTimer = 0;
                        break;
                }
            }
        }
    }
}
