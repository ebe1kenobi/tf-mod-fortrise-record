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
    /// Le fond noir, et l'image RAMENEE dans la zone sure.
    ///
    /// <b>La zone sure fait 320 sur 240, et pas la largeur de l'ecran.</b> C'est la
    /// correction, apres deux essais rates. Les bandes qui rognaient l'image de chaque
    /// cote ne sont pas dessinees par le menu - on a essaye de passer devant en
    /// dessinant apres son rendu, et cela n'a fait que deborder des deux cotes. Elles
    /// sont a l'EXTERIEUR de la cible de rendu : rien de ce qu'on dessine ne peut y
    /// aller, et la seule reponse est de ne pas y aller.
    ///
    /// Une manche jouee sous WiderSet donne des images de 420 pixels de large. Elles
    /// sont donc reduites pour tenir dans 320 - un peu plus petites qu'elles ne
    /// pourraient l'etre sur un ecran large, mais ENTIERES, ce qui vaut mieux qu'une
    /// image grandeur nature dont on ne voit pas les bords.
    ///
    /// Jamais AGRANDIE en revanche : une capture etiree n'apprend rien de plus et perd
    /// sa nettete. Une image plus petite reste centree avec du noir autour.
    /// </summary>
    public static void DrawFrame(Texture2D frame)
    {
      // Large a dessein : ce qui deborde ne se voit pas, alors qu'un fond trop juste
      // laisserait apparaitre le menu derriere sur les cotes.
      Draw.Rect(-UiWidth, -UiHeight, UiWidth * 3f, UiHeight * 3f, Color.Black);

      if (frame == null)
      {
        return;
      }

      float scale = Math.Min(UiWidth / frame.Width, UiHeight / frame.Height);

      if (scale > 1f)
      {
        scale = 1f;
      }

      float shown = frame.Width * scale;
      float tall = frame.Height * scale;

      var at = new Vector2((UiWidth - shown) / 2f, (UiHeight - tall) / 2f);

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
