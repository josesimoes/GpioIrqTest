using System;
using System.Device.Gpio;
using System.Diagnostics;
using System.Threading;

namespace GpioIrqTest
{
    public class Program
    {
        private static GpioPin _dio1Pin;
        private static AutoResetEvent _irq = new AutoResetEvent(false);

        public static void Main()
        {
            Debug.WriteLine("Hello from nanoFramework!");


            var gpioController = new GpioController();

            // can't use GPIOs 34-39 as they don't have pull-up/pull-down resistors
            _dio1Pin = gpioController.OpenPin(33, PinMode.InputPullDown);
            _dio1Pin.DebounceTimeout = TimeSpan.FromMilliseconds(25);
            _dio1Pin.ValueChanged += InterruptGpioPin_High;

            new Thread(() =>
            {
                while (true)
                {
                    _irq.WaitOne();
                    Debug.WriteLine("IRQ event handled in worker thread.");
                }
            }).Start();


            Thread.Sleep(Timeout.Infinite);

            // Browse our samples repository: https://github.com/nanoframework/samples
            // Check our documentation online: https://docs.nanoframework.net/
            // Join our lively Discord community: https://discord.gg/gCyBu8T
        }

        private static void InterruptGpioPin_High(object sender, PinValueChangedEventArgs pinValueChangedEventArgs)
        {
            if (pinValueChangedEventArgs.ChangeType == PinEventTypes.Falling)
            {
                Debug.WriteLine("pin falling");
                return;
            }

            Debug.WriteLine("irq raised");
            //if (IrqRaisedEvent != null)
            //{
            //    IrqRaisedEvent(this, EventArgs.Empty);
            //}
            //else
            {
                //IrqRaised = true;
                _irq.Set();
            }
        }
    }
}
