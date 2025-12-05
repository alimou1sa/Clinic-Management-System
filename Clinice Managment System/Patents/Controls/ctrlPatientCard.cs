using Clinic__BusinessLayer;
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
    public partial class ctrlPatientCard : UserControl
    {
        public ctrlPatientCard()
        {
            InitializeComponent();
        }


        private clsPatient _Patient = null;

        private int? _PatientID = null;

        private string _NationalNo = "";


        public string NationalNo
        {
            get { return _NationalNo; }
        }

        public int? PatientID
        {
            get { return _PatientID; }
        }

        public clsPatient SelectedPatientInfo
        {
            get { return _Patient; }
        }



        public void LoadPatientInfo(int PatientID)
        {
            _Patient = clsPatient.Find(PatientID);
            if (_Patient == null)
            {
                ResetPatientInfo();
                MessageBox.Show("No Patient with PatientID = " + PatientID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ctrlPersonCard1.LoadPersonInfo(_Patient.PersonID);
            _FillPatientInfo();
        }
        private void _FillPatientInfo()
        {
            _PatientID = _Patient.PatientID;
            lblPatientID.Text = _Patient.PatientID.ToString();
        }

        public void ResetPatientInfo()
        {
            ctrlPersonCard1.ResetPersonInfo();
            _PatientID = null;
            lblPatientID.Text = "[????]";
        }


    }
}
