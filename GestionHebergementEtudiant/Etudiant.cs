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
    public partial class Etudiant : Form
    {
        public Etudiant()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\HP\OneDrive\Documents\GestHEtudiant.mdf;Integrated Security=True;Connect Timeout=30");
        void FillStudentDGV()
        {
            Con.Open();
            String myqeury = "Select * from Student_tbl";
            SqlDataAdapter da = new SqlDataAdapter(myqeury, Con);
            SqlCommandBuilder build = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            StudentDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        void FillRoomCombobox()
        {
            Con.Open();

            String query = "select * from Room_tbl"; //where EtatChambre ='"+"Active"+"' and Reservée ='"+"Free"+"' 
            //String query = "SELECT NumChambre FROM Room_tbl WHERE EtatChambre = 'Disponible' AND Reservée = 'Libérer'";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("NumChambre", typeof(int));
            dt.Load(rdr);
            StudRoomCb.ValueMember = "NumChambre";
            StudRoomCb.DataSource = dt;

            Con.Close();
        }
        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (StudUsn.Text == "")
            {
                MessageBox.Show("Veuillez entrer le Matricule de l'étudiant");
            }
            else
            {
               // Con.Open();
                //String query = "update Student_tbl set NomEtd = '" + StudName.Text + "',NomPapa='" + FatherName.Text + "',NomMaman='" + MotherName.Text + "',AdresseEtd='" + AddressTb.Text + "',Universite='" + UniversiteTb.Text + "',ChambreEtd='" +StudRoomCb.SelectedValue.ToString() + "',EtatEtd='" +StudStatusCb.SelectedValue.ToString() + "'where EtdUsn='" + StudUsn.Text + "";
                //SqlCommand cmd = new SqlCommand(query, Con);
                //cmd.ExecuteNonQuery();
                //MessageBox.Show("L'étudiant a été modifier avec succès");
                //Con.Close();
                //FillStudentDGV();

                Con.Open();
                String query = "UPDATE Student_tbl SET NomEtd = @NomEtd, NomPapa = @NomPapa, NomMaman = @NomMaman, AdresseEtd = @AdresseEtd, Universite = @Universite, ChambreEtd = @ChambreEtd, EtatEtd = @EtatEtd WHERE EtdUsn = @EtdUsn";
                SqlCommand cmd = new SqlCommand(query, Con);

                cmd.Parameters.AddWithValue("@NomEtd", StudName.Text);
                cmd.Parameters.AddWithValue("@NomPapa", FatherName.Text);
                cmd.Parameters.AddWithValue("@NomMaman", MotherName.Text);
                cmd.Parameters.AddWithValue("@AdresseEtd", AddressTb.Text);
                cmd.Parameters.AddWithValue("@Universite", UniversiteTb.Text);
                cmd.Parameters.AddWithValue("@ChambreEtd", StudRoomCb.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@EtatEtd", StudStatusCb.Text);
                cmd.Parameters.AddWithValue("@EtdUsn", StudUsn.Text);

                cmd.ExecuteNonQuery();
                Con.Close();

                MessageBox.Show("L'étudiant a été modifié avec succès !");
                FillStudentDGV();

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (StudUsn.Text == "" || StudName.Text == "" || FatherName.Text == "" || MotherName.Text == "" || AddressTb.Text == "" || UniversiteTb.Text == "")
            {
                MessageBox.Show("Veuillez entrer votre Matricule");
            }
            else
            {
                Con.Open();
                String query = "insert into Student_tbl values('" + StudUsn.Text + "','" + StudName.Text + "','" + FatherName.Text + "','" + MotherName.Text + "','" + AddressTb.Text + "','" + UniversiteTb.Text + "','" + StudRoomCb.SelectedValue.ToString() + "','" + StudStatusCb.SelectedItem.ToString() + "')";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("L'étudiant a été ajouter avec succès");
                Con.Close();
                FillStudentDGV();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 Home = new Form1();
            Home.Show();
            this.Hide();
            Hide();
        }

        private void StudentDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //StudUsn.Text = StudentDGV.SelectedRows[0].Cells[0].Value.ToString();
            if (e.RowIndex >= 0) // Vérifie que l'utilisateur a bien cliqué sur une ligne
            {
                DataGridViewRow row = StudentDGV.Rows[e.RowIndex];

                StudUsn.Text = row.Cells[0].Value.ToString();
                StudName.Text = row.Cells[1].Value.ToString();
                FatherName.Text = row.Cells[2].Value.ToString();
                MotherName.Text = row.Cells[3].Value.ToString();
                AddressTb.Text = row.Cells[4].Value.ToString();
                UniversiteTb.Text = row.Cells[5].Value.ToString();
                StudRoomCb.SelectedValue = row.Cells[6].Value.ToString();
                StudStatusCb.SelectedValue = row.Cells[7].Value.ToString();
            }
        

    }

    private void Etudiant_Load(object sender, EventArgs e)
        {
            FillStudentDGV();
            FillRoomCombobox();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (StudUsn.Text == "")
            {
                MessageBox.Show("Veuillez entrer le Matricule de l'étudiant");
            }
            else
            {

                Con.Open();
                String query = "delete from Student_tbl where EtdUsn='" + StudUsn.Text + "'";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("L'étudiant a été supprimer avec succès");
                Con.Close();
                FillStudentDGV();
            }
        }

        private void StudRoomCb_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
