using HidSharp;
using System;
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
            bool isAction = false;

            foreach (string action in actions)
            {
                if (IsIfStatement(action)) ProcessIfStatement(stream, config, action, out isAction);
                else if (IsWhileLoop(action)) ProcessWhileLoop(stream, config, action, out isAction);
                else if (IsFunction(action)) ProcessFunction(stream, config, action, out isAction);
            }

            if (!isAction)
                ActionRegistry.ExecuteAction(stream, config, "KeyPress", value);
        }
        private static void ProcessIfStatement(HidStream stream, SerializableDeviceConfig config, string action, out bool isAction)
        {
            isAction = true;
            string pattern = @"(?:if|else if)[ ]+([a-zA-Z0-9_-]+)[ ]*(==|!=|[<>]=?)[ ]*([a-zA-Z0-9_-]+)[:]?[ ]+([a-zA-Z0-9(),_-]+)[;]?|(else)[:]?[ ]+([a-zA-Z0-9(),_-]+)[;]?";
            Match match = Regex.Match(action, pattern);

            while (match.Success)
            {
                if (match.Groups[5].Success)
                {
                    string result = match.Groups[6].Value;
                    Console.WriteLine($"Else Result: {result}");
                }
                else
                {
                    string left = match.Groups[1].Value;
                    string op = match.Groups[2].Value;
                    string right = match.Groups[3].Value;
                    string result = match.Groups[4].Value;

                    Console.WriteLine($"Statement: {left} {op} {right} -> Result: {result}");
                    ProcessThread(stream, config, result);
                }

                match = match.NextMatch();
            }
        }
        private static void ProcessWhileLoop(HidStream stream, SerializableDeviceConfig config, string action, out bool isAction)
        {
            isAction = true;
        }

        private static void ProcessFunction(HidStream stream, SerializableDeviceConfig config, string action, out bool isAction)
        {
            isAction = true;
            Match nameMatch = Regex.Match(action, @"^[-a-zA-Z0-9_]+");
            Match paramMatch = Regex.Match(action, @"\((.+)\)$");
            if (!nameMatch.Success || !paramMatch.Success)
            {
                Console.WriteLine($"Couldn't fetch function name or param from {action}");
                return;
            }

            string name = nameMatch.Value;
            string parameters = paramMatch.Groups[1].Value;

            if (!ActionRegistry.Exists(name) ||
                !ActionRegistry.GetAction(name)!.IsType(ActionType.Function))
            {
                Console.WriteLine($"Unknown function {name}");
                return;
            }

            ActionRegistry.ExecuteAction(stream, config, name, parameters);
        }

        private static bool IsIfStatement(string action)
        {
            return Regex.IsMatch(action,
                @"^if [a-zA-Z0-9_-]+[ ]*(?:==|!=|[<>]=?)[ ]*[a-zA-Z0-9_-]+[:]? [a-zA-Z0-9(),_-]+[;]?(?: else if [a-zA-Z0-9_-]+[ ]*(?:==|!=|[<>]=?)[ ]*[a-zA-Z0-9_-]+[:]? [a-zA-Z0-9(),_-]+[;]?)*?(?: else[:]? [a-zA-Z0-9(),_-]+[;]?)?$");
        }

        private static bool IsWhileLoop(string action)
        {
            return Regex.IsMatch(action, @"^while [a-zA-Z0-9_-]+ (?:==|!=|[<>]=?)[ ]+[a-zA-Z0-9_-]+:[ ]+[a-zA-Z0-9_-]+;$");
        }

        private static bool IsFunction(string action)
        {
            return Regex.IsMatch(action, @"^[a-zA-Z0-9_-]+\((?:[a-zA-Z0-9_-]+,)*[a-zA-Z0-9_-]+\)$");
        }
    }
}
