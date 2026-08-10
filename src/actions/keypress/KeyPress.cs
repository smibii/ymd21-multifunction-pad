using HidSharp;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using WindowsInput;
using WindowsInput.Native;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions.keypress
{
    internal class KeyPress : Action
    {
        public override ActionType Type => ActionType.KeyPress;

        public override string[] Args => ["keyName"];

        public override void Execute(
            HidStream stream,
            SerializableDeviceConfig config,
            string[] args)
        {
            if (args.Length == 0)
                return;

            string macro = args[0];

            string[] keyNames = Regex.Matches(
                    macro,
                    @"{!?[^}]+}|.",
                    RegexOptions.Singleline
                )
                .Select(m => m.Value)
                .ToArray();

            Send(keyNames);
        }

        private void Send(string[] keyNames)
        {
            List<MacroKey> macro = new();

            foreach (string name in keyNames)
            {
                macro.Add(GetMacro(name));
            }

            ExecuteMacro(macro);
        }

        private void ExecuteMacro(List<MacroKey> macro)
        {
            InputSimulator simulator = new();
            HashSet<VirtualKeyCode> pressedKeys = new();

            foreach (MacroKey key in macro)
            {
                if (key.Action == KeyAction.PressAndRelease && key.Name.Length == 1)
                {
                    SendCharacter(simulator, key.Name[0], pressedKeys);
                    continue;
                }

                VirtualKeyCode code = MapStringToKeyCode(key.Name);
                if (code == VirtualKeyCode.NONAME) continue;

                switch (key.Action)
                {
                    case KeyAction.PressOnly:
                        simulator.Keyboard.KeyDown(code);
                        pressedKeys.Add(code);
                        break;
                    case KeyAction.ReleaseOnly:
                        simulator.Keyboard.KeyUp(code);
                        pressedKeys.Remove(code);
                        break;
                    case KeyAction.PressAndRelease:
                        simulator.Keyboard.KeyPress(code);
                        break;
                }
            }

            foreach (VirtualKeyCode code in pressedKeys)
            {
                simulator.Keyboard.KeyUp(code);
            }
        }

        private static void SendCharacter(InputSimulator simulator, char character, HashSet<VirtualKeyCode> explicitlyPressed)
        {
            IntPtr keyboardLayout = GetKeyboardLayout(0);
            short result = VkKeyScanEx(character, keyboardLayout);

            if (result == -1)
            {
                simulator.Keyboard.TextEntry(character.ToString());
                return;
            }

            byte virtualKey = (byte)(result & 0xFF);
            byte modifiers = (byte)((result >> 8) & 0xFF);
            VirtualKeyCode key = (VirtualKeyCode)virtualKey;
            bool shift = (modifiers & 1) != 0;
            bool ctrl = (modifiers & 2) != 0;
            bool alt = (modifiers & 4) != 0;
            List<VirtualKeyCode> temporaryModifiers = new();

            if (shift) AddTemporaryModifier(simulator, VirtualKeyCode.SHIFT, explicitlyPressed, temporaryModifiers);
            if (ctrl) AddTemporaryModifier(simulator, VirtualKeyCode.CONTROL, explicitlyPressed, temporaryModifiers);
            if (alt) AddTemporaryModifier(simulator, VirtualKeyCode.MENU, explicitlyPressed, temporaryModifiers);

            simulator.Keyboard.KeyPress(key);

            for (int i = temporaryModifiers.Count - 1; i >= 0; i--)
            {
                simulator.Keyboard.KeyUp(temporaryModifiers[i]);
            }
        }

        private static void AddTemporaryModifier(InputSimulator simulator, VirtualKeyCode modifier,
                HashSet<VirtualKeyCode> explicitlyPressed, List<VirtualKeyCode> temporaryModifiers)
        {
            if (explicitlyPressed.Contains(modifier))return;
            simulator.Keyboard.KeyDown(modifier);
            temporaryModifiers.Add(modifier);
        }

        private static VirtualKeyCode MapStringToKeyCode(string name)
        {
            name = name.Trim();
            switch (name.ToLowerInvariant())
            {
                case "shift": case "lshift": return VirtualKeyCode.LSHIFT;
                case "rshift": return VirtualKeyCode.RSHIFT;
                case "ctrl": case "control": case "lctrl": case "lcontrol": return VirtualKeyCode.LCONTROL;
                case "rctrl": case "rcontrol": return VirtualKeyCode.RCONTROL;
                case "alt": case "lalt": return VirtualKeyCode.LMENU;
                case "ralt": case "altgr": return VirtualKeyCode.RMENU;
                case "esc": case "escape": return VirtualKeyCode.ESCAPE;
                case "enter": case "return": return VirtualKeyCode.RETURN;
                case "space": return VirtualKeyCode.SPACE;
                case "tab": return VirtualKeyCode.TAB;
                case "backspace": case "back": return VirtualKeyCode.BACK;
                case "delete": case "del": return VirtualKeyCode.DELETE;
                case "insert": case "ins": return VirtualKeyCode.INSERT;
                case "up": case "arrowup": return VirtualKeyCode.UP;
                case "down": case "arrowdown": return VirtualKeyCode.DOWN;
                case "left": case "arrowleft": return VirtualKeyCode.LEFT;
                case "right": case "arrowright": return VirtualKeyCode.RIGHT;
                case "pageup":
                case "pgup": return VirtualKeyCode.PRIOR;
                case "pagedown": case "pgdn": return VirtualKeyCode.NEXT;
                case "home": return VirtualKeyCode.HOME;
                case "end": return VirtualKeyCode.END;
                case "capslock": case "caps": return VirtualKeyCode.CAPITAL;
                case "numlock": return VirtualKeyCode.NUMLOCK;
                case "scrolllock": return VirtualKeyCode.SCROLL;
                case "f1": return VirtualKeyCode.F1;
                case "f2": return VirtualKeyCode.F2;
                case "f3": return VirtualKeyCode.F3;
                case "f4": return VirtualKeyCode.F4;
                case "f5": return VirtualKeyCode.F5;
                case "f6": return VirtualKeyCode.F6;
                case "f7": return VirtualKeyCode.F7;
                case "f8": return VirtualKeyCode.F8;
                case "f9": return VirtualKeyCode.F9;
                case "f10": return VirtualKeyCode.F10;
                case "f11": return VirtualKeyCode.F11;
                case "f12": return VirtualKeyCode.F12;
                case "f13": return VirtualKeyCode.F13;
                case "f14": return VirtualKeyCode.F14;
                case "f15": return VirtualKeyCode.F15;
                case "f16": return VirtualKeyCode.F16;
                case "f17": return VirtualKeyCode.F17;
                case "f18": return VirtualKeyCode.F18;
                case "f19": return VirtualKeyCode.F19;
                case "f20": return VirtualKeyCode.F20;
                case "f21": return VirtualKeyCode.F21;
                case "f22": return VirtualKeyCode.F22;
                case "f23": return VirtualKeyCode.F23;
                case "f24": return VirtualKeyCode.F24;
            }

            if (Enum.TryParse(name, true, out VirtualKeyCode directMatch))
                return directMatch;
            return VirtualKeyCode.NONAME;
        }

        private MacroKey GetMacro(string name)
        {
            MacroKey key = new();

            if (name.StartsWith("{") && name.EndsWith("}"))
            {
                string content =name.Substring(1, name.Length - 2);

                if (content.StartsWith("!"))
                {
                    key.Name = content.Substring(1);
                    key.Action = KeyAction.ReleaseOnly;
                }
                else
                {
                    key.Name = content;
                    key.Action = KeyAction.PressOnly;
                }
            }
            else
            {
                key.Name = name;
                key.Action = KeyAction.PressAndRelease;
            }

            return key;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr GetKeyboardLayout(
            uint idThread
        );

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern short VkKeyScanEx(
            char ch,
            IntPtr dwhkl
        );

        public enum KeyAction
        {
            PressAndRelease,
            PressOnly,
            ReleaseOnly
        }

        public class MacroKey
        {
            public string Name { get; set; } = "";
            public KeyAction Action { get; set; } = KeyAction.PressAndRelease;
        }
    }
}