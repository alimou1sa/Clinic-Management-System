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
    public partial class ctrlMedicalRecordsInfo : UserControl
    {
        public ctrlMedicalRecordsInfo()
        {
            InitializeComponent();
        }


        private clsMedicalRecord _MedicalRecord;

        private int? _MedicalRecordID;

        public int MedicalRecordID
        {
            get { return _MedicalRecordID.Value; }
        }

        public clsMedicalRecord SelectedMedicalRecordInfo
        {
            get { return _MedicalRecord; }
        }

        public void LoadMedicalRecordInfo(int MedicalRecordID)
        {
            _MedicalRecord = clsMedicalRecord.Find(MedicalRecordID);
            if (_MedicalRecord == null)
            {
                ResetMedicalRecordInfo();
                MessageBox.Show("No MedicalRecord with MedicalRecordID = " + MedicalRecordID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillMedicalRecordInfo();
        }

        private void _FillMedicalRecordInfo()
        {

            _MedicalRecordID = _MedicalRecord.MedicalRecordID;

            lblMedicalRecordID.Text = _MedicalRecord.MedicalRecordID.ToString();
            lblDiagnosis.Text = _MedicalRecord.Diagnosis.ToString();
            lblNotes.Text = _MedicalRecord.Notes.ToString();
            lblVisitDescription.Text = _MedicalRecord.visitDescription.ToString();

        }

        public void ResetMedicalRecordInfo()
        {
            _MedicalRecordID = -1;

            lblMedicalRecordID.Text = "[????]";
            lblDiagnosis.Text = "[????]";
            lblNotes.Text = "[????]";
            lblVisitDescription.Text = "[????]";
        }





    }
}
