using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GestionHebergementEtudiant
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            if (LoginTb.Text == "" || PassTb.Text == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs !");
                return;
            }

            try
            {
                //SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\HP\OneDrive\Documents\GestHEtudiant.mdf;Integrated Security=True;Connect Timeout=30");
                //string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\GestionHebergement.mdf;Integrated Security=True";

                string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\HP\OneDrive\Documents\GestHEtudiant.mdf;Integrated Security=True;Connect Timeout=30";
                SqlConnection Con = new SqlConnection(connectionString);
                Con.Open();

                string query = "SELECT COUNT(*) FROM Admin_tbl WHERE Login = @login AND Password = @pass";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.Parameters.AddWithValue("@login", LoginTb.Text);
                cmd.Parameters.AddWithValue("@pass", PassTb.Text);

                int count = (int)cmd.ExecuteScalar();

                if (count == 1)
                {
                    Form1 mainForm = new Form1(); //  Affichage du menu principal
                    mainForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Login ou mot de passe incorrect !");
                }

                Con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
