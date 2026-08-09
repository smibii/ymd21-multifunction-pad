using System.IO;

namespace ymd21_multifunction_pad.src
{
    internal class Manager
    {
        private static string BasePath = "./devices";
        private static List<Device> Devices = new List<Device>();
        private static Dictionary<string, DateTime> DeviceConfigFiles = new();
        private static Dictionary<string, DateTime> LastDeviceConfigFiles = new();

        public static void Load()
        {
            Load(false);
        }

        public static void Load(bool isReload)
        {
            if (!Directory.Exists(BasePath)) Directory.CreateDirectory(BasePath);
            string[] configFiles = Directory.GetFiles(BasePath, "*.json");

            foreach (string path in configFiles)
            {
                DateTime lastWriteTime = File.GetLastWriteTime(path);
                DeviceConfigFiles[path] = lastWriteTime;
            }

            RegisterConfigs(isReload);
        }

        private static void RegisterConfigs(bool isReload)
        {
            foreach (string path in DeviceConfigFiles.Keys)
            {
                DateTime lastWriteTime = DeviceConfigFiles[path];
                bool isNew = !LastDeviceConfigFiles.ContainsKey(path);
                bool hasChanged = !isNew && !LastDeviceConfigFiles[path].Equals(lastWriteTime);
                if (!isNew && !hasChanged) return;

                Console.WriteLine($"\"{path}\" - New device config");
                Console.WriteLine($"- Is New     : {isNew}");
                Console.WriteLine($"- Was changed: {hasChanged}");

                LastDeviceConfigFiles[path] = lastWriteTime;
                if (!isReload)
                {
                    Device device = new Device(path);
                    Devices.Add(device);
                }
                else
                {
                    Device? device = Devices.SingleOrDefault(d => d.Path == path);
                    if (device == null) return;
                    device.Reload();
                }
            }
        }

        public static void Unload()
        {
            Devices.ForEach(device => device.Dismount());
            Devices.Clear();
            DeviceConfigFiles.Clear();
        }

        public static void Tick()
        {
            Load(true);
            Devices.ForEach(device => device.Tick());
        }
    }
}
