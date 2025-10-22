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
    public partial class Salaire : Form
    {
        public Salaire()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\HP\OneDrive\Documents\GestHEtudiant.mdf;Integrated Security=True;Connect Timeout=30");




        public void fllUsnCb()
        {
            Con.Open();

            String query = "SELECT EmpId from Employee_tbl";
            SqlCommand cmd = new SqlCommand(query, Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("EmpId", typeof(String));
            dt.Load(rdr);
            UsnCb.ValueMember = "EmpId";
            UsnCb.DataSource = dt;

            Con.Close();
        }
        String employeename, employeeposte;
        public void fecthdata()
        {
            Con.Open();
            String query = "SELECT * from Employee_tbl where EmpId= '" + UsnCb.SelectedValue.ToString() + "'";
            SqlCommand cmd = new SqlCommand(query, Con);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                employeename = dr["EmpName"].ToString();
                employeeposte = dr["EmpPos"].ToString();
                EmployeeNameTb.Text = employeename;
                PosteTb.Text = employeeposte;
            }
            Con.Close();
        }
        // Afficher les informations de paiments stockées dans la base de données (table frais)
        void FillSalaryDGV()
        {
            Con.Open();
            String myqeury = "Select * from Salary_tbl";
            SqlDataAdapter da = new SqlDataAdapter(myqeury, Con);
            SqlCommandBuilder build = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            SalaryDGV.DataSource = ds.Tables[0];
            Con.Close();
        }









        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 Home = new Form1();
            Home.Show();
            this.Hide();
            Hide();
        }

        private void Salaire_Load(object sender, EventArgs e)
        {
            fllUsnCb();       // pour remplir le ComboBox avec EmpId
            FillSalaryDGV();  // pour afficher les paiements
        }

        private void UsnCb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            fecthdata();
        }

        //Bouton supprission
        private void button3_Click(object sender, EventArgs e)
        {
            if (SalEmpIdTb.Text == "")
            {
                MessageBox.Show("Veuillez entrer l'Identifiant du Paiement");
            }
            else
            {

                Con.Open();
                String query = "delete from Salary_tbl where SalId='" + SalEmpIdTb.Text + "'";
                SqlCommand cmd = new SqlCommand(query, Con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Le paiement a été supprimer avec succès");
                Con.Close();
                FillSalaryDGV();
            }
        }

        private void SalaryDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Vérifie que l'utilisateur a bien cliqué sur une ligne
            {
                DataGridViewRow row = SalaryDGV.Rows[e.RowIndex];

                SalEmpIdTb.Text = row.Cells[0].Value.ToString();
                UsnCb.SelectedItem = row.Cells[1].Value.ToString();
                EmployeeNameTb.Text = row.Cells[2].Value.ToString();
                PosteTb.Text = row.Cells[3].Value.ToString();
                AmountTb.Text = row.Cells[5].Value.ToString();
                // UniversiteTb.Text = row.Cells[5].Value.ToString();
                // StudRoomCb.SelectedValue = row.Cells[6].Value.ToString();
                // StudStatusCb.SelectedValue = row.Cells[7].Value.ToString();
            }
        }

        //Bouton Modifier 
        private void button2_Click(object sender, EventArgs e)
        {
            if (SalEmpIdTb.Text == "")
            {
                MessageBox.Show("Veuillez entrer l'Identifiant du Paiement");
            }
            else
            {
                Con.Open();
                String paymentperiode;
                paymentperiode = Periode.Value.Month.ToString() + Periode.Value.Year.ToString();
                String query = "UPDATE Salary_tbl SET SalEmpId = @SalEmpId, SalEmpName = @SalEmpName, SalEmpPosition = @SalEmpPosition, SalMonth = @SalMonth, Amount = @Amount WHERE SalId = @SalId";
                SqlCommand cmd = new SqlCommand(query, Con);

                cmd.Parameters.AddWithValue("@SalEmpId", UsnCb.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@SalEmpName", EmployeeNameTb.Text);
                cmd.Parameters.AddWithValue("@SalEmpPosition", PosteTb.Text);
                cmd.Parameters.AddWithValue("@SalMonth", paymentperiode);
                cmd.Parameters.AddWithValue("@Amount", AmountTb.Text);
                cmd.Parameters.AddWithValue("@SalId", SalEmpIdTb.Text);
                // cmd.Parameters.AddWithValue("@ChambreEtd", StudRoomCb.SelectedValue.ToString());
                // cmd.Parameters.AddWithValue("@EtatEtd", StudStatusCb.Text);
                // cmd.Parameters.AddWithValue("@EtdUsn", StudUsn.Text);

                cmd.ExecuteNonQuery();
                Con.Close();

                MessageBox.Show("Le Paiement a été modifié avec succès !");
                FillSalaryDGV();

            }
        }

        //Bouton ajout
        private void button1_Click(object sender, EventArgs e)
        {
            if (SalEmpIdTb.Text == "" || EmployeeNameTb.Text == "" || UsnCb.Text == "" || AmountTb.Text == "")
            {
                MessageBox.Show("Veuillez remplir toutes les informations");
            }
            else
            {
                String paymentperiode;
                paymentperiode = Periode.Value.Month.ToString() + Periode.Value.Year.ToString();
                Con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("SELECT COUNT(*) from Salary_tbl where SalEmpId ='" + UsnCb.SelectedValue.ToString() + "' and SalMonth = '" + paymentperiode.ToString() + " '", Con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                if (dt.Rows[0][0].ToString() == "1")
                {
                    MessageBox.Show("Il n'ya pas de paiement pour vous ce mois-ci");
                }
                else
                {
                    //Con.Open();
                    String query = "insert into Salary_tbl values('" + SalEmpIdTb.Text + "','" + UsnCb.SelectedValue.ToString() + "','" + EmployeeNameTb.Text + "','" + PosteTb.Text + "','" + paymentperiode + "'," + AmountTb.Text + ")";   // Periode.Text= payementperiode
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Paiement effectué avec succès");


                    /*string query = "INSERT INTO Salary_tbl (SalEmpId, SalEmpName, SalEmpPosition, SalMonth, Amount) VALUES (@SalEmpId, @EmpName, @EmpPoste, @Month, @Amount)";
                    SqlCommand cmd = new SqlCommand(query, Con);

                    // Ajoute les paramètres avec sécurité
                    cmd.Parameters.AddWithValue("@SalEmpId", SalEmpIdTb.Text);
                    cmd.Parameters.AddWithValue("@EmpName", EmployeeNameTb.Text);
                    cmd.Parameters.AddWithValue("@EmpPoste", PosteTb.Text);
                    cmd.Parameters.AddWithValue("@Month", paymentperiode);
                    cmd.Parameters.AddWithValue("@Amount", Convert.ToDecimal(AmountTb.Text));  // ✅ force la conversion propre

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Paiement effectué avec succès");*/



                }
                Con.Close();
                FillSalaryDGV();
            }
        }
    }
}
