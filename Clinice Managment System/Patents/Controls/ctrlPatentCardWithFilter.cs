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
    public partial class ctrlPatentCardWithFilter : UserControl
    {
        public ctrlPatentCardWithFilter()
        {
            InitializeComponent();
        }
        public class PatentSelectedEventArgs : EventArgs
        {
            public int PatentID { get; }

            public PatentSelectedEventArgs(int PatentID)
            {
                this.PatentID = PatentID;
            }

        }

        public event EventHandler<PatentSelectedEventArgs> OnPatentSelected;

        public void PatentSelected(int PatentID)
        {
            PatentSelected(new PatentSelectedEventArgs(PatentID));
        }

        protected virtual void PatentSelected(PatentSelectedEventArgs e)
        {
            OnPatentSelected?.Invoke(this, e);
        }

        private bool _ShowAddPatent = true;
        public bool ShowAddPatent
        {
            get
            {
                return _ShowAddPatent;
            }
            set
            {
                _ShowAddPatent = value;
                btnAddNew.Visible = _ShowAddPatent;
            }
        }

        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                gbFilters.Enabled = _FilterEnabled;
            }
        }

        private int? _PatentID;

        public int? PatentID
        {
            get { return ctrlPatientCard1.PatientID; }
        }

        public clsPatient SelectedPatientInfo
        {
            get { return ctrlPatientCard1.SelectedPatientInfo; }
        }
        private void ctrlPatientCard1_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }

        public void LoadPatientInfo(int PatientID)
        {

            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Text = PatientID.ToString();
            FindNow();

        }

        private void FindNow()
        {
            switch (cbFilterBy.Text)
            {
                case "PatintID":
                    ctrlPatientCard1.LoadPatientInfo(int.Parse(txtFilterValue.Text));
                    break;

                default:
                    break;
            }

            if (OnPatentSelected != null && FilterEnabled)
                PatentSelected(ctrlPatientCard1.PatientID.Value);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilterValue.Text.Trim()))
            {
                //e.co = true;
                errorProvider1.SetError(txtFilterValue, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(txtFilterValue, null);
            }
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {

                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            FindNow();
        }
        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void DataBackEvent(object sender, int PatientID)
        {

            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Text = PatientID.ToString();
            ctrlPatientCard1.LoadPatientInfo(PatientID);
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddUpdatePatient frmAddUpdate = new frmAddUpdatePatient();
            frmAddUpdate.DataBack += DataBackEvent;

            frmAddUpdate.ShowDialog();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {

                btnFind.PerformClick();
            }


            if (cbFilterBy.Text == "PatintID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
