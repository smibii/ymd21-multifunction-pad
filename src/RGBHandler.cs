using HidSharp;

namespace ymd21_multifunction_pad.src
{
    internal class RGBHandler
    {
        public static void RequestColor(HidStream stream, int index, int r, int g, int b)
        {
            if (stream == null) return;
            byte[] writeBuffer = new byte[33];

            writeBuffer[0] = 0;
            writeBuffer[1] = (byte)'L';
            writeBuffer[2] = (byte)index;
            writeBuffer[3] = (byte)r;
            writeBuffer[4] = (byte)g;
            writeBuffer[5] = (byte)b;

            try
            {
                stream.Write(writeBuffer, 0, writeBuffer.Length);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed sending LED stream: {ex.Message}");
            }
        }

        public static void RequestFillColor(HidStream stream, int start, int end, int r, int g, int b)
        {
            if (stream == null) return;
            byte[] writeBuffer = new byte[33];

            writeBuffer[0] = 0;
            writeBuffer[1] = (byte)'F';
            writeBuffer[2] = (byte)start;
            writeBuffer[3] = (byte)end;
            writeBuffer[4] = (byte)r;
            writeBuffer[5] = (byte)g;
            writeBuffer[6] = (byte)b;

            try
            {
                stream.Write(writeBuffer, 0, writeBuffer.Length);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed sending LED stream: {ex.Message}");
            }
        }

        public static void RequestSolidColor(HidStream stream, int r, int g, int b)
        {
            if (stream == null) return;
            byte[] writeBuffer = new byte[33];

            writeBuffer[0] = 0;
            writeBuffer[1] = (byte)'S';
            writeBuffer[2] = (byte)r;
            writeBuffer[3] = (byte)g;
            writeBuffer[4] = (byte)b;

            try
            {
                stream.Write(writeBuffer, 0, writeBuffer.Length);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed sending LED stream: {ex.Message}");
            }
        }
    }
}
