using HidSharp;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions.functions
{
    internal class RGB : Action
    {
        public override ActionType Type => ActionType.Function;
        public override string[] Args => ["index","r","g","b"];

        public override void Execute(HidStream stream, SerializableDeviceConfig config, string[] args)
        {
            int index = int.Parse(args[0]);
            int r = int.Parse(args[1]);
            int g = int.Parse(args[2]);
            int b = int.Parse(args[3]);
            RGBHandler.RequestColor(stream, index, r, g, b);
        }
    }
}
