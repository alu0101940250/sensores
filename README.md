# Part 1 – Mobile Sensors

The application uses Unity's sensor APIs to read information from the mobile device.

- **Accelerometer:** Reads acceleration values along the X, Y and Z axes.
- **Gyroscope:** Reads the device's rotation.
- **Compass:** Reads the device's heading.
- **GPS:** Reads the device's geographical position (latitude and longitude).

The sensor values are continuously updated and displayed on the screen using Unity UI text components.

![Part 1 - Sensor demonstration 1](part1_1.gif)

![Part 1 - Sensor demonstration 2](part1_2.gif)

# Part 2 – Character Control

The `PhoneCharacterController.cs` script controls the 3D character using the mobile device's sensors and touchscreen.

- **Compass:** The compass reads the phone's heading using `Input.compass.trueHeading`. The character rotates smoothly according to this direction using `Quaternion.Slerp`.
- **Screen orientation:** The screen is fixed to landscape mode using `Screen.orientation`.
- **Movement:** The accelerometer reads the phone's inclination. The X axis controls lateral movement, while the Z axis controls forward and backward movement. A dead zone prevents small sensor variations from moving the character.
- **GPS:** The GPS reads the device's latitude and longitude using `Input.location.lastData`. These coordinates are compared with predefined minimum and maximum boundaries. Outside these boundaries, the character stops moving and enters the Idle animation. If it remains outside for the configured time, the Death animation is triggered.
- **Attack:** Touching the screen activates the Attack animation through an Animator Trigger.
- **Jump:** A sudden change in accelerometer readings activates the Jump animation when it exceeds the configured threshold.
- **Animations:** The `RFA_Animator` controller manages the character's animations. The `InputX` and `InputY` parameters control directional movement animations, while Trigger and Bool parameters activate actions such as Attack, Jump and Death.

![Part 2 - Character demonstration](part_2.gif)

# Parte 1 – Sensores móviles

La aplicación utiliza las API de sensores de Unity para obtener información del dispositivo móvil.

- **Acelerómetro:** Lee los valores de aceleración en los ejes X, Y y Z.
- **Giroscopio:** Lee la rotación del dispositivo.
- **Brújula:** Lee la orientación del dispositivo.
- **GPS:** Lee la posición geográfica del dispositivo (latitud y longitud).

Los valores de los sensores se actualizan continuamente y se muestran en pantalla mediante componentes de texto de la interfaz de Unity.

![Parte 1 - Demostración de sensores 1](part1_1.gif)

![Parte 1 - Demostración de sensores 2](part1_2.gif)

# Parte 2 – Control del personaje

El script `PhoneCharacterController.cs` controla al personaje 3D utilizando los sensores del dispositivo móvil y la pantalla táctil.

- **Brújula:** La brújula obtiene la orientación del teléfono mediante `Input.compass.trueHeading`. El personaje gira suavemente según esta dirección utilizando `Quaternion.Slerp`.
- **Orientación de pantalla:** La pantalla se fija en modo horizontal mediante `Screen.orientation`.
- **Movimiento:** El acelerómetro detecta la inclinación del teléfono. El eje X controla el movimiento lateral y el eje Z controla el movimiento hacia delante y hacia atrás. Una zona muerta evita movimientos causados por pequeñas variaciones del sensor.
- **GPS:** El GPS obtiene la latitud y longitud del dispositivo mediante `Input.location.lastData`. Estas coordenadas se comparan con unos límites mínimos y máximos definidos previamente. Fuera de estos límites, el personaje deja de moverse y pasa a la animación Idle. Si permanece fuera durante el tiempo establecido, se activa la animación Death.
- **Attack:** Al tocar la pantalla se activa la animación Attack mediante un Trigger del Animator.
- **Jump:** Un cambio brusco en los valores del acelerómetro activa la animación Jump cuando supera el umbral configurado.
- **Animaciones:** El controlador `RFA_Animator` gestiona las animaciones del personaje. Los parámetros `InputX` e `InputY` controlan las animaciones de movimiento, mientras que los parámetros Trigger y Bool activan acciones como Attack, Jump y Death.

![Parte 2 - Demostración del personaje](part_2.gif)
