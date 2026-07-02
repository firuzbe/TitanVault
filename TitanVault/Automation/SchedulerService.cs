using System;
using System.Threading.Tasks;
using System.Timers;

namespace TitanVault.Core.Automation
{
    public class SchedulerService : IDisposable
    {
        private System.Timers.Timer _timer;
        private Func<Task> _action;

        public SchedulerService(Func<Task> action, int intervalMinutes = 60)
        {
            _action = action;
            _timer = new System.Timers.Timer(intervalMinutes * 60 * 1000);
            _timer.Elapsed += async (s, e) => await _action();
            _timer.AutoReset = true;
            _timer.Start();
        }

        public void Dispose() => _timer?.Dispose();
    }
}