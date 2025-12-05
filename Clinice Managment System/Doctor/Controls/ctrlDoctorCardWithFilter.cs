using Clinic__BusinessLayer;
using Library_Manegment_System;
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
    public partial class ctrlDoctorCardWithFilter : UserControl
    {
        public ctrlDoctorCardWithFilter()
        {
            InitializeComponent();
        }
        public class DoctorSelectedEventArgs : EventArgs
        {
            public int PersonID { get; }

            public DoctorSelectedEventArgs(int PersonID)
            {
                this.PersonID = PersonID;
            }

        }

        public event EventHandler<DoctorSelectedEventArgs> OnDoctorSelected;

        public void DoctorSelected(int PersonID)
        {
            DoctorSelected(new DoctorSelectedEventArgs(PersonID));
        }

        protected virtual void DoctorSelected(DoctorSelectedEventArgs e)
        {
            OnDoctorSelected?.Invoke(this, e);
        }

        private bool _ShowAddDoctor = true;
        public bool ShowAddDoctor
        {
            get
            {
                return _ShowAddDoctor;
            }
            set
            {
                _ShowAddDoctor = value;
                btnAddNew.Visible = _ShowAddDoctor;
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
             
        private int? _DoctorID;

        public int? DoctorID
        {
            get { return ctrlDoctorCard1.DoctorID; }
        }

        public clsPeople SelectedDoctorInfo
        {
            get { return ctrlDoctorCard1.SelectedDoctorInfo; }
        }
        public void LoadDoctorInfo(int DoctorID)
        {

            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Text = DoctorID.ToString();
            FindNow();

        }

        private void FindNow()
        {
            switch (cbFilterBy.Text)
            {
                case "DoctorID":
                    ctrlDoctorCard1.LoadDoctorInfo(int.Parse(txtFilterValue.Text));
                    break;

                default:
                    break;
            }

            if (OnDoctorSelected != null && FilterEnabled)
                DoctorSelected(ctrlDoctorCard1.DoctorID.Value);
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

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {

                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            FindNow();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void ctrlDoctorCard1_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }
        private void DataBackEvent(object sender, int DoctorID)
        {

            cbFilterBy.SelectedIndex = 1;
            txtFilterValue.Text = DoctorID.ToString();
            ctrlDoctorCard1.LoadDoctorInfo(DoctorID);
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddUpdateDoctor frmAddUpdateDoctor = new frmAddUpdateDoctor();
            frmAddUpdateDoctor.DataBack += DataBackEvent;
            frmAddUpdateDoctor.ShowDialog();
        }

        public void FilterFocus()
        {
            txtFilterValue.Focus();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {

                btnFind.PerformClick();
            }


            if (cbFilterBy.Text == "DoctorID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
