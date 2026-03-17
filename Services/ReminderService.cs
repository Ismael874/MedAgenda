using System;
using System.Timers;
using System.Windows;

namespace MedAgenda.Services
{
    // Simple reminder service for demo purposes.
    public class ReminderService
    {
        private Timer? _timer;

        public bool IsRunning => _timer != null;

        public void StartDemoReminders(double intervalSeconds = 60)
        {
            if (_timer != null) return;
            _timer = new Timer(intervalSeconds * 1000);
            _timer.Elapsed += Timer_Elapsed;
            _timer.AutoReset = true;
            _timer.Start();
        }

        private void Timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show("Recordatorio: Es hora de tomar su medicamento.", "Recordatorio", MessageBoxButton.OK, MessageBoxImage.Information);
            });
        }

        public void Stop()
        {
            if (_timer == null) return;
            _timer.Stop();
            _timer.Dispose();
            _timer = null;
        }
    }
}
