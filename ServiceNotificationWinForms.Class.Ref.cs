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

using System;
using System.Threading;
using System.Windows.Forms;
using GalacticShrine.Enumeration.Notification;
using GalacticShrine.Interface.Notification;
using GalacticShrine.Notifications;

namespace GalacticShrine.Notifications.WinForms {

	/**
	 * <summary>
	 *   [FR] Service de notification personnalisée basé sur Windows Forms.
	 *   [EN] Custom notification service based on Windows Forms.
	 * </summary>
	 **/
	public class ServiceNotificationWinForms : ServiceNotificationInterface {

		/**
		 * <summary>
		 *   [FR] Affiche une notification à partir d'un objet d'options.
		 *   [EN] Displays a notification from an options object.
		 * </summary>
		 * <param name="Options">
		 *   [FR] Options d'affichage.
		 *   [EN] Display options.
		 * </param>
		 * <returns>
		 *   [FR] Résultat de la demande d'affichage.
		 *   [EN] Result of the display request.
		 * </returns>
		 **/
		public ResultatNotification Afficher(OptionsNotification Options) {

			if(Options == null)
				throw new ArgumentNullException(nameof(Options));

			OptionsNotification Copie = Options.Cloner();

			try {

				Form? FormulairePrincipal = Application.OpenForms.Count > 0 ? Application.OpenForms[0] : null;

				if(FormulairePrincipal != null && !FormulairePrincipal.IsDisposed) {

					if(FormulairePrincipal.InvokeRequired) {

						FormulairePrincipal.BeginInvoke(new Action(() => AfficherDansThreadUI(Copie)));
					}
					else {

						AfficherDansThreadUI(Copie);
					}
				}
				else if(Application.MessageLoop) {

					AfficherDansThreadUI(Copie);
				}
				else {

					Thread Fil = new(() => {

						Application.EnableVisualStyles();
						Application.SetCompatibleTextRenderingDefault(false);
						Application.Run(new FormulaireNotificationPersonnalisee(Copie));
					});

					Fil.SetApartmentState(ApartmentState.STA);
					Fil.IsBackground = true;
					Fil.Start();
				}

				return ResultatNotification.Succes();
			}
			catch(Exception Exception) {

				return ResultatNotification.Echec(Exception.Message);
			}
		}

		/**
		 * <summary>
		 *   [FR] Affiche une notification simple.
		 *   [EN] Displays a simple notification.
		 * </summary>
		 * <param name="Type">
		 *   [FR] Type logique de la notification.
		 *   [EN] Logical notification type.
		 * </param>
		 * <param name="Titre">
		 *   [FR] Titre de la notification.
		 *   [EN] Notification title.
		 * </param>
		 * <param name="Message">
		 *   [FR] Message principal de la notification.
		 *   [EN] Main notification message.
		 * </param>
		 * <returns>
		 *   [FR] Résultat de la demande d'affichage.
		 *   [EN] Result of the display request.
		 * </returns>
		 **/
		public ResultatNotification Afficher(TypeNotification Type, string Titre, string Message)
			=> Afficher(new OptionsNotification(Type, Titre, Message));

		/**
		 * <summary>
		 *   [FR] Affiche la fenêtre dans le thread UI courant.
		 *   [EN] Displays the window in the current UI thread.
		 * </summary>
		 * <param name="Options">
		 *   [FR] Options d'affichage.
		 *   [EN] Display options.
		 * </param>
		 **/
		private static void AfficherDansThreadUI(OptionsNotification Options) {

			FormulaireNotificationPersonnalisee Formulaire = new(Options);
			Formulaire.FormClosed += (_, _) => Formulaire.Dispose();
			Formulaire.Show();
		}
	}
}
