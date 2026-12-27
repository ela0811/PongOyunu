using System;
using System.Windows.Forms;

namespace PongOyunu
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Program açılırken veritabanı ve tablolar oluşturulur (zaten varsa dokunulmaz).
            try
            {
                Veritabani.Olustur();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı oluşturulamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // İlk açılan ekran: Giriş formu
            Application.Run(new GirisForm());
        }
    }
}