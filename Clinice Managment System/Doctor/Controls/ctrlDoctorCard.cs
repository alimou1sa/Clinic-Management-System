using Clinic__BusinessLayer;
using Clinice_Managment_System.Properties;
using Library_Business;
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
    public partial class ctrlDoctorCard : UserControl
    {
        public ctrlDoctorCard()
        {
            InitializeComponent();
        }


        private clsDoctor _Doctor=null;

        private int? _DoctorID;

        private string _NationalNo = "";


        public string NationalNo
        {
            get { return _NationalNo; }
        }

        public int? DoctorID
        {
            get { return _DoctorID; }
        }

        public clsDoctor SelectedDoctorInfo
        {
            get { return _Doctor; }
        }


        public void LoadDoctorInfo(int DoctorID)
        {
            _Doctor = clsDoctor.Find(DoctorID);
            if (_Doctor == null)
            {
                ResetDoctorInfo();
                MessageBox.Show("No Doctor with DoctorID = " + DoctorID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
             ctrlPersonCard1.LoadPersonInfo(_Doctor.PersonID);
            _FillDoctorInfo();
        }
        private void _FillDoctorInfo()
        {
            _DoctorID = _Doctor.DoctorID;
            lblDoctorID.Text = _Doctor.DoctorID.ToString();
            lblSpecialization.Text = _Doctor.Specialization;

        }

        public void ResetDoctorInfo()
        {
            ctrlPersonCard1.ResetPersonInfo();
            _DoctorID =null;
            lblDoctorID.Text = "[????]";
            lblSpecialization.Text = "[????]";
        }

    }
}
