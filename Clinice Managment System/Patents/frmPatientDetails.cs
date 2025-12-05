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
    public partial class frmPatientDetails : Form
    {
        private int? _PatientID;
        public frmPatientDetails(int PatientID)
        {
            InitializeComponent();
            _PatientID=PatientID;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this .Close();
        }

        private void frmPatientDetails_Load(object sender, EventArgs e)
        {
            ctrlPatientCard1.LoadPatientInfo(_PatientID.Value);
        }
    }
}
