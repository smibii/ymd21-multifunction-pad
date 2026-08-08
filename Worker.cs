using ymd21_multifunction_pad.src;
using ymd21_multifunction_pad.src.actions;

namespace ymd21_multifunction_pad
{
    public class Worker : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken token)
        {
            ActionRegistry.Register();
            Manager.Load();

            while (!token.IsCancellationRequested)
            {
                Manager.Tick();
                //await Task.Delay(1000, token);
            }
        }

        public override async Task StopAsync(CancellationToken token)
        {
            Manager.Unload();
            await base.StopAsync(token);
        }
    }
}
