using HidSharp;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions.functions
{
    internal class RGBSolid : Action
    {
        public override ActionType Type => ActionType.Function;
        public override string[] Args => ["r", "g", "b"];

        public override void Execute(HidStream stream, SerializableDeviceConfig config, string[] args)
        {
            int r = int.Parse(args[0]);
            int g = int.Parse(args[1]);
            int b = int.Parse(args[2]);
            RGBHandler.RequestSolidColor(stream, r, g, b);
        }
    }
}
