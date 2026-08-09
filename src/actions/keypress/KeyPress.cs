using HidSharp;
using WindowsInput;
using WindowsInput.Native;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions.keypress
{
    internal class Input
    {
        private static InputSimulator sim = new InputSimulator();
        public static IKeyboardSimulator Keyboard
        {
            get
            {
                return sim.Keyboard;
            }
        }

        public static bool TryGetKeyCode(string name, out VirtualKeyCode key)
        {
            name = name.Trim().ToUpperInvariant();

            if (Enum.TryParse($"VK_{name}", true, out key))
                return true;

            if (Enum.TryParse(name, true, out key))
                return true;

            key = default;
            return false;
        }
    }

    internal class KeyPress : Action
    {
        public override ActionType Type => ActionType.KeyPress;
        public override string[] Args => ["keyName"];
        public override void Execute(HidStream stream, SerializableDeviceConfig config, string[] args)
        {
            string keyName = args[0].ToUpper();
            if (!Input.TryGetKeyCode(keyName, out VirtualKeyCode key)) return;
            Input.Keyboard.KeyPress(key);
        }
    }
}
