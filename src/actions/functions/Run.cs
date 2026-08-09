using HidSharp;
using System.Diagnostics;
using WindowsInput.Native;
using ymd21_multifunction_pad.src.structures;

namespace ymd21_multifunction_pad.src.actions.functions
{
    internal class Run : Action
    {
        public override ActionType Type => ActionType.Function;
        public override string[] Args => ["appPath"];

        public override void Execute(HidStream stream, SerializableDeviceConfig config, string[] args)
        {
            string appPath = args[0];
            try
            {
                Process proc = new Process();
                proc.StartInfo.FileName = appPath;
                proc.Start();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
    }
}
