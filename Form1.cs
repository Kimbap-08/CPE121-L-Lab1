namespace Lab1
{
    public partial class Form1 : Form
    {
        private readonly SmartDevice[] _devices = new SmartDevice[4];

        public Form1()
        {
            InitializeComponent();
            _devices[0] = new SmartLight("SL1", "Living Room Light", 50);
            _devices[1] = new SmartThermostat("ST1", "Main Thermostat", 22.5);
            _devices[2] = new SmartLight("SL2", "Bedroom Light", 25);
            _devices[3] = new SmartLight("SL3", "Kitchen Light", 40);


        }

        private void Form1_Load(object sender, EventArgs e)
        {

            labelSL1.Text = _devices[0].DeviceName;
            labelST1.Text = _devices[1].DeviceName;
            labelSL2.Text = _devices[2].DeviceName;
            labelSL3.Text = _devices[3].DeviceName;
            

            updateDeviceStatus();
        }

        void updateDeviceStatus()
        {
            if (_devices[0].Status)
            {
                progressBarSL1.Value = ((SmartLight)_devices[0]).BrightnessLevel;
            }
            else
            {
                progressBarSL1.Value = 0;
            }

            if (_devices[1].Status)
            {
                progressBarST1.Value = (int)((SmartThermostat)_devices[1]).Temperature;
            }
            else
            {
                progressBarST1.Value = 16;
            }
            if (_devices[2].Status)
            {
                progressBarSL2.Value = ((SmartLight)_devices[2]).BrightnessLevel;
            }
            else
            {
                progressBarSL2.Value = 0;
            }
            if (_devices[3].Status)
            {
                progressBarSL3.Value = ((SmartLight)_devices[3]).BrightnessLevel;
            }
            else
            {
                progressBarSL3.Value = 0;
            }

            buttonSL1.Text = _devices[0].Status ? "Turn Off" : "Turn On";
            buttonST1.Text = _devices[1].Status ? "Turn Off" : "Turn On";
            buttonSL2.Text = _devices[2].Status ? "Turn Off" : "Turn On";
            buttonSL3.Text = _devices[3].Status ? "Turn Off" : "Turn On";
        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonSL1_Click(object sender, EventArgs e)
        {
            _devices[0].Status = !_devices[0].Status;
            updateDeviceStatus();
        }

        private void buttonST1_Click(object sender, EventArgs e)
        {
            _devices[1].Status = !_devices[1].Status;
            updateDeviceStatus();
        }
        private void buttonSL2_Click(object sender, EventArgs e)
        {
            _devices[2].Status = !_devices[2].Status;
            updateDeviceStatus();
        }

      
        private void buttonSL3_Click(object sender, EventArgs e)
        {
            _devices[3].Status = !_devices[3].Status;
            updateDeviceStatus();
        }

      
    }
}
