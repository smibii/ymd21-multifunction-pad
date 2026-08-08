namespace ymd21_multifunction_pad.src.actions.functions
{
    internal class RGBSolid : Action
    {
        public override ActionType Type => ActionType.Function;
        public override string[] Args => ["r", "g", "b"];

        public override void Execute(Device device, string[] args)
        {
            int r = int.Parse(args[0]);
            int g = int.Parse(args[1]);
            int b = int.Parse(args[2]);
            RGBHandler.RequestSolidColor(device.stream!, r, g, b);
        }
    }
}
