using HidSharp;
using ymd21_multifunction_pad.src.actions;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src
{
    internal class Device
    {
        public HidStream? stream { get; private set; }
        public SerializableDeviceConfig? config { get; private set; }

        private string Path = "";
        private InteractionListener? listener;

        public Device(string path)
        {
            SerializableDeviceConfig? config = SerializableDeviceConfig.Deserialize(path);
            if (config == null) return;

            Path = path;
            this.config = config;

            listener = new InteractionListener();

            listener.OnPress += OnPress;
            listener.OnConnect += OnConnect;

            listener.Connect(
                    config.ParseId(config.VendorId),
                    config.ParseId(config.ProductId)
                );
        }

        public void Tick()
        {
            listener!.Tick();
        }

        private void OnPress(int row, int column)
        {
            if (config == null || stream == null) return;
            MappingValue? value = config.GetKeyValue(row, column);

            if (value == null) return;
            string[] actions = value.Value.Split("&");
            ActionHandler.Process(this, actions);
        }

        private void OnConnect(HidStream stream)
        {
            Console.WriteLine($"Connected to {config!.VendorId:X4} {config!.ProductId:X4} with config {Path}!");
            this.stream = stream;
            RGBHandler.RenderMapping(stream, config!.LightMappings[config.CurrentLightMapping]);
        }

        public void Dismount()
        {
            listener!.Stop();
            config!.Serialize(Path);
        }
    }
}
