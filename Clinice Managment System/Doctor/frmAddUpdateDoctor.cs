using Clinic.Class;
using Clinic__BusinessLayer;
using Clinice_Managment_System.Properties;
using Guna.UI2.WinForms;
using Library_Business;
using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class frmAddUpdateDoctor : Form
    {
        public delegate void DataBackEventHandler(object sender, int DoctorID);


        public event DataBackEventHandler DataBack;
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;
        private int _DoctorID = -1;
        clsDoctor _Doctor;

        public frmAddUpdateDoctor()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }

        public frmAddUpdateDoctor(int DoctorID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _DoctorID = DoctorID;
        }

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
                lblTitel.Text = "Add New Doctor";
                this.Text = "Add New Doctor";
                _Doctor = new clsDoctor();

            }
            else
            {
                lblTitel.Text = "Update Doctor";
                this.Text = "Update Doctor";
                btnSave.Enabled = true;
            }

            txtSpecialization.Text = "";


            if (rbMale.Checked)
                pbPersonImage.Image = Resources.undraw_male_avatar_zkzx;
            else
                pbPersonImage.Image = Resources.undraw_female_avatar_7t6k;

            llRemoveImage.Visible = (pbPersonImage.ImageLocation != null);

            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-20);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-110);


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

            _Doctor = clsDoctor.Find(_DoctorID);

            if (_Doctor == null)
            {
                MessageBox.Show("No Doctor with ID = " + _DoctorID, "Doctor Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();

                return;
            }


            lblDoctorID.Text = _Doctor.DoctorID.ToString();
            txtSpecialization.Text = _Doctor.Specialization.ToString();


            lblPersonID.Text = _Doctor.PersonID.ToString();
            txtFirstName.Text = _Doctor.FirstName;
            txtSecondName.Text = _Doctor.SecondName;
            txtThirdName.Text = _Doctor.ThirdName;
            txtLastName.Text = _Doctor.LastName;
            txtNationalNo.Text = _Doctor.NationalNo;
            dtpDateOfBirth.Value = _Doctor.DateOfBirth;

            if (_Doctor.Gendor == 0)
                rbMale.Checked = true;
            else
                rbFemale.Checked = true;

            txtAddress.Text = _Doctor.Address;
            txtPhone.Text = _Doctor.Phone;
            txtEmail.Text = _Doctor.Email;
            cbCounties.SelectedIndex = cbCounties .FindString(_Doctor.CountriesInfo.CountryName);


            if (_Doctor.ImagePath != "")
                pbPersonImage.ImageLocation = _Doctor.ImagePath;


            llRemoveImage.Visible = (_Doctor.ImagePath != "");

        }

        private async void frmAddUpdateDoctor_Load(object sender, EventArgs e)
        {
            await  _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private bool _HandlePersonImage()
        {

            if (_Doctor.ImagePath != pbPersonImage.ImageLocation)
            {
                if (_Doctor.ImagePath != "")
                {

                    try
                    {
                        File.Delete(_Doctor.ImagePath);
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

        private void txtSpecialization_Validating(object sender, CancelEventArgs e)
        {
            if (txtSpecialization.Text.Trim() != txtSpecialization.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtSpecialization, " does not match Password!");
            }
            else
            {
                errorProvider1.SetError(txtSpecialization, null);
            }
            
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

            int NationalityCountryID = clsCountries.Find(cbCounties .Text).CountryID;

            _Doctor.FirstName = txtFirstName.Text.Trim();
            _Doctor.SecondName = txtSecondName.Text.Trim();
            _Doctor.ThirdName = txtThirdName.Text.Trim();
            _Doctor.LastName = txtLastName.Text.Trim();
            _Doctor.NationalNo = txtNationalNo.Text.Trim();
            _Doctor.Email = txtEmail.Text.Trim();
            _Doctor.Phone = txtPhone.Text.Trim();
            _Doctor.Address = txtAddress.Text.Trim();
            _Doctor.DateOfBirth = dtpDateOfBirth.Value;

            if (rbMale.Checked)
                _Doctor.Gendor = (byte)enGendor.Male;
            else
                _Doctor.Gendor = (byte)enGendor.Female;

            _Doctor.NationalityCountryID = NationalityCountryID;

            if (pbPersonImage.ImageLocation != null)
                _Doctor.ImagePath = pbPersonImage.ImageLocation;
            else
                _Doctor.ImagePath = "";

            _Doctor.Specialization = txtSpecialization.Text.Trim();

            if (await  _Doctor.Save())
            {
                DataBack?.Invoke(this, _Doctor.DoctorID);
                lblDoctorID.Text = _Doctor.DoctorID.ToString();
                lblPersonID.Text = _Doctor.PersonID.ToString();
                _Mode = enMode.Update;
                lblTitel.Text = "Update Doctor";
                this.Text = "Update Doctor";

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


            if (txtNationalNo.Text.Trim() != _Doctor.NationalNo && await clsPeople.isPersonExist(txtNationalNo.Text.Trim()))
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
