using HidSharp;
using System.Text.RegularExpressions;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions
{
    internal class ActionHandler
    {
        public static void Process(HidStream stream, SerializableDeviceConfig config, string[] actions)
        {
            foreach (string action in actions)
            {
                ProcessAction(stream, config, action);
            }
        }

        private static void ProcessAction(HidStream stream, SerializableDeviceConfig config, string action)
        {
            string name = action;
            string parameters = "";

            try
            {
                name = action.Substring(0, action.IndexOf('('));
                parameters = action.Substring(action.IndexOf('(') + 1, action.LastIndexOf(')') - action.IndexOf('(') - 1);
            }
            catch (Exception) { }

            if (IsFunction(action, name)) ActionRegistry.ExecuteAction(stream, config, name, parameters);
            else if (ActionRegistry.Exists("KeyPress")) ActionRegistry.ExecuteAction(stream, config, "KeyPress", name);
            else Console.WriteLine($"Unknown aciton {name}");
        }
        
        private static bool IsFunction(string action, string name)
        {
            return Regex.Matches(action, @"^.+\(.+\)$").Count > 0 &&
                ActionRegistry.Exists(name) &&
                ActionRegistry.GetAction(name)!.IsType(ActionType.Function);
        }
    }
}
