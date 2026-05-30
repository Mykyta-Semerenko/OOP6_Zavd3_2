namespace WinFormsApp6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double R;

            if (radButtonAir.Checked)
            {
                R = 287.0;
            }
            else if (radButtonAzot.Checked)
            {
                R = 296.8;
            }
            else
            {
                R = 188.9;
            }

            double Pres = (double)Pressure.Value;
            double Temp = (double)Temperature.Value;

            double Mass = Pres / (R * (Temp + 273));

            lblMass3.Text =Mass.ToString("");
        }
    }
}
