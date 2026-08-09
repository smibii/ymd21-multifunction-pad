using HidSharp;
using System.Text.RegularExpressions;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions
{
    internal class ActionHandler
    {
        public static void Process(HidStream stream, SerializableDeviceConfig config, string value)
        {
            Thread process = new Thread(() => ProcessThread(stream, config, value));
            process.Start();
        }

        private static void ProcessThread(HidStream stream, SerializableDeviceConfig config, string value)
        {
            string[] actions = value.Split("&");
            foreach (string action in actions)
            {
                if (IsFunction(action)) ProcessFunction(stream, config, action);
                else ActionRegistry.ExecuteAction(stream, config, "KeyPress", action);
            }
        }

        private static void ProcessFunction(HidStream stream, SerializableDeviceConfig config, string action)
        {
            Match nameMatch = Regex.Match(action, @"^[-a-zA-Z0-9_]+");
            Match paramMatch = Regex.Match(action, @"\((.+)\)$");
            if (!nameMatch.Success || !paramMatch.Success)
            {
                Console.WriteLine($"Couldn't fetch function name or param from {action}");
                return;
            }

            string name = nameMatch.Value;
            string parameters = paramMatch.Groups[1].Value;

            Console.WriteLine($"{name} {parameters}");

            if (!ActionRegistry.Exists(name) ||
                !ActionRegistry.GetAction(name)!.IsType(ActionType.Function))
            {
                Console.WriteLine($"Unknown function {name}");
                return;
            }

            ActionRegistry.ExecuteAction(stream, config, name, parameters);
        }
        
        private static bool IsFunction(string action)
        {
            return Regex.Matches(action, @"^[-a-zA-Z0-9_]+\([^)]*\)$").Count > 0;
        }
    }
}
