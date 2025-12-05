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
    public partial class ctrlUserCard : UserControl
    {
        public ctrlUserCard()
        {
            InitializeComponent();
        }


        private clsUsers _User = null;

        private int? _UserID = null;


        public int? UserID
        {
            get { return _UserID.Value; }
        }

        public clsUsers SelectedUserInfo
        {
            get { return _User; }
        }
        public void LoadUserInfo(int UserID)
        {
            _User = clsUsers.Find(UserID);
            if (_User == null)
            {
                ResetUserInfo();
                MessageBox.Show("No User with UserID = " + UserID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            ctrlPersonCard1.LoadPersonInfo(_User.PersonID);
            _FillUserInfo();
        }
        private void _FillUserInfo()
        {
            lblUserID.Text = _User.UserID.ToString();
            lblUserName.Text = _User.UserName.ToString();
            lblPassword.Text = _User.Password.ToString();
            txtPermissions.Text= _User.GetPermissionAsString();
        }

        public void ResetUserInfo()
        {
            ctrlPersonCard1.ResetPersonInfo();
            _UserID = null;
            lblUserID.Text = "[????]";
            lblUserName.Text = "[????]";
            lblPassword.Text = "[????]";

        }

    }
}
