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
    public partial class Employe : Form
    {
        public Employe()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\HP\OneDrive\Documents\GestHEtudiant.mdf;Integrated Security=True;Connect Timeout=30");
        void FillEmployeeDGV()
        {
            Con.Open();
            String myqeury = "Select * from Employee_tbl";
            SqlDataAdapter da = new SqlDataAdapter(myqeury, Con);
            SqlCommandBuilder build = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            EmployeeDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Employe_Load(object sender, EventArgs e)
        {
            FillEmployeeDGV();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 Home = new Form1();
            Home.Show();
            this.Hide();
            Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (EmpIdTb.Text == "" || EmpNameTb.Text == "" || EmpPhoneTb.Text == "" || EmpAddTb.Text == "") 
            {
                MessageBox.Show("Veuillez entrer votre Matricule");
            }
            else
            {
                Con.Open();

                String query = "insert into Employee_tbl values('" + EmpIdTb.Text + "','" + EmpNameTb.Text + "','" + EmpPhoneTb.Text + "','" + EmpAddTb.Text + "','" + EmpPositionCb.SelectedItem.ToString() + "','" + EmpStatusCb.SelectedItem.ToString() + "')";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.ExecuteNonQuery();

                MessageBox.Show("L'employé-e a été ajouter avec succès");
                Con.Close();
                FillEmployeeDGV();
            }
        }

        private void EmployeeDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //StudUsn.Text = StudentDGV.SelectedRows[0].Cells[0].Value.ToString();
            if (e.RowIndex >= 0) // Vérifie que l'utilisateur a bien cliqué sur une ligne
            {
                DataGridViewRow row = EmployeeDGV.Rows[e.RowIndex];

                EmpIdTb.Text = row.Cells[0].Value.ToString();
                EmpNameTb.Text = row.Cells[1].Value.ToString();
                EmpPhoneTb.Text = row.Cells[2].Value.ToString();
                EmpAddTb.Text = row.Cells[3].Value.ToString();
               // AddressTb.Text = row.Cells[4].Value.ToString();
                //UniversiteTb.Text = row.Cells[5].Value.ToString();
                EmpPositionCb.SelectedItem = row.Cells[4].Value.ToString();
                EmpStatusCb.SelectedItem = row.Cells[5].Value.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (EmpIdTb.Text == "")
            {
                MessageBox.Show("Veuillez entrer le Matricule de l'étudiant");
            }
            else
            {

                Con.Open();
                String query = "delete from Employee_tbl where EmpId='" + EmpIdTb.Text + "'";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("L'employé-e a été supprimer avec succès");
                Con.Close();
                FillEmployeeDGV();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (EmpIdTb.Text == "" || EmpNameTb.Text == "" || EmpPhoneTb.Text == "" || EmpAddTb.Text == "" || EmpPositionCb.SelectedItem.ToString() == "" || EmpStatusCb.SelectedItem.ToString() == "")
            {
                MessageBox.Show("Veuillez remplir toutes les informations de l'employé-e");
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
                String query = "UPDATE Employee_tbl SET EmpName = @EmpName, EmpPhone = @EmpPhone, EmpAddress = @EmpAddress, EmpPos = @EmpPos, EmpStatus = @EmpStatus WHERE EmpId = @EmpId";
                SqlCommand cmd = new SqlCommand(query, Con);

                cmd.Parameters.AddWithValue("@EmpName", EmpNameTb.Text);
                cmd.Parameters.AddWithValue("@EmpPhone", EmpPhoneTb.Text);
                cmd.Parameters.AddWithValue("@EmpAddress", EmpAddTb.Text);
                //cmd.Parameters.AddWithValue("@AdresseEtd", AddressTb.Text);
                //cmd.Parameters.AddWithValue("@Universite", UniversiteTb.Text);
                cmd.Parameters.AddWithValue("@EmpPos", EmpPositionCb.Text);
                cmd.Parameters.AddWithValue("@EmpStatus", EmpStatusCb.Text);
                cmd.Parameters.AddWithValue("@EmpId", EmpIdTb.Text);

                cmd.ExecuteNonQuery();
                Con.Close();

                MessageBox.Show("L'employé-e a été modifié avec succès !");
                FillEmployeeDGV();

            }
        }
    }
}
