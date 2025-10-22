namespace GestionHebergementEtudiant
{
    partial class Etudiant
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.StudUsn = new System.Windows.Forms.TextBox();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.StudName = new System.Windows.Forms.TextBox();
            this.FatherName = new System.Windows.Forms.TextBox();
            this.MotherName = new System.Windows.Forms.TextBox();
            this.AddressTb = new System.Windows.Forms.TextBox();
            this.UniversiteTb = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.StudStatusCb = new System.Windows.Forms.ComboBox();
            this.StudentDGV = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.StudRoomCb = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.StudentDGV)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Crimson;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1278, 70);
            this.panel1.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Crimson;
            this.label6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label6.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label6.Location = new System.Drawing.Point(1239, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(27, 25);
            this.label6.TabIndex = 3;
            this.label6.Text = "X";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label1.Location = new System.Drawing.Point(282, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(700, 44);
            this.label1.TabIndex = 1;
            this.label1.Text = "INFORMATIONS SUR L\'ETUDIANT";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.DodgerBlue;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 70);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1278, 25);
            this.panel2.TabIndex = 2;
            // 
            // StudUsn
            // 
            this.StudUsn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.StudUsn.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudUsn.ForeColor = System.Drawing.Color.Crimson;
            this.StudUsn.Location = new System.Drawing.Point(38, 179);
            this.StudUsn.Name = "StudUsn";
            this.StudUsn.Size = new System.Drawing.Size(431, 32);
            this.StudUsn.TabIndex = 5;
            this.StudUsn.Text = "Matricul de l\'Etudiant:";
            // 
            // StudName
            // 
            this.StudName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.StudName.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudName.ForeColor = System.Drawing.Color.Crimson;
            this.StudName.Location = new System.Drawing.Point(38, 227);
            this.StudName.Name = "StudName";
            this.StudName.Size = new System.Drawing.Size(431, 32);
            this.StudName.TabIndex = 6;
            this.StudName.Text = "Nom de l\'Etudiant :";
            // 
            // FatherName
            // 
            this.FatherName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.FatherName.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FatherName.ForeColor = System.Drawing.Color.Crimson;
            this.FatherName.Location = new System.Drawing.Point(38, 274);
            this.FatherName.Name = "FatherName";
            this.FatherName.Size = new System.Drawing.Size(431, 32);
            this.FatherName.TabIndex = 7;
            this.FatherName.Text = "Nom du Papa :";
            // 
            // MotherName
            // 
            this.MotherName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.MotherName.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MotherName.ForeColor = System.Drawing.Color.Crimson;
            this.MotherName.Location = new System.Drawing.Point(38, 321);
            this.MotherName.Name = "MotherName";
            this.MotherName.Size = new System.Drawing.Size(431, 32);
            this.MotherName.TabIndex = 8;
            this.MotherName.Text = "Nom de la Maman :";
            // 
            // AddressTb
            // 
            this.AddressTb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.AddressTb.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AddressTb.ForeColor = System.Drawing.Color.Crimson;
            this.AddressTb.Location = new System.Drawing.Point(38, 369);
            this.AddressTb.Name = "AddressTb";
            this.AddressTb.Size = new System.Drawing.Size(431, 32);
            this.AddressTb.TabIndex = 9;
            this.AddressTb.Text = "Adresse :";
            // 
            // UniversiteTb
            // 
            this.UniversiteTb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.UniversiteTb.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UniversiteTb.ForeColor = System.Drawing.Color.Crimson;
            this.UniversiteTb.Location = new System.Drawing.Point(38, 416);
            this.UniversiteTb.Name = "UniversiteTb";
            this.UniversiteTb.Size = new System.Drawing.Size(431, 32);
            this.UniversiteTb.TabIndex = 10;
            this.UniversiteTb.Text = "Université :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Crimson;
            this.label4.Location = new System.Drawing.Point(34, 475);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(242, 22);
            this.label4.TabIndex = 11;
            this.label4.Text = "Numéro de la Chambre";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Crimson;
            this.label2.Location = new System.Drawing.Point(34, 514);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(184, 22);
            this.label2.TabIndex = 12;
            this.label2.Text = "Etat de l\'Etudiant";
            // 
            // StudStatusCb
            // 
            this.StudStatusCb.Font = new System.Drawing.Font("Verdana", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudStatusCb.ForeColor = System.Drawing.Color.DodgerBlue;
            this.StudStatusCb.FormattingEnabled = true;
            this.StudStatusCb.Items.AddRange(new object[] {
            "Vie",
            "Partie"});
            this.StudStatusCb.Location = new System.Drawing.Point(243, 513);
            this.StudStatusCb.Name = "StudStatusCb";
            this.StudStatusCb.Size = new System.Drawing.Size(226, 26);
            this.StudStatusCb.TabIndex = 13;
            // 
            // StudentDGV
            // 
            this.StudentDGV.BackgroundColor = System.Drawing.Color.White;
            this.StudentDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.StudentDGV.Location = new System.Drawing.Point(492, 180);
            this.StudentDGV.Name = "StudentDGV";
            this.StudentDGV.RowTemplate.Height = 28;
            this.StudentDGV.Size = new System.Drawing.Size(774, 480);
            this.StudentDGV.TabIndex = 15;
            this.StudentDGV.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.StudentDGV_CellContentClick);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Crimson;
            this.label3.Location = new System.Drawing.Point(665, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(440, 44);
            this.label3.TabIndex = 14;
            this.label3.Text = "LISTE DES ETUDIANTS";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Verdana", 16F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label5.Location = new System.Drawing.Point(199, 12);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(945, 38);
            this.label5.TabIndex = 11;
            this.label5.Text = "@Copy right tous les doris reservés  - Fabisi TECH - 2025";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Crimson;
            this.panel3.Controls.Add(this.label5);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 683);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1278, 60);
            this.panel3.TabIndex = 16;
            // 
            // button4
            // 
            this.button4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Verdana", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.Crimson;
            this.button4.Location = new System.Drawing.Point(148, 619);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(154, 37);
            this.button4.TabIndex = 20;
            this.button4.Text = "RETOUR";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.Crimson;
            this.button3.Location = new System.Drawing.Point(301, 570);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(168, 37);
            this.button3.TabIndex = 19;
            this.button3.Text = "Supprimer";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.button2.Location = new System.Drawing.Point(170, 570);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(132, 37);
            this.button2.TabIndex = 18;
            this.button2.Text = "Modifier";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Green;
            this.button1.Location = new System.Drawing.Point(38, 570);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(128, 37);
            this.button1.TabIndex = 17;
            this.button1.Text = "Ajouter";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // StudRoomCb
            // 
            this.StudRoomCb.FormattingEnabled = true;
            this.StudRoomCb.Location = new System.Drawing.Point(282, 473);
            this.StudRoomCb.Name = "StudRoomCb";
            this.StudRoomCb.Size = new System.Drawing.Size(187, 28);
            this.StudRoomCb.TabIndex = 21;
            this.StudRoomCb.SelectedIndexChanged += new System.EventHandler(this.StudRoomCb_SelectedIndexChanged);
            // 
            // Etudiant
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1278, 743);
            this.Controls.Add(this.StudRoomCb);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.StudentDGV);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.StudStatusCb);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.UniversiteTb);
            this.Controls.Add(this.AddressTb);
            this.Controls.Add(this.MotherName);
            this.Controls.Add(this.FatherName);
            this.Controls.Add(this.StudName);
            this.Controls.Add(this.StudUsn);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Etudiant";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Etudiant";
            this.Load += new System.EventHandler(this.Etudiant_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.StudentDGV)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox StudUsn;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.TextBox StudName;
        private System.Windows.Forms.TextBox FatherName;
        private System.Windows.Forms.TextBox MotherName;
        private System.Windows.Forms.TextBox AddressTb;
        private System.Windows.Forms.TextBox UniversiteTb;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox StudStatusCb;
        private System.Windows.Forms.DataGridView StudentDGV;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox StudRoomCb;
    }
}