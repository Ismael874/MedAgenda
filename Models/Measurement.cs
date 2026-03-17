using System;

namespace MedAgenda.Models
{
    public enum MeasurementType
    {
        BloodPressure,
        HeartRate,
        Glucose,
        Symptom
    }

    public class Measurement
    {
        public MeasurementType Type { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;

        // For BloodPressure
        public int? Systolic { get; set; }
        public int? Diastolic { get; set; }

        // For HeartRate and Glucose
        public double? Value { get; set; }

        // For Symptom
        public string? Note { get; set; }
    }
}
