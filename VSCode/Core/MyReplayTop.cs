using System;
using FortRise;
using HarmonyLib;
using Microsoft.Xna.Framework.Graphics;
using Monocle;
using TowerFall;

namespace TFModFortRiseRecord
{
  /// <summary>
  /// Dessine la relecture APRES le menu, et non dedans.
  ///
  /// <b>Le probleme n'etait pas la couche.</b> La relecture etait deja sur la derniere
  /// couche d'un <c>MainMenu</c> - il n'y en a que quatre, -3, -2, -1 et 0, et elles se
  /// dessinent dans cet ordre - et a la profondeur la plus avancee de cette couche.
  /// Rien de plus haut n'existait a lui donner.
  ///
  /// <b>Ce qui la recouvrait se dessine HORS des couches</b>, dans le rendu du menu
  /// lui-meme, apres que la scene a fini le sien. Aucune profondeur, aucune couche
  /// n'atteint cela : la seule facon de passer devant est de se placer apres, ce que
  /// fait un postfixe sur <c>MainMenu.Render</c>.
  ///
  /// <b>Il faut alors ouvrir son propre lot de dessin</b>, comme FortRise le fait pour
  /// son message de mise a jour : hors d'une couche, plus personne n'a commence de
  /// <c>SpriteBatch</c>, et dessiner sans en ouvrir un ne produit rien - ou leve.
  /// </summary>
  public class MyReplayTop : IHookable
  {
    public static void Load(IHarmony harmony)
    {
      harmony.Patch(
          AccessTools.DeclaredMethod(typeof(MainMenu), nameof(MainMenu.Render)),
          postfix: new HarmonyMethod(typeof(MyReplayTop), nameof(Render_patch)));
    }

    public static void Render_patch()
    {
      try
      {
        UIReplayPlayer player = UIReplayPlayer.Watching;

        if (player == null)
        {
          return;
        }

        ReplayReader reader = player.Reader;

        if (reader == null)
        {
          return;
        }

        Draw.SpriteBatch.Begin(
            SpriteSortMode.Deferred,
            BlendState.AlphaBlend,
            SamplerState.PointClamp,
            DepthStencilState.None,
            RasterizerState.CullNone);

        ReplayView.DrawFrame(reader.Frame);

        // Le bandeau s'efface tout seul quand on regarde : il ne sert qu'au moment ou
        // l'on touche a quelque chose.
        float alpha = player.HudAlpha;

        if (alpha > 0f)
        {
          string left = player.Finished
              ? "END"
              : (player.Paused ? "PAUSED " : "") + player.SpeedLabel;

          ReplayView.DrawHud(player.Hint, left,
              (reader.FrameIndex + 1) + " / " + reader.Count, alpha);
        }

        Draw.SpriteBatch.End();
      }
      catch (Exception e)
      {
        Logger.Error("MyReplayTop.Render: " + e.Message);
      }
    }
  }
}
