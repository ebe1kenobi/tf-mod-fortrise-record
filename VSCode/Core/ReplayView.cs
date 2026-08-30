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
    /// La largeur reellement disponible, en pixels, et le decalage pour l'atteindre.
    ///
    /// <b>Le menu ne fait que 320 de large, la CIBLE de rendu peut faire plus.</b> Sous
    /// WiderSet elle fait 420 et la couche d'interface y est centree, si bien qu'un
    /// dessin pose a l'abscisse zero tombe cinquante pixels a l'interieur du bord gauche
    /// de l'ecran. Toute la place est donc bien la, mais elle commence AVANT l'origine
    /// des coordonnees du menu - il faut aller la chercher en negatif.
    ///
    /// La largeur se LIT sur l'ecran plutot que de se deduire d'un mod : rien n'est
    /// demande a WiderSet, et le calcul reste juste quand aucun mod n'elargit le jeu -
    /// l'ecran fait alors 320 et le decalage est nul.
    /// </summary>
    private static void Band(out float left, out float width)
    {
      width = UiWidth;

      try
      {
        Screen screen = Engine.Instance?.Screen;

        if (screen != null && screen.Width > 0)
        {
          width = screen.Width;
        }
      }
      catch
      {
        // L'ecran est indisponible : la bande du menu reste une valeur sure.
      }

      left = (UiWidth - width) / 2f;
    }

    /// <summary>
    /// Le fond noir, et l'image a sa TAILLE REELLE des qu'elle tient.
    ///
    /// <b>Elle etait reduite pour tenir dans 320, et c'etait une reponse a la mauvaise
    /// question.</b> Une manche jouee sous WiderSet donne des images de 420 pixels de
    /// large ; les ramener a 320 les rendait entieres mais floues, alors que l'ecran sur
    /// lequel on les regarde fait justement 420. La place existait, elle n'etait pas
    /// cherchee au bon endroit - voir <see cref="Band"/>.
    ///
    /// La reduction n'a donc plus lieu que lorsqu'elle est INEVITABLE : un enregistrement
    /// large relu sur un ecran etroit - WiderSet retire entre-temps - ne rentre pas, et
    /// une image entiere en plus petit vaut mieux qu'une image grandeur nature dont on ne
    /// voit pas les bords.
    ///
    /// Jamais AGRANDIE en revanche : une capture etiree n'apprend rien de plus et perd sa
    /// nettete. Une image plus petite reste centree avec du noir autour.
    /// </summary>
    public static void DrawFrame(Texture2D frame)
    {
      Band(out float left, out float width);

      // Large a dessein : ce qui deborde ne se voit pas, alors qu'un fond trop juste
      // laisserait apparaitre le menu derriere sur les cotes.
      Draw.Rect(-UiWidth, -UiHeight, UiWidth * 3f, UiHeight * 3f, Color.Black);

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

      var at = new Vector2(left + (width - shown) / 2f, (UiHeight - tall) / 2f);

      Draw.SpriteBatch.Draw(frame, at, null, Color.White, 0f, Vector2.Zero, scale,
          SpriteEffects.None, 0f);

      Report(frame, left, width, scale);
    }

    /// <summary>Les nombres du dernier compte rendu, pour ne pas le repeter.</summary>
    private static string last;

    /// <summary>
    /// Ce que le placement a vraiment trouve, une fois par changement.
    ///
    /// <b>Trois essais ont echoue ici faute de connaitre ces nombres</b>, chacun sur une
    /// theorie differente de qui rognait l'image. La question est pourtant tranchee par
    /// une seule ligne : si l'echelle vaut 1, l'image est a sa taille et ce qu'on ne voit
    /// pas est masque par autre chose ; si elle vaut moins, c'est que la bande mesuree
    /// est trop etroite, et la ligne dit de combien.
    /// </summary>
    private static void Report(Texture2D frame, float left, float width, float scale)
    {
      string line = $"[Replay] image {frame.Width}x{frame.Height}"
          + $" | bande {width:0} a partir de {left:0}"
          + $" | echelle {scale:0.###}"
          + (scale < 1f ? " (REDUITE : l'ecran est plus etroit que l'enregistrement)" : " (taille reelle)");

      if (line == last)
      {
        return;
      }

      last = line;
      Logger.Info(line);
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
