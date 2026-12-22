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
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Media;
using System.Windows.Forms;
using GalacticShrine.Enumeration.Notification;
using GalacticShrine.Notifications;

namespace GalacticShrine.Notifications.WinForms {

	/**
	 * <summary>
	 *   [FR] Fenêtre popup personnalisée pour les notifications Galactic-Shrine.
	 *   [EN] Custom popup window for Galactic-Shrine notifications.
	 * </summary>
	 * <remarks>
	 *   [FR] Les contrôles du Designer restent disponibles pour modifier manuellement l'apparence de base. Au runtime, un contrôle de rendu unique dessine la notification complète afin d'éviter les problèmes de superposition entre panels, images et libellés.
	 *   [EN] Designer controls remain available to manually edit the base appearance. At runtime, a single rendering control draws the whole notification to avoid layering issues between panels, images and labels.
	 * </remarks>
	 **/
	public partial class FormulaireNotificationPersonnalisee : Form {

		/**
		 * <summary>
		 *   [FR] Options utilisées pour l'affichage.
		 *   [EN] Options used for display.
		 * </summary>
		 **/
		private OptionsNotification _Options = new();

		/**
		 * <summary>
		 *   [FR] Minuterie de fermeture automatique.
		 *   [EN] Automatic close timer.
		 * </summary>
		 **/
		private readonly System.Windows.Forms.Timer _MinuterieFermeture = new();

		/**
		 * <summary>
		 *   [FR] Minuterie d'animation d'opacité.
		 *   [EN] Opacity animation timer.
		 * </summary>
		 **/
		private readonly System.Windows.Forms.Timer _MinuterieAnimation = new();

		private bool _FermetureEnCours;
		private Color _CouleurAccent = Color.FromArgb(52, 152, 219);
		private Color _CouleurBordure = Color.FromArgb(70, 70, 82);
		private Color _CouleurApplicationTexte = Color.FromArgb(178, 178, 188);
		private Color _CouleurTitreTexte = Color.White;
		private Color _CouleurMessageTexte = Color.FromArgb(226, 226, 234);
		private Color _CouleurBouton = Color.FromArgb(48, 48, 56);
		private Color _CouleurBoutonTexte = Color.White;
		private Color _CouleurBoutonBordure = Color.FromArgb(74, 74, 86);
		private int _LargeurBlocInformationDesigner = LargeurBlocInformationParDefaut;
		private ControleNotificationRendu? _ControleRenduRuntime;

		/**
		 * <summary>
		 *   [FR] Largeur utilisée pour le bloc d'information lorsque le Designer n'a pas encore fourni de taille valide.
		 *   [EN] Width used for the information block when the Designer has not yet provided a valid size.
		 * </summary>
		 **/
		private const int LargeurBlocInformationParDefaut = 64;

		/**
		 * <summary>
		 *   [FR] Constructeur requis par le Designer WinForms.
		 *   [EN] Constructor required by the WinForms Designer.
		 * </summary>
		 **/
		public FormulaireNotificationPersonnalisee() {

			InitializeComponent();
			CapturerDispositionDesigner();

			if(!EstEnModeConception()) {

				AppliquerOptionsVisuelles();
				ConfigurerMinuteries();
			}
		}

		/**
		 * <summary>
		 *   [FR] Initialise une nouvelle instance de la classe <see cref="FormulaireNotificationPersonnalisee"/>.
		 *   [EN] Initializes a new instance of the <see cref="FormulaireNotificationPersonnalisee"/> class.
		 * </summary>
		 * <param name="Options">
		 *   [FR] Options d'affichage de la notification.
		 *   [EN] Notification display options.
		 * </param>
		 **/
		public FormulaireNotificationPersonnalisee(OptionsNotification Options) {

			_Options = Options ?? throw new ArgumentNullException(nameof(Options));
			InitializeComponent();
			CapturerDispositionDesigner();
			AppliquerOptionsVisuelles();
			ConfigurerMinuteries();
			JouerSonNotification();
		}

		private void AppliquerOptionsVisuelles() {

			TemplateNotification Template = _Options.Template ?? new TemplateNotification();
			TemplateNotificationCouleurs Couleurs = Template.Couleurs ?? new TemplateNotificationCouleurs();
			TemplateNotificationImages Images = Template.Images ?? new TemplateNotificationImages();

			_CouleurAccent = LireCouleur(Couleurs.CouleurAccent, ObtenirCouleurAccent(_Options.Type));
			_CouleurBordure = LireCouleur(Couleurs.CouleurBordure, Color.FromArgb(70, 70, 82));
			_CouleurApplicationTexte = LireCouleur(Couleurs.CouleurApplication, Color.FromArgb(178, 178, 188));
			_CouleurTitreTexte = LireCouleur(Couleurs.CouleurTitre, Color.White);
			_CouleurMessageTexte = LireCouleur(Couleurs.CouleurMessage, Color.FromArgb(226, 226, 234));
			_CouleurBouton = LireCouleur(Couleurs.CouleurBouton, Color.FromArgb(48, 48, 56));
			_CouleurBoutonTexte = LireCouleur(Couleurs.CouleurBoutonTexte, Color.White);
			_CouleurBoutonBordure = LireCouleur(Couleurs.CouleurBoutonBordure, Color.FromArgb(74, 74, 86));

			Color CouleurFond = LireCouleur(Couleurs.CouleurArrierePlan, Color.FromArgb(28, 28, 32));
			Color CouleurBloc = LireCouleur(Couleurs.CouleurBlocInformation, _CouleurAccent);

			ClientSize = new Size(Math.Max(260, _Options.Largeur), Math.Max(110, _Options.Hauteur));
			BackColor = CouleurFond;
			FormBorderStyle = FormBorderStyle.None;
			MaximizeBox = false;
			MinimizeBox = false;
			Opacity = 0D;
			ShowIcon = false;
			ShowInTaskbar = _Options.AfficherDansBarreDesTaches;
			StartPosition = FormStartPosition.Manual;
			Text = _Options.Titre;
			TopMost = _Options.ToujoursAuDessus;

			ConfigurerControlesDesigner(CouleurFond, CouleurBloc, Template.Style == StyleNotification.TroisD);

			if(!EstEnModeConception())
				ConfigurerControleRenduRuntime(Template, Images, CouleurFond, CouleurBloc);

			Location = CalculerPosition();
			Invalidate(true);
		}

		/**
		 * <summary>
		 *   [FR] Applique les valeurs aux contrôles Designer conservés pour les modifications manuelles.
		 *   [EN] Applies values to Designer controls kept for manual editing.
		 * </summary>
		 **/
		private void ConfigurerControlesDesigner(Color CouleurFond, Color CouleurBloc, bool StyleTroisD) {

			PanneauPrincipal.BackColor = CouleurFond;
			PanneauBlocInformation.BackColor = CouleurBloc;
			TableContenu.BackColor = CouleurFond;
			PanneauBoutons.BackColor = CouleurFond;

			LibelleApplication.Text = _Options.NomApplication;
			LibelleTitre.Text = _Options.Titre;
			LibelleMessage.Text = _Options.Message;
			BoutonFermer.Text = _Options.TexteBoutonFermeture;
			BoutonFermer.Visible = _Options.AfficherBoutonFermeture;
			PanneauBoutons.Visible = _Options.AfficherBoutonFermeture;

			LibelleApplication.ForeColor = _CouleurApplicationTexte;
			LibelleTitre.ForeColor = _CouleurTitreTexte;
			LibelleMessage.ForeColor = _CouleurMessageTexte;
			BoutonFermer.BackColor = _CouleurBouton;
			BoutonFermer.ForeColor = _CouleurBoutonTexte;
			BoutonFermer.FlatStyle = StyleTroisD ? FlatStyle.Popup : FlatStyle.Flat;
			BoutonFermer.FlatAppearance.BorderColor = _CouleurBoutonBordure;
			BoutonFermer.FlatAppearance.BorderSize = 1;
			PanneauBlocInformation.BorderStyle = StyleTroisD ? BorderStyle.Fixed3D : BorderStyle.None;

			AjusterDispositionDesigner(CouleurFond);
		}

		/**
		 * <summary>
		 *   [FR] Configure le contrôle de rendu runtime unique.
		 *   [EN] Configures the single runtime rendering control.
		 * </summary>
		 **/
		private void ConfigurerControleRenduRuntime(TemplateNotification Template, TemplateNotificationImages Images, Color CouleurFond, Color CouleurBloc) {

			if(_ControleRenduRuntime == null) {

				_ControleRenduRuntime = new ControleNotificationRendu {
					Name = "ControleRenduRuntime",
					Dock = DockStyle.Fill,
					TabStop = false
				};
				_ControleRenduRuntime.FermetureDemandee += (_, _) => DemarrerFermeture();
				Controls.Add(_ControleRenduRuntime);
			}

			PanneauPrincipal.Visible = false;
			PanneauPrincipal.SendToBack();

			Image? ImageFond = null;
			Image? ImageBloc = null;
			Image? ImageIcone = null;

			if(Template.Mode == ModeTemplateNotification.Images) {

				ImageFond = ChargerImage(Images.ImageArrierePlan);
				ImageBloc = ChargerImage(Images.ImageBlocInformation);
				ImageIcone = ChargerImage(Images.ImageIcone);
			}

			ImageIcone ??= CreerIconeType(_Options.Type, Template.Mode == ModeTemplateNotification.Couleurs ? Color.White : _CouleurAccent);

			int LargeurBloc = CalculerLargeurBlocInformation();
			Padding Espacement = TableContenu.Padding;

			_ControleRenduRuntime.MettreAJour(
				_Options,
				Template.Mode,
				Template.Style,
				CouleurFond,
				CouleurBloc,
				_CouleurBordure,
				_CouleurApplicationTexte,
				_CouleurTitreTexte,
				_CouleurMessageTexte,
				_CouleurBouton,
				_CouleurBoutonTexte,
				_CouleurBoutonBordure,
				LargeurBloc,
				Espacement,
				LibelleApplication.Font,
				LibelleTitre.Font,
				LibelleMessage.Font,
				BoutonFermer.Font,
				ImageFond,
				ImageBloc,
				ImageIcone
			);

			_ControleRenduRuntime.Visible = true;
			_ControleRenduRuntime.BringToFront();
			_ControleRenduRuntime.Invalidate();
		}

		/**
		 * <summary>
		 *   [FR] Capture la largeur définie dans le Designer WinForms avant les ajustements dynamiques.
		 *   [EN] Captures the width defined in the WinForms Designer before dynamic layout adjustments.
		 * </summary>
		 **/
		private void CapturerDispositionDesigner() {

			if(PanneauBlocInformation is not null && PanneauBlocInformation.Width > 0)
				_LargeurBlocInformationDesigner = PanneauBlocInformation.Width;
		}

		private int CalculerLargeurBlocInformation() {

			int LargeurSource = _LargeurBlocInformationDesigner > 0 ? _LargeurBlocInformationDesigner : LargeurBlocInformationParDefaut;
			int LargeurMinimumBloc = ClientSize.Width >= 240 ? 48 : 0;
			int LargeurMaximumBloc = Math.Max(LargeurMinimumBloc, Math.Min(140, ClientSize.Width / 3));
			return Math.Min(Math.Max(LargeurMinimumBloc, LargeurSource), LargeurMaximumBloc);
		}

		/**
		 * <summary>
		 *   [FR] Ajuste les contrôles Designer pour que l'aperçu reste cohérent.
		 *   [EN] Adjusts Designer controls so the preview remains coherent.
		 * </summary>
		 **/
		private void AjusterDispositionDesigner(Color CouleurFond) {

			if(ClientSize.Width <= 0 || ClientSize.Height <= 0)
				return;

			int LargeurBloc = CalculerLargeurBlocInformation();
			int LargeurContenu = Math.Max(1, ClientSize.Width - LargeurBloc);

			PanneauPrincipal.Dock = DockStyle.Fill;
			PanneauBlocInformation.Dock = DockStyle.None;
			PanneauBlocInformation.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Bottom;
			PanneauBlocInformation.Location = new Point(0, 0);
			PanneauBlocInformation.Size = new Size(LargeurBloc, ClientSize.Height);
			PanneauBlocInformation.Visible = LargeurBloc > 0;

			TableContenu.Dock = DockStyle.None;
			TableContenu.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
			TableContenu.Location = new Point(LargeurBloc, 0);
			TableContenu.Size = new Size(LargeurContenu, ClientSize.Height);
			TableContenu.BackColor = CouleurFond;
			TableContenu.PerformLayout();
		}

		private void JouerSonNotification() {

			OptionsSonNotification Son = _Options.Son ?? new OptionsSonNotification();

			if(!Son.EmettreSon || Son.Type == TypeSonNotification.Aucun)
				return;

			try {

				if(Son.Type == TypeSonNotification.Personnalise && !string.IsNullOrWhiteSpace(Son.CheminFichier) && File.Exists(Son.CheminFichier)) {

					SoundPlayer Lecteur = new(Son.CheminFichier);

					if(Son.LectureAsynchrone)
						Lecteur.Play();
					else {

						using(Lecteur)
							Lecteur.PlaySync();
					}

					return;
				}

				ObtenirSonSysteme(ResoudreTypeSon(Son.Type)).Play();
			}
			catch {

				SystemSounds.Beep.Play();
			}
		}

		private TypeSonNotification ResoudreTypeSon(TypeSonNotification TypeSon) {

			if(TypeSon != TypeSonNotification.Automatique)
				return TypeSon;

			return _Options.Type switch {
				TypeNotification.Succes => TypeSonNotification.Succes,
				TypeNotification.Avertissement => TypeSonNotification.Avertissement,
				TypeNotification.Erreur => TypeSonNotification.Erreur,
				TypeNotification.Question => TypeSonNotification.Question,
				_ => TypeSonNotification.Information
			};
		}

		private static SystemSound ObtenirSonSysteme(TypeSonNotification TypeSon)
			=> TypeSon switch {
				TypeSonNotification.Succes => SystemSounds.Asterisk,
				TypeSonNotification.Avertissement => SystemSounds.Exclamation,
				TypeSonNotification.Erreur => SystemSounds.Hand,
				TypeSonNotification.Question => SystemSounds.Question,
				TypeSonNotification.Bip => SystemSounds.Beep,
				_ => SystemSounds.Asterisk
			};

		private void ConfigurerMinuteries() {

			_MinuterieAnimation.Interval = 15;
			_MinuterieAnimation.Tick += (_, _) => AnimerOpacite();
			_MinuterieAnimation.Start();

			if(_Options.FermerAutomatiquement) {

				_MinuterieFermeture.Interval = Math.Max(1000, _Options.DureeAffichage);
				_MinuterieFermeture.Tick += (_, _) => DemarrerFermeture();
				_MinuterieFermeture.Start();
			}
		}

		private void BoutonFermer_Click(object? Sender, EventArgs Evenement)
			=> DemarrerFermeture();

		private Point CalculerPosition() {

			Rectangle Zone = Screen.FromPoint(Cursor.Position).WorkingArea;
			int Marge = Math.Max(0, _Options.Marge);

			return _Options.Position switch {
				PositionNotification.BasGauche => new Point(Zone.Left + Marge, Zone.Bottom - Height - Marge),
				PositionNotification.HautDroite => new Point(Zone.Right - Width - Marge, Zone.Top + Marge),
				PositionNotification.HautGauche => new Point(Zone.Left + Marge, Zone.Top + Marge),
				PositionNotification.Centre => new Point(Zone.Left + ((Zone.Width - Width) / 2), Zone.Top + ((Zone.Height - Height) / 2)),
				_ => new Point(Zone.Right - Width - Marge, Zone.Bottom - Height - Marge)
			};
		}

		private void AnimerOpacite() {

			if(_FermetureEnCours) {

				Opacity -= 0.08D;

				if(Opacity <= 0D) {

					_MinuterieAnimation.Stop();
					Close();
				}

				return;
			}

			if(Opacity < 1D)
				Opacity = Math.Min(1D, Opacity + 0.08D);
			else
				_MinuterieAnimation.Stop();
		}

		private void DemarrerFermeture() {

			if(_FermetureEnCours)
				return;

			_FermetureEnCours = true;
			_MinuterieFermeture.Stop();
			_MinuterieAnimation.Start();
		}

		protected override void OnFormClosed(FormClosedEventArgs Evenement) {

			_MinuterieFermeture.Dispose();
			_MinuterieAnimation.Dispose();
			base.OnFormClosed(Evenement);
		}

		protected override void OnShown(EventArgs Evenement) {

			base.OnShown(Evenement);
			_ControleRenduRuntime?.Invalidate();
		}

		private bool EstEnModeConception()
			=> LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;

		private static Color ObtenirCouleurAccent(TypeNotification Type)
			=> Type switch {
				TypeNotification.Succes => Color.FromArgb(46, 204, 113),
				TypeNotification.Avertissement => Color.FromArgb(243, 156, 18),
				TypeNotification.Erreur => Color.FromArgb(231, 76, 60),
				TypeNotification.Question => Color.FromArgb(155, 89, 182),
				TypeNotification.Personnalise => Color.FromArgb(52, 152, 219),
				_ => Color.FromArgb(52, 152, 219)
			};

		private static Color LireCouleur(string? Valeur, Color CouleurParDefaut) {

			if(string.IsNullOrWhiteSpace(Valeur))
				return CouleurParDefaut;

			try {

				return ColorTranslator.FromHtml(Valeur);
			}
			catch {

				return CouleurParDefaut;
			}
		}

		private static Image? ChargerImage(string? Chemin) {

			if(string.IsNullOrWhiteSpace(Chemin) || !File.Exists(Chemin))
				return null;

			try {

				string Extension = Path.GetExtension(Chemin).ToLowerInvariant();

				if(Extension == ".ico") {

					using Icon Icone = new(Chemin);
					return Icone.ToBitmap();
				}

				if(Extension == ".exe" || Extension == ".dll") {

					Icon? IconeExtraite = Icon.ExtractAssociatedIcon(Chemin);

					if(IconeExtraite != null) {

						Bitmap Copie = IconeExtraite.ToBitmap();
						IconeExtraite.Dispose();
						return Copie;
					}
				}

				using Image Source = Image.FromFile(Chemin);
				return new Bitmap(Source);
			}
			catch {

				return null;
			}
		}

		private static Image CreerIconeType(TypeNotification Type, Color Couleur) {

			Bitmap Image = new(36, 36);

			using Graphics Graphique = Graphics.FromImage(Image);
			Graphique.SmoothingMode = SmoothingMode.AntiAlias;
			Graphique.Clear(Color.Transparent);

			using Pen Stylo = new(Couleur, 3F) { StartCap = LineCap.Round, EndCap = LineCap.Round };
			using Brush Brosse = new SolidBrush(Couleur);

			switch(Type) {

				case TypeNotification.Succes:
					Graphique.DrawLine(Stylo, 9, 19, 16, 26);
					Graphique.DrawLine(Stylo, 16, 26, 28, 10);
					break;

				case TypeNotification.Erreur:
					Graphique.DrawLine(Stylo, 11, 11, 25, 25);
					Graphique.DrawLine(Stylo, 25, 11, 11, 25);
					break;

				case TypeNotification.Avertissement:
					Point[] Points = { new(18, 6), new(31, 29), new(5, 29) };
					Graphique.DrawPolygon(Stylo, Points);
					Graphique.FillEllipse(Brosse, 16, 22, 4, 4);
					Graphique.DrawLine(Stylo, 18, 14, 18, 20);
					break;

				case TypeNotification.Question:
					using(Font Police = new("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point))
						Graphique.DrawString("?", Police, Brosse, new PointF(9, 1));
					break;

				default:
					Graphique.FillEllipse(Brosse, 16, 10, 4, 4);
					Graphique.DrawLine(Stylo, 18, 17, 18, 28);
					break;
			}

			return Image;
		}

		private static GraphicsPath CreerRectangleArrondi(Rectangle Rectangle, int Rayon) {

			int Diametre = Rayon * 2;
			GraphicsPath Chemin = new();

			Chemin.AddArc(Rectangle.Left, Rectangle.Top, Diametre, Diametre, 180F, 90F);
			Chemin.AddArc(Rectangle.Right - Diametre, Rectangle.Top, Diametre, Diametre, 270F, 90F);
			Chemin.AddArc(Rectangle.Right - Diametre, Rectangle.Bottom - Diametre, Diametre, Diametre, 0F, 90F);
			Chemin.AddArc(Rectangle.Left, Rectangle.Bottom - Diametre, Diametre, Diametre, 90F, 90F);
			Chemin.CloseFigure();

			return Chemin;
		}

		/**
		 * <summary>
		 *   [FR] Contrôle runtime qui dessine toute la notification au premier plan.
		 *   [EN] Runtime control that draws the whole notification in the foreground.
		 * </summary>
		 **/
		private sealed class ControleNotificationRendu : Control {

			private OptionsNotification _Options = new();
			private ModeTemplateNotification _Mode = ModeTemplateNotification.Couleurs;
			private StyleNotification _Style = StyleNotification.Flat;
			private Color _CouleurFond = Color.FromArgb(28, 28, 32);
			private Color _CouleurBloc = Color.FromArgb(46, 204, 113);
			private Color _CouleurBordure = Color.FromArgb(70, 70, 82);
			private Color _CouleurApplication = Color.FromArgb(178, 178, 188);
			private Color _CouleurTitre = Color.White;
			private Color _CouleurMessage = Color.FromArgb(226, 226, 234);
			private Color _CouleurBouton = Color.FromArgb(48, 48, 56);
			private Color _CouleurBoutonTexte = Color.White;
			private Color _CouleurBoutonBordure = Color.FromArgb(74, 74, 86);
			private int _LargeurBloc = 64;
			private Padding _Espacement = new(16, 12, 12, 10);
			private Font _PoliceApplication = SystemFonts.MessageBoxFont;
			private Font _PoliceTitre = SystemFonts.MessageBoxFont;
			private Font _PoliceMessage = SystemFonts.MessageBoxFont;
			private Font _PoliceBouton = SystemFonts.MessageBoxFont;
			private Image? _ImageFond;
			private Image? _ImageBloc;
			private Image? _ImageIcone;
			private Rectangle _ZoneBouton = Rectangle.Empty;
			private bool _SurBouton;

			public event EventHandler? FermetureDemandee;

			public ControleNotificationRendu() {

				DoubleBuffered = true;
				ResizeRedraw = true;
				SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
				UpdateStyles();
			}

			public void MettreAJour(
				OptionsNotification Options,
				ModeTemplateNotification Mode,
				StyleNotification Style,
				Color CouleurFond,
				Color CouleurBloc,
				Color CouleurBordure,
				Color CouleurApplication,
				Color CouleurTitre,
				Color CouleurMessage,
				Color CouleurBouton,
				Color CouleurBoutonTexte,
				Color CouleurBoutonBordure,
				int LargeurBloc,
				Padding Espacement,
				Font PoliceApplication,
				Font PoliceTitre,
				Font PoliceMessage,
				Font PoliceBouton,
				Image? ImageFond,
				Image? ImageBloc,
				Image? ImageIcone
			) {

				_Options = Options;
				_Mode = Mode;
				_Style = Style;
				_CouleurFond = CouleurFond;
				_CouleurBloc = CouleurBloc;
				_CouleurBordure = CouleurBordure;
				_CouleurApplication = CouleurApplication;
				_CouleurTitre = CouleurTitre;
				_CouleurMessage = CouleurMessage;
				_CouleurBouton = CouleurBouton;
				_CouleurBoutonTexte = CouleurBoutonTexte;
				_CouleurBoutonBordure = CouleurBoutonBordure;
				_LargeurBloc = Math.Max(0, LargeurBloc);
				_Espacement = Espacement;
				_PoliceApplication = PoliceApplication;
				_PoliceTitre = PoliceTitre;
				_PoliceMessage = PoliceMessage;
				_PoliceBouton = PoliceBouton;
				_ImageFond = ImageFond;
				_ImageBloc = ImageBloc;
				_ImageIcone = ImageIcone;
				BackColor = CouleurFond;
				Invalidate();
			}

			protected override void OnPaint(PaintEventArgs Evenement) {

				base.OnPaint(Evenement);
				Graphics Graphique = Evenement.Graphics;
				Graphique.SmoothingMode = SmoothingMode.AntiAlias;
				Graphique.InterpolationMode = InterpolationMode.HighQualityBicubic;
				Graphique.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

				Rectangle ZoneTotale = ClientRectangle;

				if(ZoneTotale.Width <= 0 || ZoneTotale.Height <= 0)
					return;

				DessinerFond(Graphique, ZoneTotale);
				DessinerBloc(Graphique, ZoneTotale);
				DessinerTextes(Graphique, ZoneTotale);
				DessinerBordure(Graphique, ZoneTotale);
			}

			private void DessinerFond(Graphics Graphique, Rectangle ZoneTotale) {

				using Brush BrosseFond = new SolidBrush(_CouleurFond);
				Graphique.FillRectangle(BrosseFond, ZoneTotale);

				if(_Mode == ModeTemplateNotification.Images && _ImageFond != null)
					Graphique.DrawImage(_ImageFond, ZoneTotale);
			}

			private void DessinerBloc(Graphics Graphique, Rectangle ZoneTotale) {

				int LargeurBloc = Math.Min(_LargeurBloc, Math.Max(0, ZoneTotale.Width / 2));
				Rectangle ZoneBloc = new(0, 0, LargeurBloc, ZoneTotale.Height);

				if(ZoneBloc.Width <= 0)
					return;

				using Brush BrosseBloc = new SolidBrush(_CouleurBloc);
				Graphique.FillRectangle(BrosseBloc, ZoneBloc);

				if(_Mode == ModeTemplateNotification.Images && _ImageBloc != null)
					Graphique.DrawImage(_ImageBloc, ZoneBloc);

				if(_ImageIcone != null) {

					int TailleIcone = Math.Min(42, Math.Max(24, Math.Min(ZoneBloc.Width - 18, ZoneBloc.Height - 18)));

					if(TailleIcone > 0) {

						Rectangle ZoneIcone = new(
							ZoneBloc.Left + ((ZoneBloc.Width - TailleIcone) / 2),
							ZoneBloc.Top + ((ZoneBloc.Height - TailleIcone) / 2),
							TailleIcone,
							TailleIcone
						);
						Graphique.DrawImage(_ImageIcone, ZoneIcone);
					}
				}

				if(_Style == StyleNotification.TroisD)
					ControlPaint.DrawBorder3D(Graphique, ZoneBloc, Border3DStyle.RaisedInner);
			}

			private void DessinerTextes(Graphics Graphique, Rectangle ZoneTotale) {

				int LargeurBloc = Math.Min(_LargeurBloc, Math.Max(0, ZoneTotale.Width / 2));
				Rectangle ZoneContenu = new(LargeurBloc, 0, Math.Max(1, ZoneTotale.Width - LargeurBloc), ZoneTotale.Height);
				Rectangle ZoneTexte = Rectangle.FromLTRB(
					ZoneContenu.Left + _Espacement.Left,
					ZoneContenu.Top + _Espacement.Top,
					ZoneContenu.Right - _Espacement.Right,
					ZoneContenu.Bottom - _Espacement.Bottom
				);

				if(ZoneTexte.Width <= 0 || ZoneTexte.Height <= 0)
					return;

				int HauteurApplication = Math.Max(18, TextRenderer.MeasureText(_Options.NomApplication ?? string.Empty, _PoliceApplication).Height);
				int HauteurTitre = Math.Max(28, TextRenderer.MeasureText(_Options.Titre ?? string.Empty, _PoliceTitre).Height + 4);
				int HauteurBouton = _Options.AfficherBoutonFermeture ? Math.Max(30, TextRenderer.MeasureText(_Options.TexteBoutonFermeture ?? string.Empty, _PoliceBouton).Height + 10) : 0;

				Rectangle ZoneApplication = new(ZoneTexte.Left, ZoneTexte.Top, ZoneTexte.Width, HauteurApplication);
				Rectangle ZoneTitre = new(ZoneTexte.Left, ZoneApplication.Bottom + 2, ZoneTexte.Width, HauteurTitre);
				int BasMessage = _Options.AfficherBoutonFermeture ? ZoneTexte.Bottom - HauteurBouton - 6 : ZoneTexte.Bottom;
				Rectangle ZoneMessage = new(ZoneTexte.Left, ZoneTitre.Bottom + 4, ZoneTexte.Width, Math.Max(18, BasMessage - ZoneTitre.Bottom - 4));

				TextFormatFlags FormatLigne = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
				TextFormatFlags FormatMessage = TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

				DessinerTexte(Graphique, _Options.NomApplication ?? string.Empty, _PoliceApplication, ZoneApplication, _CouleurApplication, FormatLigne, false);
				DessinerTexte(Graphique, _Options.Titre ?? string.Empty, _PoliceTitre, ZoneTitre, _CouleurTitre, FormatLigne, false);
				DessinerTexte(Graphique, _Options.Message ?? string.Empty, _PoliceMessage, ZoneMessage, _CouleurMessage, FormatMessage, true);

				DessinerBouton(Graphique, ZoneTexte, HauteurBouton);
			}

			private void DessinerTexte(Graphics Graphique, string Texte, Font Police, Rectangle Zone, Color Couleur, TextFormatFlags Format, bool Multiligne) {

				if(string.IsNullOrEmpty(Texte) || Zone.Width <= 0 || Zone.Height <= 0)
					return;

				if(_Mode == ModeTemplateNotification.Images || _Style == StyleNotification.TroisD) {

					Rectangle ZoneOmbre = new(Zone.X + 1, Zone.Y + 1, Zone.Width, Zone.Height);
					TextRenderer.DrawText(Graphique, Texte, Police, ZoneOmbre, Color.FromArgb(190, 0, 0, 0), Format);
				}

				TextRenderer.DrawText(Graphique, Texte, Police, Zone, Couleur, Format);
			}

			private void DessinerBouton(Graphics Graphique, Rectangle ZoneTexte, int HauteurBouton) {

				_ZoneBouton = Rectangle.Empty;

				if(!_Options.AfficherBoutonFermeture)
					return;

				Size TailleTexte = TextRenderer.MeasureText(_Options.TexteBoutonFermeture ?? string.Empty, _PoliceBouton);
				int LargeurBouton = Math.Max(86, TailleTexte.Width + 26);
				int Hauteur = Math.Max(28, HauteurBouton - 2);
				_ZoneBouton = new Rectangle(
					Math.Max(ZoneTexte.Left, ZoneTexte.Right - LargeurBouton),
					Math.Max(ZoneTexte.Top, ZoneTexte.Bottom - Hauteur),
					LargeurBouton,
					Hauteur
				);

				Color FondBouton = _SurBouton ? ControlPaint.Light(_CouleurBouton) : _CouleurBouton;

				using Brush Brosse = new SolidBrush(FondBouton);
				Graphique.FillRectangle(Brosse, _ZoneBouton);

				using Pen Stylo = new(_CouleurBoutonBordure, 1F);
				Graphique.DrawRectangle(Stylo, Rectangle.Inflate(_ZoneBouton, -1, -1));

				TextRenderer.DrawText(Graphique, _Options.TexteBoutonFermeture ?? string.Empty, _PoliceBouton, _ZoneBouton, _CouleurBoutonTexte, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
			}

			private void DessinerBordure(Graphics Graphique, Rectangle ZoneTotale) {

				Rectangle Zone = Rectangle.Inflate(ZoneTotale, -1, -1);

				if(_Style == StyleNotification.TroisD)
					ControlPaint.DrawBorder3D(Graphique, ZoneTotale, Border3DStyle.RaisedOuter);
				else {

					using Pen Stylo = new(_CouleurBordure, 1F);
					Graphique.DrawRectangle(Stylo, Zone);
				}
			}

			protected override void OnMouseMove(MouseEventArgs Evenement) {

				base.OnMouseMove(Evenement);
				bool SurBouton = _Options.AfficherBoutonFermeture && _ZoneBouton.Contains(Evenement.Location);

				if(SurBouton != _SurBouton) {

					_SurBouton = SurBouton;
					Cursor = SurBouton ? Cursors.Hand : Cursors.Default;
					Invalidate(_ZoneBouton);
				}
			}

			protected override void OnMouseLeave(EventArgs Evenement) {

				base.OnMouseLeave(Evenement);

				if(_SurBouton) {

					_SurBouton = false;
					Cursor = Cursors.Default;
					Invalidate(_ZoneBouton);
				}
			}

			protected override void OnMouseDown(MouseEventArgs Evenement) {

				base.OnMouseDown(Evenement);

				if(Evenement.Button == MouseButtons.Left && _Options.AfficherBoutonFermeture && _ZoneBouton.Contains(Evenement.Location))
					FermetureDemandee?.Invoke(this, EventArgs.Empty);
			}
		}
	}
}
