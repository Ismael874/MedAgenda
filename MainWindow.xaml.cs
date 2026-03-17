using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using MedAgenda.Models;
using MedAgenda.Services;

namespace MedAgenda
{
    public partial class MainWindow : Window
    {
        private List<Measurement> _items = new List<Measurement>();
        private ReminderService _reminderService = new ReminderService();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _items = StorageService.Load();
            RefreshHistory();
            DrawChart();
        }

        private void RefreshHistory()
        {
            HistoryList.Items.Clear();
            foreach (var m in _items.OrderByDescending(x => x.Timestamp))
            {
                string text = m.Timestamp.ToString("g") + " - " + m.Type.ToString() + " - ";
                switch (m.Type)
                {
                    case MeasurementType.BloodPressure:
                        text += $"{m.Systolic}/{m.Diastolic} mmHg";
                        break;
                    case MeasurementType.HeartRate:
                        text += $"{m.Value} lpm";
                        break;
                    case MeasurementType.Glucose:
                        text += $"{m.Value} mg/dL";
                        break;
                    case MeasurementType.Symptom:
                        text += m.Note;
                        break;
                }
                HistoryList.Items.Add(text);
            }
        }

        private void DrawChart()
        {
            ChartCanvas.Children.Clear();
            var glucose = _items.Where(x => x.Type == MeasurementType.Glucose && x.Value.HasValue)
                                .OrderBy(x => x.Timestamp)
                                .ToList();
            if (glucose.Count < 2) return;

            double w = ChartCanvas.ActualWidth;
            double h = ChartCanvas.ActualHeight;
            if (w == 0 || h == 0)
            {
                // Canvas not measured yet: try again later
                ChartCanvas.Loaded += (s, e) => DrawChart();
                return;
            }

            double min = glucose.Min(x => x.Value!.Value);
            double max = glucose.Max(x => x.Value!.Value);
            if (Math.Abs(max - min) < 1) { max = min + 1; }

            var poly = new Polyline { Stroke = Brushes.DodgerBlue, StrokeThickness = 2 };
            for (int i = 0; i < glucose.Count; i++)
            {
                double x = (i / (double)(glucose.Count - 1)) * (w - 10) + 5;
                double y = (1 - (glucose[i].Value!.Value - min) / (max - min)) * (h - 10) + 5;
                poly.Points.Add(new Point(x, y));
            }
            ChartCanvas.Children.Add(poly);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Save blood pressure if provided
            bool saved = false;
            if (int.TryParse(SystolicBox.Text, out var sys) && int.TryParse(DiastolicBox.Text, out var dia))
            {
                var m = new Measurement { Type = MeasurementType.BloodPressure, Systolic = sys, Diastolic = dia, Timestamp = DateTime.Now };
                StorageService.Add(m);
                AlertService.CheckAndAlert(m);
                saved = true;
            }

            if (double.TryParse(HeartRateBox.Text, out var hr))
            {
                var m = new Measurement { Type = MeasurementType.HeartRate, Value = hr, Timestamp = DateTime.Now };
                StorageService.Add(m);
                AlertService.CheckAndAlert(m);
                saved = true;
            }

            if (double.TryParse(GlucoseBox.Text, out var gl))
            {
                var m = new Measurement { Type = MeasurementType.Glucose, Value = gl, Timestamp = DateTime.Now };
                StorageService.Add(m);
                AlertService.CheckAndAlert(m);
                saved = true;
            }

            if (!string.IsNullOrWhiteSpace(SymptomBox.Text))
            {
                var m = new Measurement { Type = MeasurementType.Symptom, Note = SymptomBox.Text.Trim(), Timestamp = DateTime.Now };
                StorageService.Add(m);
                saved = true;
            }

            if (saved)
            {
                LoadData();
                SystolicBox.Clear();
                DiastolicBox.Clear();
                HeartRateBox.Clear();
                GlucoseBox.Clear();
                SymptomBox.Clear();
                MessageBox.Show("Lectura(s) guardada(s).", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("No se encontraron valores válidos para guardar.", "Info", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void StartRemindersButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_reminderService.IsRunning)
            {
                _reminderService.StartDemoReminders(60); // cada 60s demo
                StartRemindersButton.Content = "Detener recordatorios";
            }
            else
            {
                _reminderService.Stop();
                StartRemindersButton.Content = "Iniciar recordatorios";
            }
        }

        private void SOSButton_Click(object sender, RoutedEventArgs e)
        {
            // Acción SOS mínima: mostrar aviso y copiar información crítica en clipboard
            string msg = "SOS activado. Contacte servicios de emergencia.\n\nÚltima lectura:";
            var last = _items.OrderByDescending(x => x.Timestamp).FirstOrDefault();
            if (last != null)
            {
                msg += $"\n{last.Timestamp:g} - {last.Type}";
            }
            MessageBox.Show(msg, "SOS", MessageBoxButton.OK, MessageBoxImage.Exclamation);
        }
    }
}
