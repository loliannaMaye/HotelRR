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
    public partial class ReceiptForm : Form
    {
        private Form previousForm;
        public ReceiptForm(Form previous)
        {
            InitializeComponent();

            previousForm = previous;
        }

        private void BtnBackRecptF_Click(object sender, EventArgs e)
        {
            if (previousForm != null && !previousForm.IsDisposed)
                previousForm.Show();
            this.Close();
        }
    }
}
