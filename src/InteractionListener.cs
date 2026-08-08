using HidSharp;

namespace ymd21_multifunction_pad.src
{
    internal struct ButtonPress
    {
        public long Time;
        public bool Executed;
        public bool Pressed;
        public int Row;
        public int Column;
    }

    internal class InteractionListener
    {
        private HidStream? Stream;
        private Dictionary<string, ButtonPress> PressedButtons = new();
        public event Action<int, int>? OnPress;

        public HidStream? Connect(int vid, int pid)
        {
            HidDevice? device = DeviceList.Local
                .GetHidDevices(vid, pid)
                .FirstOrDefault(d =>
                    d.GetMaxInputReportLength() == 33 &&
                    d.GetMaxOutputReportLength() == 33
                );

            if (device == null)
            {
                Console.WriteLine($"Device with VID: {vid:X4} and PID: {pid:X4} not found.");
                return null;
            }

            if (!device.TryOpen(out Stream))
            {
                Console.WriteLine("Failed to open HID device.");
                return null;
            }

            Console.WriteLine("Connected to YMD21 RAW HID! Listening for matrix scans...");
            Thread readThread = new Thread(Listen) { IsBackground = true };
            readThread.Start();
            return Stream;
        }

        private void Listen()
        {
            byte[] buffer = new byte[32];

            while (true)
            {
                TryHandle(buffer);
            }
        }

        private void TryHandle(byte[] buffer)
        {
            if (Stream == null) return;
            try
            {
                int bytesRead = Stream.Read(buffer, 0, buffer.Length);
                if (bytesRead <= 0) return;

                int row = buffer[1];
                int column = buffer[2];
                bool isPressed = buffer[3] == 1;
                string id = $"{row},{column}";

                long currentTime = DateTimeOffset.Now.ToUnixTimeMilliseconds();
                ButtonPress button = new ButtonPress() { Time = currentTime, Executed = false, Pressed = isPressed, Row = row, Column = column };

                PressedButtons[id] = button;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Error reading from stream: {e.Message}");
            }
            catch (TimeoutException) {}
        }

        public void Tick()
        {
            List<ButtonPress> buttons = PressedButtons.Values.ToList();
            for (int i = 0; i < buttons.Count; i++)
            {
                ButtonPress button = buttons[i];
                string id = $"{button.Row},{button.Column}";
                long currentTime = DateTimeOffset.Now.ToUnixTimeMilliseconds();
                long difference = currentTime - button.Time;

                if (!button.Pressed || (button.Executed && difference < 300) || difference % 20 != 1) continue;
                OnPress!.Invoke(button.Row, button.Column);

                button.Executed = true;
                button.Pressed = PressedButtons[id].Pressed;
                PressedButtons[id] = button;
            }
        }

        public void Stop()
        {
            if (Stream == null) return;
            Stream.Close();
            Stream.Dispose();
        }
    }
}
