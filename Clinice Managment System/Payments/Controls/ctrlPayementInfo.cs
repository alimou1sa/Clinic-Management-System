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
    public partial class ctrlPayementInfo : UserControl
    {
        public ctrlPayementInfo()
        {
            InitializeComponent();
        }

        private clsPayment _Payment;

        private int? _PaymentID;

        public int PaymentID
        {
            get { return _PaymentID.Value; }
        }

        public clsPayment SelectedPaymentInfo
        {
            get { return _Payment; }
        }


        public void LoadPaymentInfo(int PaymentID)
        {
            _Payment = clsPayment.Find(PaymentID);
            if (_Payment == null)
            {
                ResetPaymentInfo();
                MessageBox.Show("No Payment with PaymentID = " + PaymentID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillPaymentInfo();
        }

        private void _FillPaymentInfo()
        {

            _PaymentID = _Payment.PaymentID;

            lblPaymentID.Text = _Payment.PaymentID.ToString();
            lblPaymentDate.Text = _Payment.PaymentDate.ToString("yyyy:MM:dd");
            lblNotes.Text = _Payment.Notes.ToString();
            lblAmountPaid.Text =_Payment.AmountPaid.ToString();
            lblpaymentMethod.Text =_Payment.paymentMethod;

        }

        public void ResetPaymentInfo()
        {
            _PaymentID = -1;

            lblPaymentID.Text = "[????]";
            lblPaymentDate.Text = "[????]";
            lblNotes.Text = "[????]";
            lblAmountPaid.Text = "[????]";
            lblpaymentMethod.Text = "[????]";
        }

    }
}
