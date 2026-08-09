using System.Text.Json;

namespace ymd21_multifunction_pad.src.structures
{
    internal class SerializableDeviceConfig
    {
        public string VendorId { get; set; } = "";
        public string ProductId { get; set; } = "";
        public bool LoadDefaultKeyMappings { get; set; }
        public bool LoadDefaultLightMappings { get; set; }
        public int[] KeyMatrix { get; set; } = [];
        public int[] LightMatrix { get; set; } = [];
        public string[][] KeyMappings { get; set; } = [[]];
        public string[][] LightMappings { get; set; } = [[]];
        public int CurrentKeyMapping { get; set; }
        public int CurrentLightMapping { get; set; }
        public int DefaultKeyMapping { get; set; }
        public int DefaultLightMapping { get; set; }

        public MappingValue? GetKeyValue(int row, int column)
        {
            string[] mappings = KeyMappings[CurrentKeyMapping];
            for (int i = 0; i < mappings.Length; i++)
            {
                string mapping = mappings[i];
                string[] parts = mapping.Split(';');
                int mappingRow = int.Parse(parts[0]);
                int mappingColumn = int.Parse(parts[1]);
                string mappingValue = parts[2];

                if (mappingRow != row || mappingColumn != column) continue;
                return new MappingValue
                {
                    Row = mappingRow,
                    Column = mappingColumn,
                    Value = mappingValue
                };
            }
            return null;
        }

        public MappingValue? GetLightValue(int row, int column)
        {
            string[] mappings = LightMappings[CurrentLightMapping];
            for (int i = 0; i < mappings.Length; i++)
            {
                string mapping = mappings[i];
                string[] parts = mapping.Split(';');
                int mappingRow = int.Parse(parts[0]);
                int mappingColumn = int.Parse(parts[1]);
                string mappingValue = parts[2];

                if (mappingRow == row && mappingColumn == column) continue;
                return new MappingValue
                {
                    Row = mappingRow,
                    Column = mappingColumn,
                    Value = mappingValue
                };
            }
            return null;
        }

        public void SetKeyValue(int row, int column, string value)
        {
            string[] mappings = KeyMappings[CurrentKeyMapping];
            for (int i = 0; i < mappings.Length; i++)
            {
                string mapping = mappings[i];
                string[] parts = mapping.Split(';');
                int mappingRow = int.Parse(parts[0]);
                int mappingColumn = int.Parse(parts[1]);
                if (mappingRow == row && mappingColumn == column)
                {
                    KeyMappings[CurrentKeyMapping][i] = $"{row};{column};{value}";
                    return;
                }
            }
        }

        public void SetLightValue(int row, int column, string value)
        {
            string[] mappings = LightMappings[CurrentLightMapping];
            for (int i = 0; i < mappings.Length; i++)
            {
                string mapping = mappings[i];
                string[] parts = mapping.Split(';');
                int mappingRow = int.Parse(parts[0]);
                int mappingColumn = int.Parse(parts[1]);
                if (mappingRow == row && mappingColumn == column)
                {
                    LightMappings[CurrentLightMapping][i] = $"{row};{column};{value}";
                    return;
                }
            }
        }

        public int ParseId(string value)
        {
            value = value.Trim();

            if (value.StartsWith("0x"))
                value = value[2..];

            return Convert.ToInt32(value, 16);
        }

        public string ToHex(int value)
        {
            return $"0x{value:X4}";
        }

        public static SerializableDeviceConfig? Deserialize(string path)
        {
            try
            {
                string json = File.ReadAllText(path);
                SerializableDeviceConfig? config = JsonSerializer.Deserialize<SerializableDeviceConfig>(json);
                if (config == null) return null;

                if (config.LoadDefaultKeyMappings) config.CurrentKeyMapping = config.DefaultKeyMapping;
                if (config.LoadDefaultLightMappings) config.CurrentLightMapping = config.DefaultLightMapping;

                return config;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public void Serialize(string path)
        {
            string json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
    }
}
