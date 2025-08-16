public class SensorData
{
    public int Id { get; set; }
    public double Temperature { get; set; } // Temperatura em °C
    public double Humidity { get; set; }    // Umidade em %
    public string Location { get; set; }    // Ex: "Palmas-TO"
    public DateTime Timestamp { get; set; }
}