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
    public partial class Chambres : Form
    {
        public Chambres()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\HP\OneDrive\Documents\GestHEtudiant.mdf;Integrated Security=True;Connect Timeout=30");
        void FillRoomDGV()
        {
            Con.Open();
            String myqeury = "Select * from Room_tbl";
            SqlDataAdapter da = new SqlDataAdapter(myqeury, Con);
            SqlCommandBuilder build = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            RoomDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Chambres_Load(object sender, EventArgs e)
        {
            FillRoomDGV();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 Home = new Form1();
            Home.Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Form1 Home = new Form1();
            Home.Show();
            this.Hide();
            Hide();
        }
        String RoomBooked;
        private void button1_Click(object sender, EventArgs e)
        {
            
            if(RoomNumtb.Text == "")
            {
                MessageBox.Show("Veuillez entrer le Numéro de la Chambre");
            }
            else
            {
                if (YesRadio.Checked == true)
                    RoomBooked = "Occupé";
                else
                    RoomBooked = "Libérer";
                Con.Open();
                String  query = "insert into Room_tbl values("+RoomNumtb.Text+",'"+RoomStatusCb.SelectedItem.ToString()+"','"+ RoomBooked+ "')";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("La chambre a été ajouter avec succès");
                Con.Close();
                FillRoomDGV();
            }
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (RoomNumtb.Text == "")
            {
                MessageBox.Show("Veuillez entrer le Numéro de la Chambre");
            }
            else
            {
                
                Con.Open();
                String query = "delete from Room_tbl where NumChambre="+RoomNumtb.Text+"";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("La chambre a été supprimer avec succès");
                Con.Close();
                FillRoomDGV();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (RoomNumtb.Text == "")
            {
                MessageBox.Show("Veuillez entrer le Numéro de la Chambre");
            }
            else
            {
                if (YesRadio.Checked == true)
                    RoomBooked = "Occupé";
                else
                    RoomBooked = "Libérer";
                Con.Open();
                String query = "UPDATE Room_tbl SET EtatChambre = '" + RoomStatusCb.Text + "', Reservée = '" + RoomBooked + "' WHERE NumChambre = " + RoomNumtb.Text;
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("La chambre a été modifier avec succès");
                Con.Close();
                FillRoomDGV();
            }
        }

        private void RoomDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //RoomNumtb.Text = RoomDGV.SelectedRows[0].Cells[0].Value.ToString();
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = RoomDGV.Rows[e.RowIndex];

                RoomNumtb.Text = row.Cells[0].Value.ToString(); // NumChambre normalement en 1ère colonne
                RoomStatusCb.Text = row.Cells[1].Value.ToString(); // État chambre
                                                                   
            }
        }
    }
}
