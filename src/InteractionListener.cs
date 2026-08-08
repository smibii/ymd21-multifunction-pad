using HidSharp;

namespace ymd21_multifunction_pad.src
{
    internal class InteractionListener
    {
        private HidStream? Stream;
        public Action<int, int>? OnPress;
        public Action<int, int>? OnRelease;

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
                if (bytesRead > 0)
                {
                    int row = buffer[1];
                    int column = buffer[2];
                    bool isPressed = buffer[3] == 1;

                    if (isPressed)
                        OnPress?.Invoke(row, column);
                    else
                        OnRelease?.Invoke(row, column);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine($"Error reading from stream: {e.Message}");
            }
            catch (TimeoutException) {}
        }

        public void Stop()
        {
            if (Stream == null) return;
            Stream.Close();
            Stream.Dispose();
        }
    }
}
