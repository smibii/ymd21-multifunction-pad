using HidSharp;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions.functions
{
    internal class RGBFill : Action
    {
        public override ActionType Type => ActionType.Function;
        public override string[] Args => ["start", "end", "r", "g", "b"];

        public override void Execute(HidStream stream, SerializableDeviceConfig config, string[] args)
        {
            int start = int.Parse(args[0]);
            int end = int.Parse(args[1]);
            int r = int.Parse(args[2]);
            int g = int.Parse(args[3]);
            int b = int.Parse(args[4]);
            RGBHandler.RequestFillColor(stream, start, end, r, g, b);
        }
    }
}
