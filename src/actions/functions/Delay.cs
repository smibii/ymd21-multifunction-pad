using HidSharp;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions.functions
{
    internal class Delay : Action
    {
        public override ActionType Type => ActionType.Function;
        public override string[] Args => ["timeout"];

        public override void Execute(HidStream stream, SerializableDeviceConfig config, string[] args)
        {
            int ms = int.Parse(args[0]);
            Thread.Sleep(ms);
        }
    }
}
