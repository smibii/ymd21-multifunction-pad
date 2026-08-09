using HidSharp;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions.functions
{
    internal class Mapping : Action
    {
        public override ActionType Type => ActionType.Function;
        public override string[] Args => ["keyIndex", "lightIndex"];

        public override void Execute(HidStream stream, SerializableDeviceConfig config, string[] args)
        {
            int keyIndex = int.Parse(args[0]);
            int lightIndex = int.Parse(args[1]);
            config.CurrentKeyMapping = keyIndex;
            config.CurrentLightMapping = lightIndex;
            RGBHandler.RenderMapping(stream, config);
        }
    }
}
