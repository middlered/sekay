// Sekai.MultiMusicSelectDifficultySelectButton
namespace Sekai;

class MultiMusicSelectDifficultySelectButton
{
    public MultiMusicSelectDifficultySelectButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Disable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B8;

    B6:
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    public void SetDifficulty(MusicDifficulty currentDifficulty, MusicDifficulty[] allowedDifficulties)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B4;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        goto B5;

    B4:

    B5:
        // cmp w8, w20
        MultiMusicSelectDifficultySelectButton.SetupView(/* … */);
        return;
    }

    public void Setup(Action<MusicDifficulty> onClickMethod, MusicDifficulty currentDifficulty, MusicDifficulty[] allowedDifficulties)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicUtility.GetDifficultyString(/* … */);
        if (x23 == 0) goto B9;
        CallIndirect(x9);
        UnresolvedCall();
        if (x21 == 0) goto B7;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        goto B8;

    B7:

    B8:
        // cmp w8, w20
        MultiMusicSelectDifficultySelectButton.SetupView(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void SetupView(bool isSelected, bool disabled = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        // cmp w21, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w21 == 0) goto B20;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:

    B20:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B16;
        TailCall(Sekai.MultiMusicSelectDifficultySelectButton.Disable);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void ShowsSelectedView(bool shows)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

}
