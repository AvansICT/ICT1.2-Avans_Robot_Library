using System.Drawing;
using SkiaSharp; // For SKColor
using System.Device.I2c; // For I2CDevice
using Avans.StatisticalRobot;
using System.Diagnostics.CodeAnalysis;
// --- Initialisatie van sensoren en actuatoren met expliciete types ---
// De pinnen (bv. 5) en I2C adressen (bv. 0x3E) zijn voorbeelden en moeten overeenkomen met hoe de hardware is aangesloten.

// Voorbeeld: LED laten knipperen (actuator)
// Deze klasse implementeert IUpdatable, wat betekent dat de Update() methode periodiek aangeroepen moet worden in de hoofdlus.
// Parameters: (pin, interval in milliseconden)
BlinkLed knipperLed = new BlinkLed(5, 500);

// Voorbeeld: Standaard LED (actuator)
// Een simpele LED die aan of uit gezet kan worden.
// Parameters: (pin)
// Led led = new Led(22);

// Voorbeeld: Knop (sensor)
// Leest de status van een digitale knop.
// Parameters: (pin, standaardWaardeHoog) - standaardWaardeHoog is optioneel.
// Button button = new Button(23);

// Voorbeeld: Ultrasone afstandssensor (sensor)
// Meet de afstand in centimeters.
// Parameters: (pin)
// Ultrasonic ultrasonic = new Ultrasonic(18);

// Voorbeeld: DHT11 temperatuur- en luchtvochtigheidssensor (sensor)
// Leest de temperatuur en luchtvochtigheid.
// Parameters: (pin)
// DHT11 dht11 = new DHT11(26);

// Voorbeeld: Lichtsensor (analog sensor)
// Leest een analoge waarde van de lichtsensor. De pin moet een analoge pin zijn (A0, A1, etc.).
// Parameters: (analogPin, intervalms)
// intervalms bepaalt hoe vaak (ms) de sensor daadwerkelijk leest; choose a sensible default like 250 ms.
// LightSensor lightSensor = new LightSensor(0, 250); // A0

// Voorbeeld: 16x2 LCD-scherm (actuator, I2C)
// Toont tekst op een LCD-scherm.
// Parameters: (i2cAdres)
LCD16x2 lcd = new LCD16x2(0x3E);
lcd.SetText("Hallo, Robot!");

// Schakel de RGB backlight van de LCD in
// We veronderstellen hier V4.0 van de LCD RGB Backlight met de I2C addressen 0x3E en 0x62
I2cDevice rgbControl = Robot.CreateI2cDevice(0x62);
// Initialisatiecode, overgenomen uit een library voor de LCD RGB Backlight
// Backlight init
// set REG_MODE1 0
rgbControl.WriteByteRegister(0x00, 0x00);
// Set LEDs controllable by both PWM and GRPPWM registers
// set REG_OUTPUT 0xFF
rgbControl.WriteByteRegister(0x08, 0xFF);
// Set MOD2 values
// set REG_MODE2 0x20
rgbControl.WriteByteRegister(0x01, 0x20);

// Stel een aantal RGB kleuren na elkaar in op de RGB backlight
// set 0x04 R, set 0x03 G, set 0x02 B
rgbControl.WriteByteRegister(0x04, 255);
rgbControl.WriteByteRegister(0x03, 255);
rgbControl.WriteByteRegister(0x02, 0);
Robot.Wait(1000);
rgbControl.WriteByteRegister(0x04, 255);
rgbControl.WriteByteRegister(0x03, 0);
rgbControl.WriteByteRegister(0x02, 255);
Robot.Wait(1000);
rgbControl.WriteByteRegister(0x04, 0);
rgbControl.WriteByteRegister(0x03, 255);
rgbControl.WriteByteRegister(0x02, 255);
Robot.Wait(1000);
rgbControl.WriteByteRegister(0x04, 32);
rgbControl.WriteByteRegister(0x03, 0);
rgbControl.WriteByteRegister(0x02, 0);
Robot.Wait(1000);
rgbControl.WriteByteRegister(0x04, 0);
rgbControl.WriteByteRegister(0x03, 32);
rgbControl.WriteByteRegister(0x02, 0);
Robot.Wait(1000);
rgbControl.WriteByteRegister(0x04, 0);
rgbControl.WriteByteRegister(0x03, 0);
rgbControl.WriteByteRegister(0x02, 32);
Robot.Wait(1000);
rgbControl.WriteByteRegister(0x04, 8);
rgbControl.WriteByteRegister(0x03, 8);
rgbControl.WriteByteRegister(0x02, 8);
Robot.Wait(1000);


Robot.Wait(500); // Wacht 500 milliseconden

lcd.Clear();
lcd.SetCursor(1, 5); // Zet cursor op lijn 1, positie 5
lcd.SetText("Robot"); // Schrijf "Robot" vanaf die positie

Robot.Wait(2000); // Wacht 2 seconden

// // Voorbeeld: RGB LED Ring
// RgbLedRing rgbLedRing = new RgbLedRing();
// Console.WriteLine("RGB LED Ring created");
// Thread.Sleep(500);
// rgbLedRing.Clear();
// Console.WriteLine("RGB LED Ring initialized");
// Thread.Sleep(2000);
// int brightnessDivider = 16;

// // Voorbeeld: Slide show op LCD-scherm
// lcd.SlideText("HELLO WORLD", 0) // "HELLO WORLD" is de text, "0" is de rij
//     .LeftToRight() // Default, hoeft eigenlijk niet meegegeven te worden
//     .Start();

// Robot.Wait(2000); // Wacht 2 seconden

// // Voorbeeld: Slide show met meerdere regels op LCD-scherm
// var slides = new[]
// {
//     "Dit is een test",
//     "voor het LCD scherm",
//     "van de Statistical Robot",
//     "gemaakt door Avans",
//     "Veel plezier!",
// };
// lcd.SlideShow(slides, 0)
//     .RightToLeft()
//     .SetFrameDelay(400)
//     .SetPauseBetweenLines(1000)
//     .Start(); // Kan ook worden neergezet als .Start(400, 1000);

// // Eenmalige actie: zet de LED aan, wacht een halve seconde en zet hem weer uit.
// led.SetOn();
// Robot.Wait(500); // Wacht 500 milliseconden
// led.SetOff();

// Eenmalige actie: speel een deuntje op de Romi's ingebouwde buzzer.
Robot.PlayNotes("o4l16ceg>c");

// // Eenmalige actie: laat de robot een klein stukje vooruit rijden en dan stoppen.
// Robot.Motors(100, 100);
// Robot.Wait(1000);
// Robot.Motors(0, 0);

// RGBSensor rgbSensor = new RGBSensor(RGBSensor.DEFAULT_I2C_ADDRESS, RGBSensor.IntegrationTime.INTEGRATION_TIME_700MS, RGBSensor.Gain.GAIN_1X);

// int ledCounter = 0; // Telt op en vormt de basis voor de aansturing van de LEDs

// Color[] colorList =
// {
//     Color.Red,
//     Color.Green,
//     Color.Blue,
//     Color.Yellow,
//     Color.Cyan,
//     Color.Magenta,
//     Color.Orange,
//     Color.Turquoise,
//     Color.Teal,
//     Color.Pink,
//     Color.Lavender,
//     Color.DarkGray,
//     Color.DarkBlue,
//     Color.DarkOrange,
//     Color.DarkRed,
//     Color.White
// };

// Enkele variabelen om de RGB backlight in te stellen
int counter = 0;
byte red = 255;
byte green = 255;
byte blue = 255;
int hueDegrees = 0; // HSV hue waarde in bereik 0..359
SKColor skColor; // Gebruik SKColor in plaats van Color omdat die HSV waarden accepteert

// De hoofdlus van het programma, deze blijft zich herhalen.
while (true)
{
    // De Update() methode van knipperLed wordt aangeroepen om de LED te laten knipperen.
    knipperLed.Update();

    // Toon de iteratieteller op de LCD
    lcd.SetText($"Counter: {counter}");
    counter += 1;

    // Gebruik de Google SkiaColor klasse om de kleur in graden (0..359) in een SKColor object om te zetten
    skColor = SKColor.FromHsv(hueDegrees, 100, 100);
    Console.WriteLine($"SKColor {skColor}");

    // Vertaal de kleur in graden in een rood, groen en blauw waarde in het bereik 0..255 en laat die zien
    red = skColor.Red;
    green = skColor.Green;
    blue = skColor.Blue;
    lcd.SetText(1, 0, $"R:{red} G:{green} B:{blue}");
    Console.WriteLine($"R {red}  G {green}  B {blue}");

    // Stel de kleur in op de RGB backlight, register 0x04 voor rood, 0x03 voor groen en 0x02 voor blauw
    rgbControl.WriteByteRegister(0x04, red);
    rgbControl.WriteByteRegister(0x03, green);
    rgbControl.WriteByteRegister(0x02, blue);

    // Ga naar de volgende kleur in kleine stapjes, keer terug naar 0 graden als we 360 graden passeren
    hueDegrees += 2;
    if (hueDegrees >= 360) hueDegrees = 0;

    // // Verander een LED in de RGB LED Ring.
    // // Kies een Color uit de lijst.
    // Color color = colorList[ledCounter % 16];
    // // Reduceer de helderheid door de R, G en B waarden veel kleiner te maken.
    // color = Color.FromArgb(
    //     color.R / brightnessDivider,
    //     color.G / brightnessDivider,
    //     color.B / brightnessDivider);
    // // Bereken het LED nummer in de ring.
    // int ledNr = ledCounter % RgbLedRing.LED_COUNT;
    // // Stel de kleur in.
    // rgbLedRing.SetLedColor(ledNr, color);
    // Console.WriteLine($"LED {ledNr} to color {color.ToString()}");
    // ledCounter += 1;

    // // Lees de status van de knop en print deze naar de console.
    // Console.WriteLine($"Knop status: {button.GetState()}");
    // Console.WriteLine($"Knop status: {button.GetState()}"); // Geeft een PinValue terug (High/Low)

    // // Lees de afstand van de ultrasone sensor en print deze.
    // Console.WriteLine($"Afstand: {ultrasonic.GetUltrasoneDistance()} cm");

    // // Lees de waarde van de lichtsensor en print deze (GetLux() retourneert -1 als er geen nieuwe waarde is).
    // Console.WriteLine($"Lichtwaarde: {lightSensor.GetLux()}");

    // // Lees de temperatuur en luchtvochtigheid van de DHT11 sensor.
    // Console.WriteLine($"Temperatuur: {dht11.Temperature}°C, Luchtvochtigheid: {dht11.RelativeHumidity}%");

    // // Lees de ingebouwde sensoren van de Romi robot.
    // Console.WriteLine($"Batterijspanning: {Robot.ReadBatteryMillivolts()} mV");
    // bool[] romiButtons = Robot.ReadButtons();
    // // Gebruik veilige indexering in plaats van ternary expressies
    // bool aButton = romiButtons.Length > 0 && romiButtons[0];
    // bool bButton = romiButtons.Length > 1 && romiButtons[1];
    // bool cButton = romiButtons.Length > 2 && romiButtons[2];
    // Console.WriteLine($"Romi Knoppen: A={aButton}, B={bButton}, C={cButton}");
    // short[] encoders = Robot.ReadEncoders();
    // Console.WriteLine($"Encoders: Links={encoders[0]}, Rechts={encoders[1]}");

    // rgbSensor.GetRawData(out ushort r, out ushort g, out ushort b, out ushort c);
    // Console.WriteLine("Channels: r: " + r + " g: " + g + " b: " + b);

    // Wacht even voordat de lus opnieuw wordt uitgevoerd.
    Robot.Wait(100);
}