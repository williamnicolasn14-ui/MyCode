using GeometryDashV3._2.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GeometryDashV3._2
{
    public partial class GeometryDashV32 : Form
    {
        int iMinPlatformSerie = 4;
        int iNbPlaformeCreated = 0;
        bool bGameOn = false;
        bool bAlive = true;
        bool bJump = false;
        private int iJumpForce = 15;
        int createPlatformFrontier = 0;

        public GeometryDashV32()
        {
            InitializeComponent();
            createPlatformFrontier = 816 + 16;
        }

        //   List<GeometryDashV32> _; 



        /// <summary>
        /// Fonction: tmrMouvementPlatforme_Tick
        /// Description:
        ///     Cette fonction permet de gerer le mouvement des plateformes dans le jeux. Elle est
        ///     appele par le gestionnaire d evenement en fonction du temps.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tmrMouvementPlatfomes_Tick(object sender, EventArgs e)
        {
            // Apparation du personnage
            ///pcbPersonnage.Image = Properties.Resources.GeometryDashPlayerModelV2;

            // Booleen pour indiquer si on peut creer une plateforme
            bool canCreatePlateform = false;

            // Si la collection de plateformes n est pas vide, effectuer un mouvement
            if (Controls.Count > 0 && bAlive)
            {
                // Parcourir la collection des plateformes une a une pour changer leur position
                // selon des regles.
                foreach (var pb in Controls)
                {
                    if (pb.GetType() != typeof(PictureBox))
                    {
                        continue;
                    }

                    PictureBox pictureBoxObject = pb as PictureBox;

                    if (pictureBoxObject.Name == "pcbPersonnage")
                    {
                        continue;
                    }
                    if (pictureBoxObject.Name == "pcbnuage1") 
                    {
                        continue;
                    }
                    if (pictureBoxObject.Name == "pcbnuage2")
                    {
                        continue;
                    }
                    if (pictureBoxObject.Name == "pcbnuage3")
                    {
                        continue;
                    }
                    if (pictureBoxObject.Name == "pcbnuage4")
                    {
                        continue;
                    }
                    if (pictureBoxObject.Name == "pcbnuage5")
                    {
                        continue;
                    }

                    // DEPLACEMENT VERS LA GAUCHE
                    // Si la position de la plateforme est plus grande ou egal a -10
                    // deplacer la plateforme de 10 pixel vers la gauche.
                    if (pictureBoxObject.Left >= -10)
                    {
                        // Si la position de la plateforme est egale a 736 alors on peut creer
                        // une nouvelle plateforme a sa suite
                        if (pictureBoxObject.Right <= createPlatformFrontier && pictureBoxObject.Right + 10 >= createPlatformFrontier)
                        {
                            canCreatePlateform = true;
                        }

                        pictureBoxObject.Left = pictureBoxObject.Left - 10;
                    }
                    // DEPLACEMENT VERS LE BAS
                    // Sinon si la position de la plateforme est plus petite que -10,
                    // deplacer la plateforme de 10 pixels vers le bas 
                    else if (pictureBoxObject.Left < -10)
                    {
                        pictureBoxObject.Top = pictureBoxObject.Top + 10;
                    }

                    // Si la position de la plateforme en hauteur est plus grande ou egale a 450, on
                    // enleve la plateforme de la collection et on l efface.
                    if (pictureBoxObject.Top >= 450)
                    {
                        Controls.Remove(pictureBoxObject);
                        pictureBoxObject.Dispose();
                        //tmrMouvementPlatforme.Enabled = false; // --(NE PAS ACTIVER*, Seulement pour tests*)--
                    }
                }

                // Si canCreatePlateform egale a true, alors creer une nouvelle plateforme a la suite
                if (canCreatePlateform)
                {
                    CreatePlatform();
                }
            }
        }

        /// <summary>
        /// Fonction : CreatePlatform
        /// Description:
        ///      Creation d une plateforme de jeu. Cette plateforme est ajoute a la collection des plateformes du jeux.
        /// Parametre:
        ///      Aucun
        /// </summary>
        private void CreatePlatform()
        {
            int iPlateFormeType = 0;

            // Si le nombre minimum de plateforme standard a ete cree alors
            // On doit choisir entre plateforme invisible (Type 1) ou plateforme avec pic (Type 2).
            // Ce choix est fait au hasard.
            if (iNbPlaformeCreated >= iMinPlatformSerie)
            {
                var rnd = new Random();
                iPlateFormeType = rnd.Next(1, 5);
            }

            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GeometryDashV32));

            // On doit creer une plateforme standard 
            if (iPlateFormeType == 0)
            {
                createStandardPlatform();
            }
            // On doit creer une plateforme invisible 
            else if (iPlateFormeType == 1)
            {
                createInvisiblePlatform();
            }
            // On doit creer une plateforme pic
            else if (iPlateFormeType == 2)
            {
                createPicPlatform();
            }
            else if (iPlateFormeType == 3)
            {
                createHightPlatform();
            }
            else
            {
                createFlottingPlatform();
            }
        }

        private void createStandardPlatform()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GeometryDashV32));

            // Creation de la plateforme
            pbPlatformeOrg = new System.Windows.Forms.PictureBox();

            // Initialisation de la plateforme
            ((System.ComponentModel.ISupportInitialize)(pbPlatformeOrg)).BeginInit();

            pbPlatformeOrg.BackColor = System.Drawing.Color.Transparent;
            pbPlatformeOrg.Image = ((System.Drawing.Image)(resources.GetObject("pbPlatformeOrg.Image")));
            pbPlatformeOrg.Location = new System.Drawing.Point(816, 330);

            pbPlatformeOrg.Name = "pbPlatformeOrg";
            pbPlatformeOrg.Size = new System.Drawing.Size(83, 147);
            pbPlatformeOrg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pbPlatformeOrg.TabIndex = 0;
            pbPlatformeOrg.TabStop = false;

            pbPlatformeOrg.Visible = true;

            ((System.ComponentModel.ISupportInitialize)(pbPlatformeOrg)).EndInit();

            // On incremente le nombre de plateforme standard consecutive cree.
            iNbPlaformeCreated++;

            // Ajout de la plateforme a la collection de plateformes.
            Controls.Add(pbPlatformeOrg);
        }

        private void createHightPlatform()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GeometryDashV32));

            // Creation de la plateforme
            pbPlatformeOrg = new System.Windows.Forms.PictureBox();

            // Initialisation de la plateforme
            ((System.ComponentModel.ISupportInitialize)(pbPlatformeOrg)).BeginInit();

            pbPlatformeOrg.BackColor = System.Drawing.Color.Transparent;
            pbPlatformeOrg.Image = global::GeometryDashV3._2.Properties.Resources.PlateformeHaute;
            pbPlatformeOrg.Location = new System.Drawing.Point(816, 300);

            pbPlatformeOrg.Name = "pbPlatformeOrg";
            pbPlatformeOrg.Size = new System.Drawing.Size(83, 177);
            pbPlatformeOrg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pbPlatformeOrg.TabIndex = 0;
            pbPlatformeOrg.TabStop = false;

            pbPlatformeOrg.Visible = true;

            ((System.ComponentModel.ISupportInitialize)(pbPlatformeOrg)).EndInit();

            // On rajoute le nombre de plateforme standard consecutive cree.
            iNbPlaformeCreated++;

            // Ajout de la plateforme a la collection de plateformes.
            Controls.Add(pbPlatformeOrg);
        }
        private void createInvisiblePlatform()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GeometryDashV32));

            // Creation de la plateforme
            pbPlatformeOrg = new System.Windows.Forms.PictureBox();

            // Initialisation de la plateforme
            ((System.ComponentModel.ISupportInitialize)(pbPlatformeOrg)).BeginInit();

            pbPlatformeOrg.BackColor = System.Drawing.Color.Transparent;
            pbPlatformeOrg.Image = ((System.Drawing.Image)(resources.GetObject("pbPlatformeOrg.Image")));
            pbPlatformeOrg.Location = new System.Drawing.Point(816, 330);

            pbPlatformeOrg.Name = "pbPlatformeOrg";
            pbPlatformeOrg.Size = new System.Drawing.Size(83, 147);
            pbPlatformeOrg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pbPlatformeOrg.TabIndex = 0;
            pbPlatformeOrg.TabStop = false;

            pbPlatformeOrg.Visible = false;

            ((System.ComponentModel.ISupportInitialize)(pbPlatformeOrg)).EndInit();

            // On doit creer une platforme invisible
            // Alors on doit resette le compteur de plateforme standard consecutive cree.
            iNbPlaformeCreated = 0;

            // Ajout de la plateforme a la collection de plateformes.
            Controls.Add(pbPlatformeOrg);
        }

        private void createPicPlatform()
        {
            // Creation de la plateforme pic
            pbPlatformeOrg = new System.Windows.Forms.PictureBox();

            // Initialisation de la plateforme
            ((System.ComponentModel.ISupportInitialize)(pbPlatformeOrg)).BeginInit();

            pbPlatformeOrg.BackColor = System.Drawing.Color.Transparent;
            pbPlatformeOrg.Image = global::GeometryDashV3._2.Properties.Resources.Screenshot_2024_12_29_085950;
            pbPlatformeOrg.Location = new System.Drawing.Point(816, 350);

            pbPlatformeOrg.Name = "pbPlatformePic";
            pbPlatformeOrg.Size = new System.Drawing.Size(83, 147);
            pbPlatformeOrg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pbPlatformeOrg.TabIndex = 0;
            pbPlatformeOrg.TabStop = false;

            pbPlatformeOrg.Visible = true;

            ((System.ComponentModel.ISupportInitialize)(pbPlatformeOrg)).EndInit();

            // On a cree une platforme a pic
            // Alors on doit recommencer le compteur de plateforme standard consecutive cree.
            iNbPlaformeCreated = 0;

            // Ajout de la plateforme a la collection de plateformes.
            Controls.Add(pbPlatformeOrg);
        }

        private void createFlottingPlatform()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GeometryDashV32));

            // Creation de la plateforme
            pbPlatformeOrg = new System.Windows.Forms.PictureBox();

            // Initialisation de la plateforme
            ((System.ComponentModel.ISupportInitialize)(pbPlatformeOrg)).BeginInit();

            pbPlatformeOrg.BackColor = System.Drawing.Color.Transparent;
            pbPlatformeOrg.Image = Properties.Resources.Rose_Floating_plateforme;
            pbPlatformeOrg.Location = new System.Drawing.Point(816, 190);

            pbPlatformeOrg.Name = "pbFlottingPlatformeOrg";
            pbPlatformeOrg.Size = new System.Drawing.Size(83, 80);
            pbPlatformeOrg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            pbPlatformeOrg.TabIndex = 0;
            pbPlatformeOrg.TabStop = false;

            pbPlatformeOrg.Visible = true;

            ((System.ComponentModel.ISupportInitialize)(pbPlatformeOrg)).EndInit();

            // On rajoute le nombre de plateforme standard consecutive cree.
            iNbPlaformeCreated++;

            // Ajout de la plateforme a la collection de plateformes.
            Controls.Add(pbPlatformeOrg);
        }


        private void tmrGravitePersonnage_Tick(object sender, EventArgs e)
        {
            // Si le personnage est en contacte avec la plateforme et que celui-ci saute pour la premiere fois
            // (iJumpForce == 0) On doit ajuster le iJumpForce a 15 car c est la hauteur maximal
            // que le personnage peut sauter.
            if (Collision_Bottom(pcbPersonnage) && bJump && iJumpForce == 0)
            {
                iJumpForce = 15;
            }
            // Si le personnage est deja en cours de saut. La hauteur maximal n a pas ete atteinte.
            else if (bJump)
            {
                // LE PERSONNAGE MONTE
                // S il reste de la force de saut pour le personnage, on doit 
                // abaisser la force de saut de 1 et faire monter le personnage de 10.
                if (iJumpForce > 0)
                {
                    if (!Collision_Top(pcbPersonnage) && bGameOn)
                    {
                        iJumpForce--;
                        pcbPersonnage.Top = pcbPersonnage.Top - 10;
                    }
                    else
                    {
                        iJumpForce = 0;
                        bJump = false;
                    }
                }
                // On a atteind la hauteur maximal du saut, on doit mettre l indicateur de saut a faux.
                else
                {
                    bJump = false;
                }
            }
            // Le personnage bouge vers la gauche
            // Si le personnage est en contacte avec la plateforme a droite,
            // alors le personnage doit suivre la plateforme.
            else if (Collision_Right(pcbPersonnage) && bGameOn)
            {
                pcbPersonnage.Left = pcbPersonnage.Left - 10;

                //Si le personnage a une collision avec un obstacle le tue
                bAlive = false;
                bGameOn = false;
                tmrMort.Enabled = true;
            }
            // LE PERSONNAGE TOMBE
            // Si le personnage n est pas en contacte avec la plateforme et que la partie est commence
            // alors il doit tomber.On le fait descendre de 10.
            else if (!Collision_Bottom(pcbPersonnage) && bGameOn)
            {
                pcbPersonnage.Top = pcbPersonnage.Top + 10;
            }
        }

        public Boolean Collision_Bottom(PictureBox tar)
        {
            // Parcourir la liste des pictures box de plateforme et verifier
            // si un de ses elements touche avec le picturebox passer 
            // en parametre (personnage).
            foreach (var ob in Controls)
            {
                if (ob.GetType() == typeof(PictureBox))
                {
                    PictureBox pictureBoxObject = ob as PictureBox;

                    if (pictureBoxObject != null && (pictureBoxObject.Name == "pbPlatformeOrg" || pictureBoxObject.Name == "pbPlatformePic" || pictureBoxObject.Name == "pbFlottingPlatformeOrg"))
                    {
                        PictureBox temp1 = new PictureBox();    //Creates a single pixel above the target picturebox, asks if anything is colliding with it
                        temp1.Bounds = pictureBoxObject.Bounds;
                        temp1.SetBounds(temp1.Location.X, temp1.Location.Y, temp1.Width, 1);

                        if (tar.Bounds.IntersectsWith(temp1.Bounds) && pictureBoxObject.Visible)
                        {
                            if (pictureBoxObject.Name == "pbPlatformePic")
                            {
                                bAlive = false;
                                tmrMort.Enabled = true;
                            }

                            return true;
                        }
                        else if (pictureBoxObject.Visible == false && tar.Bottom > (pictureBoxObject.Top + 4))
                        {
                            bAlive = false;
                            tmrMort.Enabled = true;
                        }
                    }
                }
            }
            return false;
        }


        public Boolean Collision_Top(PictureBox tar)
        {
            // Parcourir la liste des pictures box de plateforme et verifier
            // si un de ses elements touche au picturebox passe 
            // en parametre (personnage).
            foreach (var ob in Controls)
            {
                if (ob.GetType() == typeof(PictureBox))
                {
                    PictureBox pictureBoxObject = ob as PictureBox;

                    if (pictureBoxObject != null && pictureBoxObject.Name == "pbFlottingPlatformeOrg")
                    {
                        PictureBox temp1 = new PictureBox();    //Creates a single pixel above the target picturebox, asks if anything is colliding with it
                        temp1.Bounds = pictureBoxObject.Bounds;
                        temp1.SetBounds(temp1.Location.X, temp1.Location.Y + temp1.Height, temp1.Width, 1);

                        if (tar.Bounds.IntersectsWith(temp1.Bounds) && pictureBoxObject.Visible)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public Boolean Collision_Right(PictureBox tar)
        {
            // Parcourir la liste des pictures box de plateforme et verifier
            // si un de ses elements est touche aux picturebox passe 
            // en parametre (personnage).
            foreach (var ob in Controls)
            {
                if (ob.GetType() == typeof(PictureBox))
                {
                    PictureBox pictureBoxObject = ob as PictureBox;

                    if (pictureBoxObject != null && pictureBoxObject.Name == "pbPlatformeOrg")
                    {
                        PictureBox temp1 = new PictureBox();    //Creates a single pixel above the target picturebox, asks if anything is colliding with it
                        temp1.Bounds = pictureBoxObject.Bounds;
                        temp1.SetBounds(temp1.Location.X - 4, temp1.Location.Y + 5, 1, temp1.Height - 1);

                        if (tar.Bounds.IntersectsWith(temp1.Bounds) && pictureBoxObject.Visible)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private void GeometryDashV32_KeyDown(object sender, KeyEventArgs e)
        {
            // La touche barre d espacement a ete appuye, On doit mettre
            // l indicateur de saut a true.
            // Si le joueur presse la barre d'espace mais il n'ya pas de collission
            // entre la platforme et le joueur alors, il ne peut pas sauter.
            if (e.KeyData == Keys.Space && bAlive)
            {
                bJump = true;

                if (!Collision_Bottom(pcbPersonnage) && bGameOn && bJump == true)
                {
                    pcbPersonnage.Top = pcbPersonnage.Top + 10;
                }
            }
            else if (e.KeyData == Keys.Enter)
            {
                bGameOn = true;

                //Activation du timer pour le score du joueur
                if (bGameOn == true)
                {
                    tmrScore.Enabled = true;
                }
            }
        }

        //Variable pour le calcule du score du joueur
        int ipoints = 0;
        int iScore;
        int iVitesse = 1;

        //variable pour activer le message dissant au joueur que la vitesse a augmenter
        bool bnotification = false;


        private void tmrScore_Tick(object sender, EventArgs e)
        {
            //Quand le bGameOn est actif le compteur monte constament
            ipoints++;

            lblScoreJoueur.Text = ipoints.ToString();

            //Changement de vitesse du joueur plus son score est haut
            if (ipoints > 100 * iVitesse)
            {
                tmrMouvementPlatfomes.Interval = tmrMouvementPlatfomes.Interval - 5;
                iVitesse++;

                bnotification = true;
            }

            //message de notification pour prevenir le joueur que la vitesse augmente
            if (lblTextIndicateurVitesseAugmenter.Left > -200 && bnotification == true)
            {
                lblTextIndicateurVitesseAugmenter.Visible = true;
                lblTextIndicateurVitesseAugmenter.Left = lblTextIndicateurVitesseAugmenter.Left - 20;
                int irandom;

                //Randomizeur des couleurs du texte d'avertissement de vitesse augmenter
                var rnd = new Random();

                irandom = rnd.Next(1, 5);

                if (irandom > 3) 
                {
                 lblTextIndicateurVitesseAugmenter.ForeColor = Color.Red;
                }
                if(irandom < 3) 
                {
                    lblTextIndicateurVitesseAugmenter.ForeColor = Color.Yellow;
                }

                
            }
            else
            {
                lblTextIndicateurVitesseAugmenter.Left = 830;
                lblTextIndicateurVitesseAugmenter.Visible = false;

                bnotification = false;
            }

            //Score maximume que le joueur pourrait atteindre à une intervale de 0
            if (ipoints == 1500)
            {
                bAlive = false;
            }

            //sauvgarde du score du joueur dans le iScore
            if (bAlive == false)
            {
                iScore = ipoints;
                tmrScore.Enabled = false;
            }
        }

        private void tmrMessageDebutPartis_Tick(object sender, EventArgs e)
        {
            //Message de départ pour avertir le joueur comment commencer la partie

            if (bGameOn == false)
            {
                lblMessageDebutPartie.Visible = true;
            }
            if (bGameOn == true)
            {
                lblMessageDebutPartie.Visible = false;
                tmrMessageDebutPartis.Enabled = false;
            }
        }

        private void tmrMort_Tick(object sender, EventArgs e)
        {
            //interface quand le joueur meurt
            //montre le nombre de points gagner par le joueur
            grbxMort.Visible = true;

            lblScoreFinal.Text = iScore.ToString() + " points!";

            //Composentes devenants invisibles quand le joueur meurt
            pcbPersonnage.Visible = false;
            lblScoreText.Visible = false;
            lblScoreJoueur.Visible = false;
            lblTextIndicateurVitesseAugmenter.Visible = false;


        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            //Quitter le jeux

            Application.Exit();
        }
    }
    
}
