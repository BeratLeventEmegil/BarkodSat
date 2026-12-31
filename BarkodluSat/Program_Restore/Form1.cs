using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;

namespace ProgramRestore
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void bSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Veri dosyasını seçiniz|*.bak";
            ofd.ShowDialog();
            tDosya.Text = ofd.FileName;
        }

        private void bYukle_Click(object sender, EventArgs e)
        {
            if (tDosya.Text != "")
            {
                try
                {
                    string strSql = @"data source=(LocalDb)\MSSQLLocalDb;attachdbfilename=|DataDirectory|\BarkodData.mdf;integrated security=True;MultipleActiveResultSets=True;App=EntitiyFramework";
                    Cursor.Current = Cursors.WaitCursor;
                    string yedekyolu = tDosya.Text;
                    Application.DoEvents();
                    string str = Application.StartupPath + @"\BarkodData.mdf";
                    using (SqlConnection connection = new SqlConnection(strSql))
                    {
                        connection.Open();
                        SqlCommand isle = new SqlCommand(@"USE Master; If Exists(Select * From sys.databases where name='BarkodData') Drop Database[" + str + "];RESTORE DAYABASE[" + str + "] FROM DISK=N'" + tDosya.Text + "'", connection);
                        isle.ExecuteNonQuery();
                        connection.Close();
                    }
                    MessageBox.Show("Veriler yüklendi");
                    Process.Start(Application.StartupPath + @"\BarkodSat.exe");
                    Cursor.Current = Cursors.Default;
                    Application.Exit();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
        }
    }
}
