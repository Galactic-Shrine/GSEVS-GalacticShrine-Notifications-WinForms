/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 *
 * This Source Code Form is subject to the terms of the Mozilla Public License, v. 2.0.
 * If a copy of the MPL was not distributed with this file, You can obtain one at https://mozilla.org/MPL/2.0/.
 * Modifications to this file must be shared under the same Mozilla Public License, v. 2.0.
 *
 * Cette Forme de Code Source est soumise aux termes de la Licence Publique Mozilla, version 2.0.
 * Si une copie de la MPL ne vous a pas été distribuée avec ce fichier, vous pouvez en obtenir une à l'adresse suivante : https://mozilla.org/MPL/2.0/.
 * Les modifications apportées à ce fichier doivent être partagées sous la même Licence Publique Mozilla, v. 2.0.
 **/

#nullable enable

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace GalacticShrine.Notifications.WinForms {

	/**
	 * <summary>
	 *   [FR] Partie designer de la fenêtre de notification personnalisée.
	 *   [EN] Designer part of the custom notification window.
	 * </summary>
	 **/
	public partial class FormulaireNotificationPersonnalisee {

		private IContainer? components = null;
		private Panel PanneauPrincipal = null!;
		private Panel PanneauBlocInformation = null!;
		private PictureBox ImageBlocInformation = null!;
		private TableLayoutPanel TableContenu = null!;
		private Label LibelleApplication = null!;
		private Label LibelleTitre = null!;
		private Label LibelleMessage = null!;
		private FlowLayoutPanel PanneauBoutons = null!;
		private Button BoutonFermer = null!;

		/**
		 * <summary>
		 *   [FR] Initialise les composants visuels modifiables avec le Designer WinForms.
		 *   [EN] Initializes visual components editable with the WinForms Designer.
		 * </summary>
		 **/
		private void InitializeComponent() {
			components = new Container();
			PanneauPrincipal = new Panel();
			PanneauBlocInformation = new Panel();
			ImageBlocInformation = new PictureBox();
			TableContenu = new TableLayoutPanel();
			LibelleApplication = new Label();
			LibelleTitre = new Label();
			LibelleMessage = new Label();
			PanneauBoutons = new FlowLayoutPanel();
			BoutonFermer = new Button();
			PanneauPrincipal.SuspendLayout();
			PanneauBlocInformation.SuspendLayout();
			((ISupportInitialize)ImageBlocInformation).BeginInit();
			TableContenu.SuspendLayout();
			PanneauBoutons.SuspendLayout();
			SuspendLayout();
			// 
			// PanneauPrincipal
			// 
			PanneauPrincipal.BackColor = Color.FromArgb(28, 28, 32);
			PanneauPrincipal.Controls.Add(PanneauBlocInformation);
			PanneauPrincipal.Controls.Add(TableContenu);
			PanneauPrincipal.Dock = DockStyle.Fill;
			PanneauPrincipal.Location = new Point(0, 0);
			PanneauPrincipal.Name = "PanneauPrincipal";
			PanneauPrincipal.Size = new Size(380, 150);
			PanneauPrincipal.TabIndex = 0;
			// 
			// PanneauBlocInformation
			// 
			PanneauBlocInformation.BackColor = Color.FromArgb(46, 204, 113);
			PanneauBlocInformation.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Bottom;
			PanneauBlocInformation.Controls.Add(ImageBlocInformation);
			PanneauBlocInformation.Location = new Point(0, 0);
			PanneauBlocInformation.Name = "PanneauBlocInformation";
			PanneauBlocInformation.Padding = new Padding(10);
			PanneauBlocInformation.Size = new Size(64, 150);
			PanneauBlocInformation.TabIndex = 0;
			// 
			// ImageBlocInformation
			// 
			ImageBlocInformation.Dock = DockStyle.Fill;
			ImageBlocInformation.Location = new Point(10, 10);
			ImageBlocInformation.Name = "ImageBlocInformation";
			ImageBlocInformation.Size = new Size(44, 130);
			ImageBlocInformation.SizeMode = PictureBoxSizeMode.CenterImage;
			ImageBlocInformation.TabIndex = 0;
			ImageBlocInformation.TabStop = false;
			// 
			// TableContenu
			// 
			TableContenu.BackColor = Color.FromArgb(28, 28, 32);
			TableContenu.ColumnCount = 1;
			TableContenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			TableContenu.Controls.Add(LibelleApplication, 0, 0);
			TableContenu.Controls.Add(LibelleTitre, 0, 1);
			TableContenu.Controls.Add(LibelleMessage, 0, 2);
			TableContenu.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
			TableContenu.Controls.Add(PanneauBoutons, 0, 3);
			TableContenu.Location = new Point(64, 0);
			TableContenu.Name = "TableContenu";
			TableContenu.Padding = new Padding(16, 12, 12, 10);
			TableContenu.RowCount = 4;
			TableContenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
			TableContenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
			TableContenu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			TableContenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
			TableContenu.Size = new Size(316, 150);
			TableContenu.TabIndex = 1;
			// 
			// LibelleApplication
			// 
			LibelleApplication.AutoEllipsis = true;
			LibelleApplication.Dock = DockStyle.Fill;
			LibelleApplication.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
			LibelleApplication.ForeColor = Color.FromArgb(178, 178, 188);
			LibelleApplication.Location = new Point(16, 12);
			LibelleApplication.Margin = Padding.Empty;
			LibelleApplication.Name = "LibelleApplication";
			LibelleApplication.Size = new Size(288, 20);
			LibelleApplication.TabIndex = 0;
			LibelleApplication.Text = "Galactic-Shrine";
			LibelleApplication.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// LibelleTitre
			// 
			LibelleTitre.AutoEllipsis = true;
			LibelleTitre.Dock = DockStyle.Fill;
			LibelleTitre.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
			LibelleTitre.ForeColor = Color.White;
			LibelleTitre.Location = new Point(16, 32);
			LibelleTitre.Margin = Padding.Empty;
			LibelleTitre.Name = "LibelleTitre";
			LibelleTitre.Size = new Size(288, 30);
			LibelleTitre.TabIndex = 1;
			LibelleTitre.Text = "Notification";
			LibelleTitre.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// LibelleMessage
			// 
			LibelleMessage.AutoEllipsis = true;
			LibelleMessage.Dock = DockStyle.Fill;
			LibelleMessage.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
			LibelleMessage.ForeColor = Color.FromArgb(226, 226, 234);
			LibelleMessage.Location = new Point(16, 62);
			LibelleMessage.Margin = Padding.Empty;
			LibelleMessage.Name = "LibelleMessage";
			LibelleMessage.Size = new Size(288, 42);
			LibelleMessage.TabIndex = 2;
			LibelleMessage.Text = "Message de notification";
			LibelleMessage.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// PanneauBoutons
			// 
			PanneauBoutons.Controls.Add(BoutonFermer);
			PanneauBoutons.Dock = DockStyle.Fill;
			PanneauBoutons.FlowDirection = FlowDirection.RightToLeft;
			PanneauBoutons.Location = new Point(16, 104);
			PanneauBoutons.Margin = Padding.Empty;
			PanneauBoutons.Name = "PanneauBoutons";
			PanneauBoutons.Size = new Size(288, 36);
			PanneauBoutons.TabIndex = 3;
			PanneauBoutons.WrapContents = false;
			// 
			// BoutonFermer
			// 
			BoutonFermer.AutoSize = true;
			BoutonFermer.BackColor = Color.FromArgb(48, 48, 56);
			BoutonFermer.Cursor = Cursors.Hand;
			BoutonFermer.FlatStyle = FlatStyle.Flat;
			BoutonFermer.ForeColor = Color.White;
			BoutonFermer.Location = new Point(202, 4);
			BoutonFermer.Margin = new Padding(8, 4, 0, 0);
			BoutonFermer.MinimumSize = new Size(86, 28);
			BoutonFermer.Name = "BoutonFermer";
			BoutonFermer.Size = new Size(86, 28);
			BoutonFermer.TabIndex = 0;
			BoutonFermer.Text = "Fermer";
			BoutonFermer.UseVisualStyleBackColor = false;
			BoutonFermer.Click += BoutonFermer_Click;
			// 
			// FormulaireNotificationPersonnalisee
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Dpi;
			BackColor = Color.FromArgb(28, 28, 32);
			ClientSize = new Size(380, 150);
			Controls.Add(PanneauPrincipal);
			DoubleBuffered = true;
			FormBorderStyle = FormBorderStyle.None;
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "FormulaireNotificationPersonnalisee";
			ShowIcon = false;
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.Manual;
			Text = "Notification";
			TopMost = true;
			PanneauPrincipal.ResumeLayout(false);
			PanneauBlocInformation.ResumeLayout(false);
			((ISupportInitialize)ImageBlocInformation).EndInit();
			TableContenu.ResumeLayout(false);
			PanneauBoutons.ResumeLayout(false);
			PanneauBoutons.PerformLayout();
			ResumeLayout(false);
		}
	}
}
