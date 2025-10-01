using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace To_Do_Appp
{
    public partial class FormEdite : Form
    {
        public FormEdite()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
        string mydb = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=FirstApp;Integrated Security=True;Connect Timeout=30;Encrypt=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        //private object dataGridView;
        private void UpdateBtn_Click_3 (object sender, EventArgs e)
        {

            MessageBox.Show("Hello world 🤣🤣");
            using (Microsoft.Data.SqlClient.SqlConnection conn = new(mydb))
            {
                conn.Open();
                string requete = "UPDATE E_contact_App SET  FirstName = @firstName WHERE contactID = @Id";
                using (Microsoft.Data.SqlClient.SqlCommand cmd = new(requete, conn))

                {

                    cmd.Parameters.AddWithValue("@firstName", richTextBoxUpdate.Text);
                    cmd.Parameters.AddWithValue("@Id", ClientId);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Client Mis a jour");
            this.Close();



        }


    }
}
