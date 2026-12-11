using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Text;

public class Sensors : MonoBehaviour
{
    public TextMeshProUGUI sensorText;

    void OnEnable(){
        foreach (var device in InputSystem.devices){
            if (device is Sensor){
                InputSystem.EnableDevice(device);
            }
        }
    }

    void Update(){
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("----MOBILE SENSORS----\n");

        if (Accelerometer.current != null){
            sb.AppendLine("Accelerometer: " +
                Accelerometer.current.acceleration.ReadValue());}
        else{
            sb.AppendLine("Accelerometer: Not available");}

        if (UnityEngine.InputSystem.Gyroscope.current != null){
            sb.AppendLine("Gyroscope: " +
                UnityEngine.InputSystem.Gyroscope.current.angularVelocity.ReadValue());}
        else{
            sb.AppendLine("Gyroscope: Not available");}

        if (GravitySensor.current != null){
            sb.AppendLine("Gravity: " +
                GravitySensor.current.gravity.ReadValue());}
        else{
            sb.AppendLine("Gravity: Not available");}

        if (AttitudeSensor.current != null){
            sb.AppendLine("Attitude: " +
                AttitudeSensor.current.attitude.ReadValue());}
        else{
            sb.AppendLine("Attitude: Not available");}

        if (LinearAccelerationSensor.current != null){
            sb.AppendLine("Linear Acceleration: " +
                LinearAccelerationSensor.current.acceleration.ReadValue());}
        else{
            sb.AppendLine("Linear Acceleration: Not available");}

        if (MagneticFieldSensor.current != null){
            sb.AppendLine("Magnetic Field: " +
                MagneticFieldSensor.current.magneticField.ReadValue());}
        else{
            sb.AppendLine("Magnetic Field: Not available");}

        if (LightSensor.current != null){
            sb.AppendLine("Light: " +
                LightSensor.current.lightLevel.ReadValue() + " lux");}
        else{
            sb.AppendLine("Light: Not available");}

        if (PressureSensor.current != null){
            sb.AppendLine("Pressure: " +
                PressureSensor.current.atmosphericPressure.ReadValue() + " hPa");}
        else{
            sb.AppendLine("Pressure: Not available");}

        if (ProximitySensor.current != null){
            sb.AppendLine("Proximity: " +
                ProximitySensor.current.distance.ReadValue() + " cm");}
        else{
            sb.AppendLine("Proximity: Not available");}

        if (HumiditySensor.current != null){
            sb.AppendLine("Humidity: " +
                HumiditySensor.current.relativeHumidity.ReadValue() + " %");}
        else{
            sb.AppendLine("Humidity: Not available");}

        if (AmbientTemperatureSensor.current != null){
            sb.AppendLine("Temperature: " +
                AmbientTemperatureSensor.current.ambientTemperature.ReadValue()
                + " Celsius");}
        else{
            sb.AppendLine("Temperature: Not available");}

        if (StepCounter.current != null){
            sb.AppendLine("Steps: " +
                StepCounter.current.stepCounter.ReadValue());}
        else{
            sb.AppendLine("Steps: Not available");}

        sensorText.text = sb.ToString();
    }

    void OnDisable(){
        foreach (var device in InputSystem.devices){
            if (device is Sensor && device.enabled){
                InputSystem.DisableDevice(device);
            }
        }
    }
}
