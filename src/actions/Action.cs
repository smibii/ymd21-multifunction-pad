using HidSharp;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions
{
    internal abstract class Action
    {
        public string Name
        {
            get
            {
                return GetType().Name.ToString();
            }
        }

        public abstract ActionType Type { get; }
        public abstract string[] Args { get; }

        public int ArgsCount
        { 
            get
            {
                return Args.Length;
            }
        }

        public abstract void Execute(HidStream stream, SerializableDeviceConfig config, string[] args);

        public bool IsType(ActionType type)
        {
            return Type == type;
        }

        public void Register()
        {
            ActionRegistry.Register(this);
        }
    }

    internal enum ActionType
    {
        Function,
        KeyPress
    }
}
