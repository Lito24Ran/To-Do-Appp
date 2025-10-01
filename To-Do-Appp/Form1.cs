//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace To_Do_Appp
{
    public partial class Form1 : Form
    {
        string mydb = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=FirstApp;Integrated Security=True;Connect Timeout=30;Encrypt=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        //private object dataGridView;

        //public int Id { get; set; }
        //public string inputText { get; set; }

        private DataGridView dataGridView;
        public Form1()
        {
            InitializeComponent();
            dataGridView = new DataGridView();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AffichageDesDonnees();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            string inputChamp = textBox1.Text;

            if (inputChamp == "")
            {
                MessageBox.Show("Entrer quelque chose shite !!");
                return;
            }

            SqlConnection conn = new SqlConnection(mydb);

            try
            {
                conn.Open();

                string requete = "INSERT INTO E_contact_App (FirstName) VALUES (@inputText)";
                SqlCommand cmd = new SqlCommand(requete, conn);

                cmd.Parameters.AddWithValue("@inputText", inputChamp);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Tâche ajoutée avec succès !");
                textBox1.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        //private DataGridView  dataGridView;

        // ... dans le constructeur ou via le concepteur, assurez-vous que dataGridView1 est bien initialisé

        private void AffichageDesDonnees()
        {
            //SqlConnection conn = new SqlConnection(mydb);
            //try
            //{
            //    conn.Open();

            //    string data = "SELECT * FROM E_conta
            //    ct_App";
            //    SqlDataAdapter adapter = new SqlDataAdapter(data, conn);
            //    DataTable table = new DataTable();
            //    adapter.Fill(table);
            //    dataGridView.DataSource = table; // Utilisez le vrai contrôle DataGridView
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    conn.Close();
            //}
            string query = "SELECT * FROM E_contact_App";

            using (SqlConnection conn = new SqlConnection(mydb))
            {
                try
                {
                    conn.Open();
                  



                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);   
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;

                    // Modifier les titres des colonnes
                    dataGridView1.Columns["FirstName"].HeaderText = "Prénom";
                    dataGridView1.Columns["LastName"].HeaderText = "Nom";
                    dataGridView1.Columns["ContactID"].HeaderText = "ID"; 
                    
                    //SqlCommand cmd = new SqlCommand(query, conn);
                    //SqlDataReader reader = cmd.ExecuteReader();
                    // Vide le contenu avant d'afficher

                    //while (reader.Read())
                    //{
                    //    string titre = reader["FirstName"]?.ToString().ToUpper() ?? "";
                    //    int id = Convert.ToInt32(reader["ContactID"]);
                    //    dataGridView1.Columns[titre].HeaderText = "Prenom";
                    //    dataGridView1.Columns[id].HeaderText = "ID";
                    //    dataGridView1.ForeColor = Color.Black;
                    //}


                    //reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur: " + ex.Message);
                }
            }


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           if (e.RowIndex >= 0) // S'assurer que ce n’est pas l’en-tête
           {
               DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

               // Lire la valeur de la colonne "ContactID"
               int contactId = Convert.ToInt32(row.Cells["ContactID"].Value);

               MessageBox.Show("ID sélectionné : " + contactId);
           }
       }


        private void btnUpdate_Click (object sender, EventArgs e)
        {
            //MessageBox.Show("Vous souhaitez updater?");
            if (dataGridView1.SelectedRows.Count > 0)
            {
                //Recuperation de l' ID a la bdd
                int contacId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ContactID"].Value);

                var row = dataGridView1.SelectedRows[0];

                //int id = Convert.ToInt32(row.Cells["Id"].Value);
                string prenom = row.Cells["FirstName"].Value.ToString();
               
                

                // Ity ilay Form avy any @ le FormEdite.cs no foronnina
                FormEdite editForm = new FormEdite();

                //Eto mandefa an' ilay izy any

                editForm.ClientId = contacId;
                editForm.FirstName = prenom;
                //Ity no mampiseo ilay EditForm
                editForm.ShowDialog();
              
                //Connecion a la bdd
                //SqlConnection conn = new SqlConnection(mydb);

                //conn.Open();

                //string requete = "UPDATE E_contact_App SET FirstName = @firstName WHERE contactID = @Id";
                //SqlCommand cmd = new SqlCommand(requete, conn);

                //cmd.Parameters.AddWithValue("@firstname", "Good");
                //cmd.Parameters.AddWithValue("@Id", contacId);

                //int ligneUpdating = cmd.ExecuteNonQuery();

                //if (ligneUpdating > 0)
                //{
                //    MessageBox.Show("Client Modifier");
                //}
                //else
                //{
                //    MessageBox.Show("None client are Updatting");
                //}
            }
            else
            {
                MessageBox.Show("Choisisez un client a modifier");
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Voulez vous supprimer ?");

            if (dataGridView1.SelectedRows.Count > 0)
            {
                int contactId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ContactID"].Value);
                SqlConnection conn = new SqlConnection(mydb);
                conn.Open();

                string requete = "DELETE FROM E_contact_App WHERE contactID = @Id";
                SqlCommand cmd = new SqlCommand(requete, conn);
                cmd.Parameters.AddWithValue("@Id", contactId);

                int lignesAffectees = cmd.ExecuteNonQuery();

                if (lignesAffectees > 0)
                {
                    MessageBox.Show("Client supprimé avec succès !");
                }
                else
                {
                    MessageBox.Show("Aucun client trouvé avec cet ID.");
                }


                MessageBox.Show("ID à supprimer : " + contactId);


            }
            else
            {
                MessageBox.Show("Sélectionnez une ligne d'abord.");
            }

        }

    }
}

