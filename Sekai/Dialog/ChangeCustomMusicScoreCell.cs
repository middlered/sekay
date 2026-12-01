// Sekai.Dialog.ChangeCustomMusicScoreCell
namespace Sekai.Dialog;

class ChangeCustomMusicScoreCell
{
    public ChangeCustomMusicScoreCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void SetSelected(bool isSelected)
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Selectable.set_interactable);

    B3:
        UnresolvedCall();
    }

    public void Setup(ChangeCustomMusicScoreCell.ViewData viewData)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x21 == 0) goto B15;
        // cmp x22, x8
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B15;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B15;
        UIPartsMusicDifficultyClearStatus.Setup(/* … */);
        if (x0 == 0) goto B15;
        UIPartsMusicDifficultyPlayLevel.Setup(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B15:
        UnresolvedCall();
    }

    public Action<ChangeCustomMusicScoreCell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<ChangeCustomMusicScoreCell> value)
    {
        TailCall(Unresolved);
    }

}
