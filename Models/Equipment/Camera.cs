public class Camera : Equipment
{
    public int Megapixels { get; set; }
    public string SensorType { get; set; }

    public Camera(string name, int megapixels, string sensorType)
        : base(name)
    {
        Megapixels = megapixels;
        SensorType = sensorType;
    }
}