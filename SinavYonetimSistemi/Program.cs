using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SorumlulukSınavı_Deneme2;

namespace SorumlulukSınavı_Deneme2
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Composition Root
            string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=DT_SorumlulukS.mdb";
            Core.Interfaces.IDatabaseService databaseService = new Infrastructure.Data.OleDbDatabaseService(connectionString);
            Core.ServiceContainer.Register<Core.Interfaces.IDatabaseService>(databaseService);

            Application.Run(new Giriş());
            
        }
    }

}
