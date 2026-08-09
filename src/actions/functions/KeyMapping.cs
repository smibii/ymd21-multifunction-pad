using HidSharp;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions.functions
{
    internal class KeyMapping : Action
    {
        public override ActionType Type => ActionType.Function;
        public override string[] Args => ["index"];

        public override void Execute(HidStream stream, SerializableDeviceConfig config, string[] args)
        {
            int index = int.Parse(args[0]);
            config.CurrentKeyMapping = index;
        }
    }
}
