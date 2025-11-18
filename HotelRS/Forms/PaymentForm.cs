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
    public partial class PaymentForm : Form
    {
        private Form reserveForm;
        public PaymentForm(ReservationForm reserve)
        {
            InitializeComponent();

            reserveForm = reserve;
        }

        private void BtnBackResPayF_Click(object sender, EventArgs e)
        {
            if (reserveForm != null && !reserveForm.IsDisposed)
                reserveForm.Show();
            this.Close();
        }

        private void BtnCancelPayF_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnCardInfoF_Click(object sender, EventArgs e)
        {
            CardInfo card = new CardInfo(this);
            this.Hide();
            card.Show();
        }

        private void BtnReceiptPay_Click(object sender, EventArgs e)
        {
            ReceiptForm receipt = new ReceiptForm(this);
            this.Hide();
            receipt.Show();
        }
    }
}
