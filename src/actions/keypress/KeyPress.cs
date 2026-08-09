using HidSharp;
using System.Text.RegularExpressions;
using WindowsInput;
using WindowsInput.Native;
using ymd21_multifunction_pad.src.actions.helper;
using ymd21_multifunction_pad.src.structures;
using static ymd21_multifunction_pad.src.actions.keypress.KeyPress;

namespace ymd21_multifunction_pad.src.actions.keypress
{

    internal class KeyPress : Action
    {
        public override ActionType Type => ActionType.KeyPress;
        public override string[] Args => ["keyName"];
        public override void Execute(HidStream stream, SerializableDeviceConfig config, string[] args)
        {
            string[] keyNames = Regex.Matches(args[0], @"{!?[^}]+}|.")
                       .Select(m => m.Value)
                       .ToArray();
            Send(keyNames);
        }

        private void Send(string[] keyNames)
        {
            List<MacroKey> macro = new List<MacroKey>();

            foreach (string name in keyNames)
            {
                macro.Add(GetMacro(name));
            }

            foreach (var key in macro)
            {
                Console.WriteLine($"Key: {key.Name,-10} Action: {key.Action}");
            }

            ExecuteMacro(macro);
        }

        private void ExecuteMacro(List<MacroKey> macro)
        {
            InputSimulator simulator = new InputSimulator();
            List<VirtualKeyCode> pressedKeys = new();

            foreach (MacroKey key in macro)
            {
                VirtualKeyCode code = MapStringToKeyCode(key.Name);
                if (code == VirtualKeyCode.NONAME) continue;

                switch (key.Action)
                {
                    case KeyAction.PressOnly:
                        simulator.Keyboard.KeyDown(code);
                        Console.WriteLine($"Down {key.Name}");
                        if (!pressedKeys.Contains(code)) pressedKeys.Add(code);
                        break;

                    case KeyAction.ReleaseOnly:
                        simulator.Keyboard.KeyUp(code);
                        Console.WriteLine($"Up {key.Name}");
                        if (!pressedKeys.Contains(code)) pressedKeys.Remove(code);
                        break;

                    case KeyAction.PressAndRelease:
                        simulator.Keyboard.KeyPress(code);
                        Console.WriteLine($"Press {key.Name}");
                        break;
                }
            }

            foreach (VirtualKeyCode code in pressedKeys)
                simulator.Keyboard.KeyUp(code);
        }

        private static VirtualKeyCode MapStringToKeyCode(string name)
        {
            switch (name.Trim().ToLower())
            {
                case "shift": return VirtualKeyCode.SHIFT;
                case "ctrl": case "control": return VirtualKeyCode.CONTROL;
                case "alt": return VirtualKeyCode.MENU;
                case "enter": case "return": return VirtualKeyCode.RETURN;
                case "space": return VirtualKeyCode.SPACE;
                case "tab": return VirtualKeyCode.TAB;
                case "backspace": return VirtualKeyCode.BACK;
                case "pageup": case "pgup": return VirtualKeyCode.PRIOR;
                case "pagedown": case "pgdn": return VirtualKeyCode.NEXT;
                case "up": return VirtualKeyCode.UP;
                case "down": return VirtualKeyCode.DOWN;

                default:
                    if (name.Length == 1)
                    {
                        char c = char.ToUpper(name[0]);
                        if (c >= 'A' && c <= 'Z') return (VirtualKeyCode)Enum.Parse(typeof(VirtualKeyCode), "VK_" + c);
                        if (c >= '0' && c <= '9') return (VirtualKeyCode)Enum.Parse(typeof(VirtualKeyCode), "VK_" + c);
                    }
                    if (Enum.TryParse(name, true, out VirtualKeyCode directMatch)) return directMatch;
                    return VirtualKeyCode.NONAME;
            }
        }

        private MacroKey GetMacro(string name)
        {
            MacroKey key = new MacroKey();
            if (name.StartsWith("{") && name.EndsWith("}"))
            {
                string content = name.Trim('{', '}');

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

        public enum KeyAction { PressAndRelease, PressOnly, ReleaseOnly }

        public class MacroKey
        {
            public string Name { get; set; } = "";
            public KeyAction Action { get; set; } = KeyAction.PressAndRelease;
        }
    }
}
