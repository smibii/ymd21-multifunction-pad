using System.Text.RegularExpressions;

namespace ymd21_multifunction_pad.src.actions
{
    internal class ActionHandler
    {
        public static void Process(Device device, string[] actions)
        {
            foreach (string action in actions)
            {
                ProcessAction(device, action);
            }
        }

        private static void ProcessAction(Device device, string action)
        {
            string name = action;
            string parameters = "";

            try
            {
                name = action.Substring(0, action.IndexOf('('));
                parameters = action.Substring(action.IndexOf('(') + 1, action.LastIndexOf(')') - action.IndexOf('(') - 1);
            }
            catch (Exception) { }

            if (IsFunction(action, name)) ActionRegistry.ExecuteAction(device, name, parameters);
            else if (ActionRegistry.Exists("KeyPress")) ActionRegistry.ExecuteAction(device, "KeyPress", name);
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
