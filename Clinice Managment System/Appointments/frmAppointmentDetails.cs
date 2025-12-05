using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinice_Managment_System
{
    public partial class frmAppointmentDetails : Form
    {
        private int _AppointmentID=-1;
        public frmAppointmentDetails(int appointmentID)
        {
            InitializeComponent();
            _AppointmentID = appointmentID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this .Close();
        }

        private void frmAppointmentDetails_Load(object sender, EventArgs e)
        {
            ctrlAppointmentInfo1.LoadAppointmentInfo(_AppointmentID);
        }
    }
}
