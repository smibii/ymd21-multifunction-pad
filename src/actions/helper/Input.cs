using System.Text.RegularExpressions;

namespace ymd21_multifunction_pad.src.actions.helper
{
    internal class Input
    {
        public static string GetKeyCode(string name)
        {
            string key = name;

            if (key.Length > 1)
                key = "{" + name + "}";

            return key;
        }
    }
}
