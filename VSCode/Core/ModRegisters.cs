using FortRise;
using TowerFall;

namespace TFModFortRiseRecord;

/// <summary>
/// <c>FortRise.ModRegisters.MenuState&lt;T&gt;()</c>, retire par FortRise 5.5.0 : le mod ne
/// compilait plus, et l'ancienne dll levait MissingMethodException a l'ouverture des replays.
///
/// Meme contrat qu'avant : l'etat de menu attribue au type T a son inscription, ou
/// PressStart s'il n'est pas (encore) inscrit. 5.5.0 garde chaque inscription dans
/// <see cref="CustomMenuStateRegistry.MenuStateEntries"/>, avec le type et l'etat.
/// </summary>
internal static class ModRegisters
{
  public static MainMenu.MenuState MenuState<T>() where T : CustomMenuState
  {
    foreach (IMenuStateEntry entry in CustomMenuStateRegistry.MenuStateEntries.Values)
    {
      if (entry.Configuration.MenuStateType == typeof(T))
      {
        return entry.MenuState;
      }
    }
    return MainMenu.MenuState.PressStart;
  }
}
