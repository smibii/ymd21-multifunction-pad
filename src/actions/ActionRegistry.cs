using HidSharp;
using ymd21_multifunction_pad.src.actions.functions;
using ymd21_multifunction_pad.src.actions.keypress;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions
{
    internal class ActionRegistry
    {
        private static Dictionary<string, Action> Actions = new();

        public static void Register()
        {
            new RGB().Register();
            new RGBFill().Register();
            new RGBSolid().Register();
            new KeyMapping().Register();
            new LightMapping().Register();
            new Mapping().Register();
            new Run().Register();
            new Delay().Register();
            new KeyPress().Register();
        }

        public static void Register(Action action)
        {
            if (Actions.ContainsKey(action.Name)) return;
            Console.WriteLine($"({Actions.Count}) Registering action {action.Name} with {action.ArgsCount} needed arguments");
            Actions.Add(action.Name, action);
        }

        public static Action? GetAction(string name)
        {
            if (Exists(name))
            {
                return Actions[name];
            }
            return null;
        }

        public static bool Exists(string name)
        {
            return Actions.ContainsKey(name);
        }

        public static void ExecuteAction(HidStream stream, SerializableDeviceConfig config, string name, string parameters)
        {
            Action? action = GetAction(name);
            if (action == null)
            {
                Console.WriteLine($"Invalid action name {name}");
                return;
            }
            
            string[] args = action.Type == ActionType.Function ? parameters.Split(",") : [parameters];
            if (action.ArgsCount != args.Length)
            {
                Console.WriteLine($"Arguments out of range!\nRecieved {args.Length} arguments: {parameters}\nRequires {action.ArgsCount} arguments!\n{String.Join(", ", action.Args)}");
                return;
            }

            try
            {
                action.Execute(stream, config, args);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error while trying to execute action {name}\n{e.Message}");
                Console.WriteLine($"Requires {action.ArgsCount} arguments!\n{String.Join(", ", action.Args)}");
            }
        }
    }
}
