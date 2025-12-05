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
    public partial class Main : Form
    {
        frmLogin _frmLogin;
        public Main(frmLogin form)
        {
            InitializeComponent();
            _frmLogin = form;
        }

        private  bool  _CheckUsersAccessPermission(clsUsers.enPermissions permissions)
        {
            if (!clsGlobal.CurrentUser.CheckAccessPermission(permissions))
            {
                MessageBox.Show(" Access Denied! Contact your Admin..");
                return false ;
            }

            return true ;
        }

        public  void OpenChildForm(Form childForm, Panel panel,clsUsers.enPermissions permissions)
        {
            if (!_CheckUsersAccessPermission(permissions)) return;
                

            try
            {
                childForm.TopLevel = false;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.Dock = DockStyle.Fill;
                panel.Controls.Add(childForm);
                panel.Tag = childForm;
                childForm.BringToFront();
                childForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while opening the child form: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        private void Form1_Load(object sender, EventArgs e)
        {
            OpenChildForm(new frmHome(), panel1, clsUsers.enPermissions.FullAccess);
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmManageDoctors(), panel1,clsUsers.enPermissions.ManageDoctors);
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmManageUsers(), panel1,clsUsers.enPermissions.ManageUsers);

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmManagePatients(), panel1,clsUsers.enPermissions.ManagePatients);
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmManagePayments(), panel1,clsUsers.enPermissions.ManagePayments);
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmManageMedicalRecords(), panel1,clsUsers.enPermissions.ManageMedicalRecord);
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmManageAppointments(), panel1,clsUsers.enPermissions.ManageAppointments);
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            frmLogin frmLogin = new frmLogin();
            this.Hide();
            frmLogin.ShowDialog();
   
        }

        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            clsGlobal.CurrentUser = null;
            if (clsGlobal.CurrentUser == null)
                Application.Exit();
        }

        private void btnChangePassowrd_Click(object sender, EventArgs e)
        {
            frmChangePassword frmChangePassword = new frmChangePassword(clsGlobal.CurrentUser.UserID);
                frmChangePassword.Show();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHome(), panel1, clsUsers.enPermissions.FullAccess);
        }

        private void guna2Button8_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmManagePrescriptions(), panel1, clsUsers.enPermissions.ManagePerscriptions);
        }
    }
}
