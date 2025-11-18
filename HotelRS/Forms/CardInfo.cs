using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelRS.Forms
{
    public partial class CardInfo : Form
    {
        private PaymentForm paymentForm;

        public CardInfo(PaymentForm payment
            )
        {
            InitializeComponent();

            paymentForm = payment;
        }

        private void BtnReceiptCIF_Click(object sender, EventArgs e)
        {
            ReceiptForm receipt = new ReceiptForm(paymentForm);
            this.Hide();
            receipt.Show();
        }

        private void BtnBackPayCIF_Click(object sender, EventArgs e)
        {
            paymentForm.Show();
            this.Close();
        }

        private void BtnCancelCIF_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
