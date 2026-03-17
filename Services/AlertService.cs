using System.Windows;
using MedAgenda.Models;

namespace MedAgenda.Services
{
    public static class AlertService
    {
        public static void CheckAndAlert(Measurement m)
        {
            if (m == null) return;

            switch (m.Type)
            {
                case MeasurementType.BloodPressure:
                    if (m.Systolic.HasValue && m.Diastolic.HasValue)
                    {
                        if (m.Systolic.Value >= 180 || m.Diastolic.Value >= 120)
                        {
                            MessageBox.Show("ALERTA: Presión arterial en rango crítico. Busque ayuda médica.", "Alerta", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                        else if (m.Systolic.Value > 140 || m.Diastolic.Value > 90)
                        {
                            MessageBox.Show("Advertencia: Presión arterial alta.", "Alerta", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    break;
                case MeasurementType.HeartRate:
                    if (m.Value.HasValue)
                    {
                        if (m.Value.Value < 50 || m.Value.Value > 120)
                        {
                            MessageBox.Show("ALERTA: Frecuencia cardiaca fuera de rango.", "Alerta", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                    break;
                case MeasurementType.Glucose:
                    if (m.Value.HasValue)
                    {
                        if (m.Value.Value < 70 || m.Value.Value > 250)
                        {
                            MessageBox.Show("ALERTA: Nivel de glucosa fuera de rango.", "Alerta", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                    break;
                case MeasurementType.Symptom:
                    // No automatic alert for symptoms
                    break;
            }
        }
    }
}
