using HidSharp;
using ymd21_multifunction_pad.src.actions;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src
{
    internal class Device
    {
        public SerializableDeviceConfig? config { get; private set; }
        public HidStream? stream { get; private set; }

        private string Path = "";
        private InteractionListener? listener;

        public Device(string path)
        {
            SerializableDeviceConfig? config = SerializableDeviceConfig.Deserialize(path);
            if (config == null) return;

            Path = path;
            this.config = config;

            listener = new InteractionListener();
            stream = listener.Connect(
                    config.ParseId(config.VendorId),
                    config.ParseId(config.ProductId)
                );

            listener.OnPress += OnPress;
            listener.OnRelease += OnRelease;
        }

        private void OnPress(int row, int column)
        {
            if (config == null || stream == null) return;
            MappingValue? value = config.GetKeyValue(row, column);

            if (value == null) return;
            string[] actions = value.Value.Split("&");
            ActionHandler.Process(this, actions);
        }

        private void OnRelease(int row, int column)
        {
            if (config == null) return;
            MappingValue? value = config.GetKeyValue(row, column);

            if (value != null)
                Console.WriteLine($"Key released at ({row}, {column}): {value.Value}");
            else
                Console.WriteLine($"Key released at ({row}, {column}): No mapping found.");
        }

        public void Dismount()
        {
            listener!.Stop();
            config!.Serialize(Path);
        }
    }
}
