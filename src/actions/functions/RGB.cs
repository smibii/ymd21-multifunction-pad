namespace ymd21_multifunction_pad.src.actions.functions
{
    internal class RGB : Action
    {
        public override ActionType Type => ActionType.Function;
        public override string[] Args => ["index","r","g","b"];

        public override void Execute(Device device, string[] args)
        {
            int index = int.Parse(args[0]);
            int r = int.Parse(args[1]);
            int g = int.Parse(args[2]);
            int b = int.Parse(args[3]);

            Console.WriteLine($"{index} {r} {g} {b}");

            RGBHandler.RequestColor(device.stream!, index, r, g, b);
        }
    }
}
