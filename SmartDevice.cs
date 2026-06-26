using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    public abstract class SmartDevice
    {

        private protected string _deviceName;
        private string _deviceId;
        private bool _status;

        public SmartDevice(string deviceId, string deviceName)
        {
            _deviceId = deviceId;
            _deviceName = deviceName;
            _status = false;
        }

        public string DeviceName
        {
            get { return _deviceName; }
            set { _deviceName = value; }
        }
        public string DeviceId
        {
            get { return _deviceId; }
            set { _deviceId = value; }
        }

        public bool Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public abstract void executePrimaryFunction();

        public void togglePower()
        {
            _status = !_status;
            Console.WriteLine($"Device {_deviceName} is now {(_status ? "ON" : "OFF")}");
        }


    }
}
