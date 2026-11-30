// Sekai.DifficultySelectButtonBase
namespace Sekai;

class DifficultySelectButtonBase
{
    protected DifficultySelectButtonBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Disable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        UnresolvedCall();
    }

    public void OnClickDifficulty()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void SetSelected(bool isSelected)
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        TailCall(Sekai.DifficultySelectButtonBase.SetupView);

    B3:
        UnresolvedCall();
    }

    public void Setup(MasterMusicDifficultyModel masterMusicDifficultyModel, Action<MusicDifficulty, bool> onClickMethod)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B11;
        _ = MasterMusicDifficultyModel.PlayLevel;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicUtility.GetDifficultyString(/* … */);
        if (x22 == 0) goto B12;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        DifficultySelectButtonBase.SetupView(/* … */);
        return;

    B11:
        TailJumpIndirect(x5);

    B12:
        UnresolvedCall();
    }

    public virtual void SetupEmpty(bool isSelected, Action<MusicDifficulty, bool> onClickMethod, bool isSelectable = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        UnresolvedCall();
        if (w19 == 0) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:

    B9:
        if (x21 == 0) goto B18;
        CallIndirect(x9);
        if (w19 == 0) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        ColorUtility.GetDifficultyColor(/* … */);
        goto B15;

    B14:

    B15:
        if (x21 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        // cmp w19, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B18:
        UnresolvedCall();
    }

    private void SetupView(bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        // cmp w19, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B6;
        _ = MasterMusicDifficultyModel.ExistsDifficulty;
        if (x21 != 0) goto B7;
        goto B20;

    B6:
        if (x21 == 0) goto B20;

    B7:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w19 == 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        if (x21 == 0) goto B20;
        CallIndirect(x9);
        if (w19 == 0) goto B16;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        ColorUtility.GetDifficultyColor(/* … */);
        goto B17;

    B16:

    B17:
        if (x21 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        TailJumpIndirect(x3);

    B20:
        UnresolvedCall();
    }

    private void ShowsSelectedView(bool shows)
    {
        if (x0 == 0) goto B2;
        // cmp w1, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public MusicDifficulty get_Difficulty()
    {
        return Result();
    }

    private bool get_ExistsDifficulty()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MasterMusicDifficultyModel.get_ExistsDifficulty);

    B2:
        return Result();
    }

}
