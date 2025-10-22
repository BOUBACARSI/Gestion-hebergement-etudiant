using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionHebergementEtudiant
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Etudiant Monetudiant = new Etudiant();
            Monetudiant.Show();
            this.Hide();
            Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Frais Mesfrais = new Frais();
            Mesfrais.Show();
            this.Hide();
            Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Chambres Machambre = new Chambres();
            Machambre.Show();
            this.Hide();
            Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Employe Monemploye = new Employe();
            Monemploye.Show();
            this.Hide();
            Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Salaire Messalaries = new Salaire();
            Messalaries.Show();
            this.Hide();
            Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
