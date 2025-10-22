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
    public partial class Frais : Form
    {
        public Frais()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\HP\OneDrive\Documents\GestHEtudiant.mdf;Integrated Security=True;Connect Timeout=30");

        public void fllUsnCb()
        {
            Con.Open();

            String query = "SELECT EtdUsn from Student_tbl";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("EtdUsn", typeof(String));
            dt.Load(rdr);
            UsnCb.ValueMember = "EtdUsn";
            UsnCb.DataSource = dt;

            Con.Close();
        }
        String studname, roomname;
        public void fecthdata()
        {
            Con.Open();
            String query = "SELECT * from Student_tbl where EtdUsn= '" + UsnCb.SelectedValue.ToString() + "'";
            SqlCommand cmd = new SqlCommand(query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            foreach(DataRow dr in dt.Rows)
            {
                studname = dr["NomEtd"].ToString();
                roomname = dr["ChambreEtd"].ToString();
                StudentNameTb.Text = studname;
                RoomNumTb.Text = roomname;
            }
            Con.Close();
        }
        // Afficher les informations de paiments stockées dans la base de données (table frais)
        void FillFeesDGV()
        {
            Con.Open();
            String myqeury = "Select * from Fees_tbl";
            SqlDataAdapter da = new SqlDataAdapter(myqeury, Con);
            SqlCommandBuilder build = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            PaymentDGV.DataSource = ds.Tables[0];
            Con.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 Home = new Form1();
            Home.Show();
            this.Hide();
            Hide();

        }

        private void UsnCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            fecthdata();
        }
        // Bouton d'ajouter pour le paiement des frais de chambre par les étudiants
        private void button1_Click(object sender, EventArgs e)
        {
            if (PaymentIdTb.Text == "" || StudentNameTb.Text == "" || UsnCb.Text == "" || AmountTb.Text == "")
            {
                MessageBox.Show("Veuillez remplir toutes les informations");
            }
            else
            {
                String paymentperiode;
                paymentperiode = Periode.Value.Month.ToString() + Periode.Value.Year.ToString();
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("SELECT COUNT(*) from Fees_tbl where StudentUSN ='" + UsnCb.SelectedValue.ToString() + "' and PaymntMonth = '" + paymentperiode.ToString() + " '", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows[0][0].ToString() == "1")
                {
                    MessageBox.Show("Il n'ya pas de paiement pour vous ce mois-ci");
                }
                else
                {
                    //Con.Open();
                    String query = "insert into Fees_tbl values('" + PaymentIdTb.Text + "','" + UsnCb.SelectedValue.ToString() + "','" + StudentNameTb.Text + "','" + RoomNumTb.Text + "','" + paymentperiode + "'," + AmountTb.Text + ")";   // Periode.Text= payementperiode
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Paiement effectué avec succès");
                    
                }
                Con.Close();
                FillFeesDGV();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (PaymentIdTb.Text == "")
            {
                MessageBox.Show("Veuillez entrer l'Identifiant du Paiement");
            }
            else
            {

                Con.Open();
                String query = "delete from Fees_tbl where PaymentId='"+ PaymentIdTb.Text + "'";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Le paiement a été supprimer avec succès");
                Con.Close();
                FillFeesDGV();
            }
        }

        private void PaymentDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Vérifie que l'utilisateur a bien cliqué sur une ligne
            {
                DataGridViewRow row = PaymentDGV.Rows[e.RowIndex];

                PaymentIdTb.Text = row.Cells[0].Value.ToString();
                UsnCb.SelectedItem = row.Cells[1].Value.ToString();
                StudentNameTb.Text = row.Cells[2].Value.ToString();
                RoomNumTb.Text = row.Cells[3].Value.ToString();
                AmountTb.Text = row.Cells[5].Value.ToString();
               // UniversiteTb.Text = row.Cells[5].Value.ToString();
               // StudRoomCb.SelectedValue = row.Cells[6].Value.ToString();
               // StudStatusCb.SelectedValue = row.Cells[7].Value.ToString();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (PaymentIdTb.Text == "")
            {
                MessageBox.Show("Veuillez entrer l'Identifiant du Paiement");
            }
            else
            {
                Con.Open();
                String paymentperiode;
                paymentperiode = Periode.Value.Month.ToString() + Periode.Value.Year.ToString();
                String query = "UPDATE Fees_tbl SET StudentUSN = @StudentUSN, Studentname = @Studentname, StdRoom = @StdRoom, PaymntMonth = @PaymntMonth, Amount = @Amount WHERE PaymentId = @PaymentId";
                SqlCommand cmd = new SqlCommand(query, Con);

                cmd.Parameters.AddWithValue("@StudentUSN", UsnCb.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@Studentname", StudentNameTb.Text);
                cmd.Parameters.AddWithValue("@StdRoom", RoomNumTb.Text);
                cmd.Parameters.AddWithValue("@PaymntMonth", paymentperiode);
                cmd.Parameters.AddWithValue("@Amount", AmountTb.Text);
                cmd.Parameters.AddWithValue("@PaymentId", PaymentIdTb.Text);
                // cmd.Parameters.AddWithValue("@ChambreEtd", StudRoomCb.SelectedValue.ToString());
                // cmd.Parameters.AddWithValue("@EtatEtd", StudStatusCb.Text);
                // cmd.Parameters.AddWithValue("@EtdUsn", StudUsn.Text);

                cmd.ExecuteNonQuery();
                Con.Close();

                MessageBox.Show("Le Paiement a été modifié avec succès !");
                FillFeesDGV();

            }
        }

        private void Frais_Load(object sender, EventArgs e)
        {
            fllUsnCb();
            FillFeesDGV();

        }
    }
}
