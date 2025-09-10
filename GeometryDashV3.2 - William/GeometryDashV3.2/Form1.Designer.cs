namespace GeometryDashV3._2
{
    partial class GeometryDashV32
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GeometryDashV32));
            this.tmrMouvementPlatfomes = new System.Windows.Forms.Timer(this.components);
            this.tmrGravitePersonnage = new System.Windows.Forms.Timer(this.components);
            this.lblScoreText = new System.Windows.Forms.Label();
            this.lblScoreJoueur = new System.Windows.Forms.Label();
            this.tmrScore = new System.Windows.Forms.Timer(this.components);
            this.tmrMessageDebutPartis = new System.Windows.Forms.Timer(this.components);
            this.lblMessageDebutPartie = new System.Windows.Forms.Label();
            this.tmrMort = new System.Windows.Forms.Timer(this.components);
            this.lblMort = new System.Windows.Forms.Label();
            this.grbxMort = new System.Windows.Forms.GroupBox();
            this.lblTexteMort = new System.Windows.Forms.Label();
            this.lblTxtScoreFinale = new System.Windows.Forms.Label();
            this.lblScoreFinal = new System.Windows.Forms.Label();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.lblTextIndicateurVitesseAugmenter = new System.Windows.Forms.Label();
            this.pcbnuage2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pbPlatformeOrg = new System.Windows.Forms.PictureBox();
            this.pcbPersonnage = new System.Windows.Forms.PictureBox();
            this.pcbnuage5 = new System.Windows.Forms.PictureBox();
            this.pcbnuage1 = new System.Windows.Forms.PictureBox();
            this.pcbnuage4 = new System.Windows.Forms.PictureBox();
            this.pcbnuage3 = new System.Windows.Forms.PictureBox();
            this.grbxMort.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbnuage2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlatformeOrg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbPersonnage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbnuage5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbnuage1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbnuage4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbnuage3)).BeginInit();
            this.SuspendLayout();
            // 
            // tmrMouvementPlatfomes
            // 
            this.tmrMouvementPlatfomes.Enabled = true;
            this.tmrMouvementPlatfomes.Interval = 75;
            this.tmrMouvementPlatfomes.Tick += new System.EventHandler(this.tmrMouvementPlatfomes_Tick);
            // 
            // tmrGravitePersonnage
            // 
            this.tmrGravitePersonnage.Enabled = true;
            this.tmrGravitePersonnage.Interval = 50;
            this.tmrGravitePersonnage.Tick += new System.EventHandler(this.tmrGravitePersonnage_Tick);
            // 
            // lblScoreText
            // 
            this.lblScoreText.AutoSize = true;
            this.lblScoreText.BackColor = System.Drawing.Color.Transparent;
            this.lblScoreText.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScoreText.Location = new System.Drawing.Point(646, 12);
            this.lblScoreText.Name = "lblScoreText";
            this.lblScoreText.Size = new System.Drawing.Size(65, 19);
            this.lblScoreText.TabIndex = 2;
            this.lblScoreText.Text = "Score :";
            // 
            // lblScoreJoueur
            // 
            this.lblScoreJoueur.AutoSize = true;
            this.lblScoreJoueur.BackColor = System.Drawing.Color.White;
            this.lblScoreJoueur.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblScoreJoueur.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScoreJoueur.Location = new System.Drawing.Point(717, 12);
            this.lblScoreJoueur.MinimumSize = new System.Drawing.Size(70, 20);
            this.lblScoreJoueur.Name = "lblScoreJoueur";
            this.lblScoreJoueur.Size = new System.Drawing.Size(70, 21);
            this.lblScoreJoueur.TabIndex = 3;
            this.lblScoreJoueur.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tmrScore
            // 
            this.tmrScore.Interval = 75;
            this.tmrScore.Tick += new System.EventHandler(this.tmrScore_Tick);
            // 
            // tmrMessageDebutPartis
            // 
            this.tmrMessageDebutPartis.Enabled = true;
            this.tmrMessageDebutPartis.Interval = 150;
            this.tmrMessageDebutPartis.Tick += new System.EventHandler(this.tmrMessageDebutPartis_Tick);
            // 
            // lblMessageDebutPartie
            // 
            this.lblMessageDebutPartie.AutoSize = true;
            this.lblMessageDebutPartie.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblMessageDebutPartie.Font = new System.Drawing.Font("Myanmar Text", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessageDebutPartie.ForeColor = System.Drawing.Color.Maroon;
            this.lblMessageDebutPartie.Location = new System.Drawing.Point(175, 14);
            this.lblMessageDebutPartie.Name = "lblMessageDebutPartie";
            this.lblMessageDebutPartie.Size = new System.Drawing.Size(393, 24);
            this.lblMessageDebutPartie.TabIndex = 4;
            this.lblMessageDebutPartie.Text = "Veuillez pressez la touche \'\'Entrer\'\' pour commencer la partie!";
            this.lblMessageDebutPartie.Visible = false;
            // 
            // tmrMort
            // 
            this.tmrMort.Tick += new System.EventHandler(this.tmrMort_Tick);
            // 
            // lblMort
            // 
            this.lblMort.AutoSize = true;
            this.lblMort.BackColor = System.Drawing.Color.Black;
            this.lblMort.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblMort.Location = new System.Drawing.Point(31, 16);
            this.lblMort.MinimumSize = new System.Drawing.Size(250, 140);
            this.lblMort.Name = "lblMort";
            this.lblMort.Size = new System.Drawing.Size(250, 140);
            this.lblMort.TabIndex = 5;
            // 
            // grbxMort
            // 
            this.grbxMort.BackColor = System.Drawing.Color.Maroon;
            this.grbxMort.Controls.Add(this.lblTexteMort);
            this.grbxMort.Controls.Add(this.lblTxtScoreFinale);
            this.grbxMort.Controls.Add(this.lblScoreFinal);
            this.grbxMort.Controls.Add(this.btnQuitter);
            this.grbxMort.Controls.Add(this.pictureBox1);
            this.grbxMort.Controls.Add(this.lblMort);
            this.grbxMort.Location = new System.Drawing.Point(203, 137);
            this.grbxMort.Name = "grbxMort";
            this.grbxMort.Size = new System.Drawing.Size(314, 162);
            this.grbxMort.TabIndex = 9;
            this.grbxMort.TabStop = false;
            this.grbxMort.Visible = false;
            // 
            // lblTexteMort
            // 
            this.lblTexteMort.AutoSize = true;
            this.lblTexteMort.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTexteMort.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTexteMort.ForeColor = System.Drawing.Color.White;
            this.lblTexteMort.Location = new System.Drawing.Point(100, 30);
            this.lblTexteMort.Name = "lblTexteMort";
            this.lblTexteMort.Size = new System.Drawing.Size(114, 16);
            this.lblTexteMort.TabIndex = 10;
            this.lblTexteMort.Text = "Vous êtes morts";
            // 
            // lblTxtScoreFinale
            // 
            this.lblTxtScoreFinale.AutoSize = true;
            this.lblTxtScoreFinale.BackColor = System.Drawing.Color.Black;
            this.lblTxtScoreFinale.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTxtScoreFinale.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTxtScoreFinale.Location = new System.Drawing.Point(57, 59);
            this.lblTxtScoreFinale.Name = "lblTxtScoreFinale";
            this.lblTxtScoreFinale.Size = new System.Drawing.Size(81, 13);
            this.lblTxtScoreFinale.TabIndex = 10;
            this.lblTxtScoreFinale.Text = "Score Finale :";
            // 
            // lblScoreFinal
            // 
            this.lblScoreFinal.AutoSize = true;
            this.lblScoreFinal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblScoreFinal.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblScoreFinal.Location = new System.Drawing.Point(168, 54);
            this.lblScoreFinal.MinimumSize = new System.Drawing.Size(75, 25);
            this.lblScoreFinal.Name = "lblScoreFinal";
            this.lblScoreFinal.Size = new System.Drawing.Size(75, 25);
            this.lblScoreFinal.TabIndex = 10;
            this.lblScoreFinal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnQuitter
            // 
            this.btnQuitter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnQuitter.Font = new System.Drawing.Font("Tahoma", 6F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitter.Location = new System.Drawing.Point(168, 117);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(75, 23);
            this.btnQuitter.TabIndex = 10;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = false;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // lblTextIndicateurVitesseAugmenter
            // 
            this.lblTextIndicateurVitesseAugmenter.AutoSize = true;
            this.lblTextIndicateurVitesseAugmenter.BackColor = System.Drawing.Color.Transparent;
            this.lblTextIndicateurVitesseAugmenter.Font = new System.Drawing.Font("Britannic Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTextIndicateurVitesseAugmenter.ForeColor = System.Drawing.Color.Red;
            this.lblTextIndicateurVitesseAugmenter.Location = new System.Drawing.Point(820, 153);
            this.lblTextIndicateurVitesseAugmenter.Name = "lblTextIndicateurVitesseAugmenter";
            this.lblTextIndicateurVitesseAugmenter.Size = new System.Drawing.Size(230, 27);
            this.lblTextIndicateurVitesseAugmenter.TabIndex = 10;
            this.lblTextIndicateurVitesseAugmenter.Text = "Plus Vite, Plus Vite!!";
            this.lblTextIndicateurVitesseAugmenter.Visible = false;
            // 
            // pcbnuage2
            // 
            this.pcbnuage2.Image = global::GeometryDashV3._2.Properties.Resources.Cloud2;
            this.pcbnuage2.Location = new System.Drawing.Point(660, 14);
            this.pcbnuage2.Name = "pcbnuage2";
            this.pcbnuage2.Size = new System.Drawing.Size(147, 116);
            this.pcbnuage2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbnuage2.TabIndex = 13;
            this.pcbnuage2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(60, 75);
            this.pictureBox1.MinimumSize = new System.Drawing.Size(75, 75);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(75, 75);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // pbPlatformeOrg
            // 
            this.pbPlatformeOrg.BackColor = System.Drawing.Color.Transparent;
            this.pbPlatformeOrg.Image = ((System.Drawing.Image)(resources.GetObject("pbPlatformeOrg.Image")));
            this.pbPlatformeOrg.Location = new System.Drawing.Point(816, 330);
            this.pbPlatformeOrg.Name = "pbPlatformeOrg";
            this.pbPlatformeOrg.Size = new System.Drawing.Size(83, 147);
            this.pbPlatformeOrg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPlatformeOrg.TabIndex = 0;
            this.pbPlatformeOrg.TabStop = false;
            // 
            // pcbPersonnage
            // 
            this.pcbPersonnage.BackColor = System.Drawing.Color.Transparent;
            this.pcbPersonnage.Image = ((System.Drawing.Image)(resources.GetObject("pcbPersonnage.Image")));
            this.pcbPersonnage.Location = new System.Drawing.Point(336, 64);
            this.pcbPersonnage.Margin = new System.Windows.Forms.Padding(0);
            this.pcbPersonnage.Name = "pcbPersonnage";
            this.pcbPersonnage.Size = new System.Drawing.Size(50, 50);
            this.pcbPersonnage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbPersonnage.TabIndex = 1;
            this.pcbPersonnage.TabStop = false;
            // 
            // pcbnuage5
            // 
            this.pcbnuage5.Image = global::GeometryDashV3._2.Properties.Resources.Cloud1;
            this.pcbnuage5.Location = new System.Drawing.Point(148, 14);
            this.pcbnuage5.Name = "pcbnuage5";
            this.pcbnuage5.Size = new System.Drawing.Size(155, 130);
            this.pcbnuage5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbnuage5.TabIndex = 12;
            this.pcbnuage5.TabStop = false;
            // 
            // pcbnuage1
            // 
            this.pcbnuage1.Image = global::GeometryDashV3._2.Properties.Resources.Cloud1;
            this.pcbnuage1.Location = new System.Drawing.Point(499, 34);
            this.pcbnuage1.Name = "pcbnuage1";
            this.pcbnuage1.Size = new System.Drawing.Size(155, 130);
            this.pcbnuage1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbnuage1.TabIndex = 11;
            this.pcbnuage1.TabStop = false;
            // 
            // pcbnuage4
            // 
            this.pcbnuage4.Image = global::GeometryDashV3._2.Properties.Resources.Cloud2;
            this.pcbnuage4.Location = new System.Drawing.Point(6, -2);
            this.pcbnuage4.Name = "pcbnuage4";
            this.pcbnuage4.Size = new System.Drawing.Size(147, 116);
            this.pcbnuage4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbnuage4.TabIndex = 14;
            this.pcbnuage4.TabStop = false;
            // 
            // pcbnuage3
            // 
            this.pcbnuage3.Image = global::GeometryDashV3._2.Properties.Resources.Cloud2;
            this.pcbnuage3.Location = new System.Drawing.Point(337, 34);
            this.pcbnuage3.Name = "pcbnuage3";
            this.pcbnuage3.Size = new System.Drawing.Size(147, 116);
            this.pcbnuage3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcbnuage3.TabIndex = 15;
            this.pcbnuage3.TabStop = false;
            // 
            // GeometryDashV32
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(813, 450);
            this.Controls.Add(this.grbxMort);
            this.Controls.Add(this.lblMessageDebutPartie);
            this.Controls.Add(this.lblScoreJoueur);
            this.Controls.Add(this.lblScoreText);
            this.Controls.Add(this.pbPlatformeOrg);
            this.Controls.Add(this.pcbPersonnage);
            this.Controls.Add(this.lblTextIndicateurVitesseAugmenter);
            this.Controls.Add(this.pcbnuage5);
            this.Controls.Add(this.pcbnuage1);
            this.Controls.Add(this.pcbnuage2);
            this.Controls.Add(this.pcbnuage4);
            this.Controls.Add(this.pcbnuage3);
            this.Name = "GeometryDashV32";
            this.Padding = new System.Windows.Forms.Padding(3);
            this.Text = "GeometryDashV3.2";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GeometryDashV32_KeyDown);
            this.grbxMort.ResumeLayout(false);
            this.grbxMort.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbnuage2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPlatformeOrg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbPersonnage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbnuage5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbnuage1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbnuage4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbnuage3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbPlatformeOrg;
        private System.Windows.Forms.Timer tmrMouvementPlatfomes;
        private System.Windows.Forms.PictureBox pcbPersonnage;
        private System.Windows.Forms.Timer tmrGravitePersonnage;
        private System.Windows.Forms.Label lblScoreText;
        private System.Windows.Forms.Label lblScoreJoueur;
        private System.Windows.Forms.Timer tmrScore;
        private System.Windows.Forms.Timer tmrMessageDebutPartis;
        private System.Windows.Forms.Label lblMessageDebutPartie;
        private System.Windows.Forms.Timer tmrMort;
        private System.Windows.Forms.Label lblMort;
        private System.Windows.Forms.GroupBox grbxMort;
        private System.Windows.Forms.Button btnQuitter;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblTxtScoreFinale;
        private System.Windows.Forms.Label lblScoreFinal;
        private System.Windows.Forms.Label lblTexteMort;
        private System.Windows.Forms.Label lblTextIndicateurVitesseAugmenter;
        private System.Windows.Forms.PictureBox pcbnuage1;
        private System.Windows.Forms.PictureBox pcbnuage5;
        private System.Windows.Forms.PictureBox pcbnuage2;
        private System.Windows.Forms.PictureBox pcbnuage4;
        private System.Windows.Forms.PictureBox pcbnuage3;
    }

}

