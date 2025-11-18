using HotelRS.Forms;
using HotelRS.Presenters;
using HotelRS.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelRS
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string connectionString = "Data Source=SHION\\SQLEXPRESS;Initial Catalog=HotelRS;Integrated Security=True";
            IGuestInterface repo = new GuestRepository(connectionString);

            GuestInformation view = new GuestInformation(); // your DataGridView form

            GuestPresenter presenter = new GuestPresenter(view, repo);

            Application.Run(new Dashboard());
        }
    }
}
    