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
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B16:
        if (x0 == 0) goto B9;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B23:
        return;

    B9:
        UnresolvedCall();
    }

    public void DisableChangeMusicScoreBalloonButton()
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnClickChangeMusicScoreBalloon()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void OnClickDifficulty()
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void SetSelected(bool isSelected)
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        TailCall(Sekai.DifficultySelectButtonBase.SetupView);

    B3:
        UnresolvedCall();
    }

    public void Setup(DifficultySelectButtonBase.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x9 != 0) goto B16;
        if ((w9 & (1UL << 0)) == 0) goto B67;

    B16:
        if (x0 == 0) goto B51;
        TMPro.TMP_Text.set_enableWordWrapping(/* … */);
        if (x8 == 0) goto B51;
        // cmp w9, #6
        if (x9 == 0) goto B58;
        goto B60;

    B20:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B22:
        if (w8 == 0) goto B47;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B5:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        CP.LogUtility.LogError(/* … */);
        return;

    B58:
        if (x0 == 0) goto B60;
        _ = MasterMusicDifficultyModel.PlayLevel;
        if (x8 == 0) goto B51;

    B60:
        if (x9 == 0) goto B63;
        if (x8 != 0) goto B68;
        goto B51;

    B63:
        if (x8 == 0) goto B27;
        if (x8 != 0) goto B68;
        goto B51;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B24;

    B67:
        TailJumpIndirect(x5);

    B27:
        if (x8 == 0) goto B51;

    B68:
        if (w9 != 0) goto B69;
        UnresolvedCall();

    B69:
        MusicUtility.FormatPlayLevelWithPlusFontSize(/* … */);
        if (x21 == 0) goto B51;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B51;
        MusicUtility.GetDifficultyString(/* … */);
        if (x21 == 0) goto B51;
        CallIndirect(x9);
        if (x8 == 0) goto B51;
        MusicUtility.GetDifficultyString(/* … */);
        if (x21 == 0) goto B51;
        CallIndirect(x9);
        if (x8 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B51;
        UnityEngine.Behaviour.set_enabled(/* … */);
        DifficultySelectButtonBase.SetSelected(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        ColorUtility.GetDifficultyColor(/* … */);
        if (x20 == 0) goto B51;
        CallIndirect(x9);
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        // cmp x8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        // cmp x8, #0
        TailCall(Sekai.UI.CustomTextMesh.SetActive);

    B51:
        UnresolvedCall();
    }

    public virtual void SetupEmpty(bool isSelected, Action<MusicDifficulty, bool> onClickMethod, bool isSelectable = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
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
        if (w19 == 0) goto B21;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:

    B21:
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (w19 == 0) goto B14;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        ColorUtility.GetDifficultyColor(/* … */);
        goto B15;

    B14:

    B15:
        if (x21 == 0) goto B18;
        CallIndirect(x9);
        if (w19 == 0) goto B31;
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        ColorUtility.GetDifficultyColor(/* … */);
        goto B32;

    B31:

    B32:
        if (x21 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.SetActive(/* … */);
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
        // cmp w20, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w20 == 0) goto B23;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:

    B23:
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (w20 == 0) goto B34;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        ColorUtility.GetDifficultyColor(/* … */);
        goto B35;

    B34:

    B35:
        if (x21 == 0) goto B20;
        CallIndirect(x9);
        if (w20 == 0) goto B40;
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        ColorUtility.GetDifficultyColor(/* … */);
        goto B41;

    B40:

    B41:
        if (x21 == 0) goto B20;
        CallIndirect(x9);
        if (w20 == 0) goto B16;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        ColorUtility.GetDifficultyColor(/* … */);
        goto B17;

    B16:

    B17:
        if (x21 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B20;
        // cmp w8, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w20 == 0) goto B54;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (w20 == 0) goto B56;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UI.CustomButton.SetActive(/* … */);
        goto B61;

    B53:
        return;

    B54:
        if (x0 == 0) goto B20;
        UnityEngine.UI.Selectable.set_interactable(/* … */);

    B56:
        if (x0 == 0) goto B20;
        UI.CustomButton.SetActive(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B59;
        goto B61;

    B59:
        if (x8 == 0) goto B20;

    B61:
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.GameObject.SetActive);

    B20:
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

    public MusicDifficulty get_Difficulty()
    {
        return Result();
    }

}
