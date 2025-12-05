using Clinic.Class;
using Clinic__BusinessLayer;
using Clinice_Managment_System.Properties;
using Guna.UI2.WinForms;
using Library_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Library_Manegment_System.frmAddUpdatePersons;

namespace Clinice_Managment_System
{
    public partial class frmAddUpdatePatient : Form
    {
        public frmAddUpdatePatient()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmAddUpdatePatient(int PatientID)
        {
            InitializeComponent();
            _PatientID = PatientID;
            _Mode=enMode.Update;
        }

        public delegate void DataBackEventHandler(object sender, int PatientID);
        public event DataBackEventHandler DataBack;

        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int? _PatientID;
        clsPatient _Patient;
        private async Task _FillCountriesInComoboBox()
        {
            DataTable dtCountries = await clsCountries.GetListCountries();

            foreach (DataRow row in dtCountries.Rows)
            {
                cbCounties.Items.Add(row["CountryName"]);
            }
        }

        private async Task _ResetDefualtValues()
        {
            await _FillCountriesInComoboBox();
            if (_Mode == enMode.AddNew)
            {
                lblTitel.Text = "Add New Patient";
                this.Text = "Add New Patient";
                _Patient = new clsPatient();

            }
            else
            {
                lblTitel.Text = "Update Patient";
                this.Text = "Update Patient";
                btnSave.Enabled = true;
            }

            lblPatientID.Text = "[????]";


            if (rbMale.Checked)
                pbPersonImage.Image = Resources.undraw_male_avatar_zkzx;
            else
                pbPersonImage.Image = Resources.undraw_female_avatar_7t6k;

            llRemoveImage.Visible = (pbPersonImage.ImageLocation != null);

            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-20);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);


            cbCounties.SelectedIndex = 1;
            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            rbMale.Checked = true;
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
        }

        private void _LoadData()
        {

            _Patient = clsPatient.Find(_PatientID.Value);

            if (_Patient == null)
            {
                MessageBox.Show("No Patient with ID = " + _PatientID.Value, "Patient Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }


            lblPatientID.Text = _Patient.PatientID.ToString();



            lblPersonID.Text = _Patient.PersonID.ToString();
            txtFirstName.Text = _Patient.FirstName;
            txtSecondName.Text = _Patient.SecondName;
            txtThirdName.Text = _Patient.ThirdName;
            txtLastName.Text = _Patient.LastName;
            txtNationalNo.Text = _Patient.NationalNo;
            dtpDateOfBirth.Value = _Patient.DateOfBirth;

            if (_Patient.Gendor == 0)
                rbMale.Checked = true;
            else
                rbFemale.Checked = true;

            txtAddress.Text = _Patient.Address;
            txtPhone.Text = _Patient.Phone;
            txtEmail.Text = _Patient.Email;
            cbCounties.SelectedIndex = cbCounties.FindString(_Patient.CountriesInfo.CountryName);


            if (_Patient.ImagePath != "")
                pbPersonImage.ImageLocation = _Patient.ImagePath;


            llRemoveImage.Visible = (_Patient.ImagePath != "");

        }

        private bool _HandlePersonImage()
        {

            if (_Patient.ImagePath != pbPersonImage.ImageLocation)
            {
                if (_Patient.ImagePath != "")
                {

                    try
                    {
                        File.Delete(_Patient.ImagePath);
                    }
                    catch (IOException)
                    {

                    }

                }

                if (pbPersonImage.ImageLocation != null)
                {

                    string SourceImageFile = pbPersonImage.ImageLocation.ToString();

                    if (clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                    {
                        pbPersonImage.ImageLocation = SourceImageFile;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

            }
            return true;
        }

        private async void  frmAddUpdatePatient_Load(object sender, EventArgs e)
        {
            await  _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this .Close();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            if (!_HandlePersonImage())
                return;

            int NationalityCountryID = clsCountries.Find(cbCounties.Text).CountryID;

            _Patient.FirstName = txtFirstName.Text.Trim();
            _Patient.SecondName = txtSecondName.Text.Trim();
            _Patient.ThirdName = txtThirdName.Text.Trim();
            _Patient.LastName = txtLastName.Text.Trim();
            _Patient.NationalNo = txtNationalNo.Text.Trim();
            _Patient.Email = txtEmail.Text.Trim();
            _Patient.Phone = txtPhone.Text.Trim();
            _Patient.Address = txtAddress.Text.Trim();
            _Patient.DateOfBirth = dtpDateOfBirth.Value;

            if (rbMale.Checked)
                _Patient.Gendor = (byte)enGendor.Male;
            else
                _Patient.Gendor = (byte)enGendor.Female;

            _Patient.NationalityCountryID = NationalityCountryID;

            if (pbPersonImage.ImageLocation != null)
                _Patient.ImagePath = pbPersonImage.ImageLocation;
            else
                _Patient.ImagePath = "";



            if (await  _Patient.Save())
            {
                DataBack?.Invoke(this, _Patient.PatientID);
                lblPatientID.Text = _Patient.PatientID.ToString();
                lblPersonID.Text = _Patient.PersonID.ToString();
                _Mode = enMode.Update;
                lblTitel.Text = "Update Patient";
                this.Text = "Update Patient";

                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void llSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {

                string selectedFilePath = openFileDialog1.FileName;
                pbPersonImage.Load(selectedFilePath);
                llRemoveImage.Visible = true;

            }
        }

        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;



            if (rbMale.Checked)
                pbPersonImage.Image = Resources.undraw_male_avatar_zkzx;
            else
                pbPersonImage.Image = Resources.undraw_female_avatar_7t6k;

            llRemoveImage.Visible = false;
        }

        private async void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This field is required!");
                return;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }


            if (txtNationalNo.Text.Trim() != _Patient.NationalNo && await  clsPeople.isPersonExist(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "National Number is used for another person!");

            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (txtEmail.Text.Trim() == "")
                return;


            if (!clsValidation.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "Invalid Email Address Format!");
            }
            else
            {
                errorProvider1.SetError(txtEmail, null);
            }
        }

        private void rbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.undraw_male_avatar_zkzx;
        }

        private void rbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                pbPersonImage.Image = Resources.undraw_female_avatar_7t6k;
        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {


            Guna2TextBox Temp = ((Guna2TextBox)sender);
            if (string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This field is required!");
            }
            else
            {

                errorProvider1.SetError(Temp, null);
            }
        }

    }
}
