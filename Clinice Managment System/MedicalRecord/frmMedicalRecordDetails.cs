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
    public partial class frmMedicalRecordDetails : Form
    {
        private int? _MedicalecordID;
        public frmMedicalRecordDetails(int MedicalRecordID)
        {
            InitializeComponent();
            _MedicalecordID = MedicalRecordID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this .Close();
        }

        private void frmMedicalRecordDetails_Load(object sender, EventArgs e)
        {
            ctrlMedicalRecordsInfo1.LoadMedicalRecordInfo(_MedicalecordID.Value);
        }
    }
}
