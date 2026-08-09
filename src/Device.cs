using HidSharp;
using System.Diagnostics;
using System.IO;
using ymd21_multifunction_pad.src.actions;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src
{
    internal class Device
    {
        public string Path = "";
        private HidStream? stream;
        private SerializableDeviceConfig? config;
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

        public void Reload()
        {
            if (Path == "") return;

            listener?.Stop();
            SerializableDeviceConfig? config = SerializableDeviceConfig.Deserialize(Path);
            if (config == null) return;

            Console.WriteLine($"Reloading device {config!.VendorId:X4} {config!.ProductId:X4} with config {Path}!\"");
            if (this.config != null)
            {
                config.CurrentKeyMapping = this.config.CurrentKeyMapping;
                config.CurrentLightMapping = this.config.CurrentLightMapping;
            }
            this.config = config;
            this.config.LoadDefaultKeyMappings = !this.config.LoadDefaultKeyMappings;
            this.config.LoadDefaultLightMappings = !this.config.LoadDefaultLightMappings;

            listener?.Connect(
                config.ParseId(config.VendorId),
                config.ParseId(config.ProductId)
            );

            this.config.LoadDefaultKeyMappings = !this.config.LoadDefaultKeyMappings;
            this.config.LoadDefaultLightMappings = !this.config.LoadDefaultLightMappings;
        }

        public void Tick()
        {
            listener?.Tick();
        }

        private void OnPress(int row, int column)
        {
            if (config == null || stream == null) return;
            MappingValue? value = config.GetKeyValue(row, column);

            if (value == null) return;
            string[] actions = value.Value.Split("&");
            ActionHandler.Process(stream, config, actions);
        }

        private void OnConnect(HidStream stream)
        {
            Console.WriteLine($"Connected to {config!.VendorId:X4} {config!.ProductId:X4} with config {Path}!");
            this.stream = stream;
            if (this.config.LoadDefaultKeyMappings) this.config.CurrentKeyMapping = this.config.DefaultKeyMapping;
            if (this.config.LoadDefaultLightMappings) RGBHandler.RenderMapping(stream, config!.LightMappings[config.CurrentLightMapping]);
        }

        public void Dismount()
        {
            Dismount(true);
        }

        public void Dismount(bool serialize)
        {
            listener?.Stop();
            if (serialize) config?.Serialize(Path);
        }
    }
}
