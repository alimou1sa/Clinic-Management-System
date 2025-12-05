
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
 using Clinic__DataAccessLayer ;
    
namespace Clinic__BusinessLayer
{
    public class clsPayment
    {


        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;


        public int PaymentID { set; get; }

        public DateTime PaymentDate { set; get; }

        public string paymentMethod { set; get; }

        public int AmountPaid { set; get; }

        public string Notes { set; get; }

        private clsPayment(int PaymentID, DateTime PaymentDate, string paymentMethod, int AmountPaid, string Notes)
        {
            this.PaymentID = PaymentID;
            this.PaymentDate = PaymentDate;

            this.paymentMethod = paymentMethod;

            this.AmountPaid = AmountPaid;

            this.Notes = Notes;
            Mode = enMode.Update;
        }


        public clsPayment()
        {
            this.PaymentID = -1;

            this.PaymentDate = DateTime.MinValue;

            this.paymentMethod = "";

            this.AmountPaid = -1;

            this.Notes = "";
            Mode = enMode.AddNew;
        }



        public static async Task<DataTable> GetAllPayment()
        {
            return await clsPaymentData.GetAllPayment();
        }



        private async Task<bool> _AddNewPayment()
        {
            this.PaymentID = await clsPaymentData.AddNewPayment(this.PaymentDate, this.paymentMethod, this.AmountPaid, this.Notes);

            return (this.PaymentID != -1);

        }


        private async Task<bool> _UpdatePayment()
        {
            return await clsPaymentData.UpdatePayment(this.PaymentID, this.PaymentDate, this.paymentMethod, this.AmountPaid, this.Notes);

        }


        public static clsPayment Find(int PaymentID)
        {
            DateTime PaymentDate = DateTime.MinValue;
            string paymentMethod = "";
            int AmountPaid = -1;
            string Notes = "";
            if (clsPaymentData.GetPaymentInfoByID(PaymentID, ref PaymentDate, ref paymentMethod, ref AmountPaid, ref Notes))
                return new clsPayment(PaymentID, PaymentDate, paymentMethod, AmountPaid, Notes);
            else
                return null;
        }



        public async Task<bool> Save()
        {


            switch (Mode)
            {
                case enMode.AddNew:
                    if (await _AddNewPayment())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return await _UpdatePayment();

            }

            return false;
        }



        public async Task<bool> Delete()
        {
            return await clsPaymentData.DeletePayment(this.PaymentID);
        }






    }   

}  