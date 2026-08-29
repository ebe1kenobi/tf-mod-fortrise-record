using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Monocle;
using TowerFall;

namespace TFModFortRiseRecord
{
  /// <summary>
  /// Le dessin commun aux deux lecteurs : l'image, et le bandeau du bas.
  ///
  /// Toute la difficulte tient a une distinction : l'ECRAN et l'INTERFACE n'ont pas la
  /// meme taille des qu'un mod elargit le jeu.
  ///
  /// WiderSet porte l'ecran a 420 de large, mais laisse l'interface a ses 320 d'origine
  /// et la recentre en translatant de +50 la matrice des couches d'interface - c'est ce
  /// qui permet a tout le menu vanilla, ecrit pour du 320, de rester centre sans etre
  /// retouche. Une entite d'interface qui dessine en 0 se retrouve donc a 50 sur
  /// l'ecran, et c'est ce decalage que l'on voyait sur l'image.
  ///
  /// D'ou le partage :
  ///
  /// - le BANDEAU reste dans l'interface, 320x240. C'est le repere de tout le reste du
  ///   jeu, il est centre quoi qu'il arrive, et rien n'en sort. Le calculer sur l'ecran
  ///   avait justement fait sortir l'etat et le compteur du cadre visible.
  ///
  /// - l'IMAGE se place sur l'ecran, dont la largeur est deduite de l'image ELLE-MEME :
  ///   un enregistrement est une capture d'ecran entiere, donc sa largeur est celle de
  ///   l'ecran ou il a ete pris. Rien n'est demande a WiderSet ni au moteur, et le
  ///   calcul vaut aussi bien quand aucun mod n'elargit le jeu - l'image fait alors 320
  ///   et le decalage est nul.
  /// </summary>
  internal static class ReplayView
  {
    /// <summary>La taille de l'interface du jeu. Elle ne change pas.</summary>
    public const float UiWidth = 320f;

    public const float UiHeight = 240f;

    /// <summary>Hauteur du bandeau : deux lignes de texte.</summary>
    public const float BarHeight = 26f;

    /// <summary>
    /// La largeur reellement affichee, qui n'est PAS toujours 320.
    ///
    /// Le mod WiderSet porte le jeu a 420 pixels de large, et ce nombre-la est celui
    /// dans lequel il faut cadrer. Le prendre pour une constante etait le defaut :
    /// l'image se posait comme si l'ecran faisait toujours 320, donc decalee de
    /// cinquante pixels des que la largeur changeait.
    /// </summary>
    private static float ScreenWidth
    {
      get
      {
        Monocle.Screen screen = Engine.Instance != null ? Engine.Instance.Screen : null;
        return screen != null && screen.Width > 0 ? screen.Width : UiWidth;
      }
    }

    /// <summary>
    /// Le fond noir, et l'image posee dessus, RAMENEE dans l'ecran.
    ///
    /// <b>Un enregistrement n'a pas forcement la taille de l'ecran qui le regarde.</b>
    /// Une manche jouee sous WiderSet donne des images de 420 pixels de large ; relue
    /// sans WiderSet, elle debordait de cinquante pixels de chaque cote, et ces cinquante
    /// pixels passaient sous les bords de l'interface. Le contraire arrivait aussi, en
    /// plus discret : une image de 320 relue en 420 se posait de travers.
    ///
    /// On met donc l'image A L'ECHELLE de l'ecran plutot que de supposer qu'elles
    /// coincident. Jamais AGRANDIE cependant - une capture etiree n'apprend rien de
    /// plus et perd sa nettete - donc au pire elle reste centree avec du noir autour.
    /// </summary>
    public static void DrawFrame(Texture2D frame)
    {
      float width = ScreenWidth;

      // Large a dessein, sans chercher a coller a l'image : ce qui deborde ne se voit
      // pas, alors qu'un fond trop juste laisserait apparaitre le niveau en train de
      // tourner sur les cotes.
      Draw.Rect(-width, -UiHeight, width * 3f, UiHeight * 3f, Color.Black);

      if (frame == null)
      {
        return;
      }

      float scale = Math.Min(width / frame.Width, UiHeight / frame.Height);

      if (scale > 1f)
      {
        scale = 1f;
      }

      float shown = frame.Width * scale;
      float tall = frame.Height * scale;

      var at = new Vector2((width - shown) / 2f, (UiHeight - tall) / 2f);

      Draw.SpriteBatch.Draw(frame, at, null, Color.White, 0f, Vector2.Zero, scale,
          SpriteEffects.None, 0f);
    }

    /// <summary>
    /// Le bandeau : le rappel des touches sur la premiere ligne, l'etat et le compteur
    /// aux deux bouts de la seconde.
    ///
    /// Deux lignes parce que sur une seule, le rappel centre passait par-dessus l'etat
    /// et le compteur.
    ///
    /// Tout est pose dans l'interface, en 320 de large. Le bandeau ne va donc pas d'un
    /// bord a l'autre de l'ecran sous WiderSet - mais il est entier, centre, et lisible,
    /// ce qui vaut mieux qu'un bandeau pleine largeur dont les deux bouts tombent hors
    /// du champ.
    /// </summary>
    public static void DrawHud(string hint, string left, string right, float alpha)
    {
      float top = UiHeight - BarHeight;

      Draw.Rect(0f, top, UiWidth, BarHeight, Color.Black * (0.7f * alpha));

      Draw.OutlineTextCentered(TFGame.Font, hint, new Vector2(UiWidth / 2f, top + 7f),
          Color.Gray * alpha, Color.Black * alpha, 1f);

      Draw.OutlineTextJustify(TFGame.Font, left, new Vector2(6f, top + 19f),
          Color.White * alpha, Color.Black * alpha, new Vector2(0f, 0.5f), 1f);

      Draw.OutlineTextJustify(TFGame.Font, right, new Vector2(UiWidth - 6f, top + 19f),
          Color.Gray * alpha, Color.Black * alpha, new Vector2(1f, 0.5f), 1f);
    }
  }
}
