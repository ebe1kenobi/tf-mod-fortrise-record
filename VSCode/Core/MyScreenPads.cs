using System;
using FortRise;
using HarmonyLib;
using Monocle;

namespace TFModFortRiseRecord
{
  /// <summary>
  /// Les panneaux ornementaux, retires le temps d'un replay.
  ///
  /// <b>Ce sont les deux bandes de bois sur les cotes de la fenetre</b>, dessinees par
  /// <c>Screen.PadRender</c> APRES le rendu du jeu et directement dans la fenetre. Elles
  /// occupent le vide laisse quand la fenetre est plus large que le jeu, et leur position
  /// le dit sans ambiguite : <c>leftPadDrawRect.X = DrawRect.X - largeur</c>, soit
  /// exactement a gauche de la zone de dessin, jamais dessus.
  ///
  /// <b>Elles ne rognent donc rien, et c'est utile de le savoir</b> : si un bord d'image
  /// manque encore une fois celles-ci retirees, la cause est ailleurs - la ligne de
  /// compte rendu de <see cref="ReplayView"/> dit alors laquelle. Les retirer reste
  /// legitime pour autant : un replay est une image a regarder, et l'encadrer de bois
  /// verni n'y aide pas.
  ///
  /// <b>Un prefixe qui ANNULE, et rien d'autre.</b> On ne redessine pas les panneaux
  /// nous-memes, on ne touche ni a leur rectangle ni a <c>PadOffset</c> : l'ecran suivant
  /// les retrouve intacts parce qu'on ne leur a rien fait.
  /// </summary>
  public class MyScreenPads : IHookable
  {
    /// <summary>
    /// Vrai tant qu'un replay occupe l'ecran.
    ///
    /// Pose et retire par l'ecran de lecture lui-meme : c'est lui qui sait quand il
    /// commence et quand il finit, et le deduire d'ailleurs - de l'etat du menu, du
    /// nombre d'entites - serait une devinette qui se tromperait le jour ou l'on
    /// ajouterait un autre chemin vers la lecture.
    /// </summary>
    public static bool Hiding;

    public static void Load(IHarmony harmony)
    {
      var pad = AccessTools.DeclaredMethod(typeof(Screen), nameof(Screen.PadRender));

      if (pad == null)
      {
        Logger.Error("[Replay] Screen.PadRender introuvable : panneaux non masques");
        return;
      }

      harmony.Patch(pad, prefix: new HarmonyMethod(typeof(MyScreenPads), nameof(Pad_prefix)));
    }

    /// <summary>Faux saute l'original : les panneaux ne sont pas dessines.</summary>
    private static bool Pad_prefix()
    {
      try
      {
        return !Hiding;
      }
      catch (Exception e)
      {
        Logger.Error("MyScreenPads.Pad_prefix: " + e.Message);
        return true;
      }
    }
  }
}
