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
    public partial class frmPaymentDetails : Form
    {
        private int? _PaymentID;
        public frmPaymentDetails(int PaymentID)
        {
            InitializeComponent();
            _PaymentID = PaymentID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmPaymentDetails_Load(object sender, EventArgs e)
        {
            ctrlPayementInfo1.LoadPaymentInfo(_PaymentID.Value);
        }
    }
}
