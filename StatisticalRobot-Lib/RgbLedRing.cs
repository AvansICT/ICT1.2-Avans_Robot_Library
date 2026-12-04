using System.Device.Spi;
using System.Drawing;
using Iot.Device.Graphics;
using Iot.Device.Ws28xx;

namespace Avans.StatisticalRobot
{
    // The Grove RGB LED Ring contains 24 WS2813 RGB LEDs. The WS2813 is compatible with the older WS2812B
    // so we can use the driver for that RGB LED to control the ring.
    // We're using the Iot.Device.Ws28xx driver for this, which relies on the Raspberry Pi SPI peripheral
    // to generate the required data signal. Only the SPI MOSI pin is used, the SPI CLK and SPI MISO signals
    // are not needed because the WS28xx chips have only a single data input line.
    // The Raspberry Pi has its SPI signals on GPIO pins 9, 10 and 11, which on the Grove Base Hat board
    // are not on Grove connectors.
    // So we need to solder pins to GND, 3V3 and GPIO 10 on the Grove Base Hat board to connect the RGB LED Ring.
    // The data signal timing is crucial for reliable control of the WS28xx chips.
    // Therefore the core frequency of the Raspberry Pi must be kept constant to achieve the proper timing.
    // This can be done by adding `core_freq_min=500` to /boot/firmware/config.txt on the Raspberry Pi.
    // It effectively prevents dynamic clock frequency adjustments (reductions) for the core frequency
    // on which the SPI perhipheral relies for its timing.

    /// <summary>
    /// Controls the 24 RGB LEDs in the RGB LED Ring via GPIO pin 10 (soldering on the Grove Hat board required!).
    /// </summary>
    public class RgbLedRing
    {
        /// <summary>
        /// The SPI peripheral's MOSI pin (GPIO 10) is used to generate the data signal
        /// for the WS2812B RGB LEDs.
        /// </summary>
        /// <remarks>
        /// The data signal is only reliable when the core frequency of the Raspberry Pi
        /// is kept constant. This requires adaptations to /boot/firmware/config.txt on
        /// the Raspberry Pi.
        /// </remarks>
        private static readonly SpiConnectionSettings connectionSettings = new(0, 0)
        {
            ClockFrequency = 2_400_000,
            Mode = SpiMode.Mode0,
            DataBitLength = 8
        };
        
        /// <summary>
        /// The number of LEDs on the ring.
        /// </summary>
        public static readonly int LED_COUNT = 24;

        private readonly SpiDevice spiDevice;
        private readonly Ws28xx ledRing;
        private readonly RawPixelContainer ledRingImage;

        /// <summary>
        /// Constructs a <c>RgbLedRing</c> object that holds a <c>RawPixelContainer</c>
        /// with a <c>Color</c> value for each RGB LED in the ring.
        /// </summary>
        public RgbLedRing()
        {
            spiDevice = SpiDevice.Create(connectionSettings);
            ledRing = new Ws2812b(spiDevice, LED_COUNT);
            ledRingImage = ledRing.Image;
            ledRingImage.Clear();
            ledRing.Update();
        }
        
        /// <summary>
        /// Sets all RGB LEDs to black.
        /// </summary>
        public void Clear()
        {
            for (int i = 0; i < LED_COUNT; i++)
            {
                ledRingImage.SetPixel(i, 0, Color.Black);
            }
            ledRing.Update();
        }

        /// <summary>
        /// Sets an individual RGB LED to a specific color. Invalid LED numbers are ignored.
        /// </summary>
        /// <param name="ledNr">Number of the LED in the range 0 .. <c>LED_COUNT</c>.</param>
        /// <param name="color">The new <c>Color</c> value for the LED.</param>
        public void SetLedColor(int ledNr, Color color)
        {
            if (ledNr >= LED_COUNT) return; // Ignore non-existing LEDs
            // RawPixelContainer pixels have both x and y coordinates, but we will keep y at 0
            // and only use x for the LED number.
            ledRingImage.SetPixel(ledNr, 0, color);
            ledRing.Update();
        }
    }
}