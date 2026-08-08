namespace ymd21_multifunction_pad.src
{
    internal class Manager
    {
        public static string BasePath = "./devices";
        private static List<Device> Devices = new List<Device>();

        public static void Load()
        {
            if (!Directory.Exists(BasePath)) Directory.CreateDirectory(BasePath);
            string[] configFiles = Directory.GetFiles(BasePath, "*.json");

            Console.WriteLine($"Found {configFiles.Length} device config files.");

            foreach (string path in configFiles)
            {
                Console.WriteLine($"Loading device config: {path}");
                Device device = new Device(path);
                Devices.Add(device);
            }
        }

        public static void Unload()
        {
            Devices.ForEach(device => device.Dismount());
            Devices.Clear();
        }

        public static void Tick()
        {
            Devices.ForEach(device => device.Tick());
        }
    }
}
