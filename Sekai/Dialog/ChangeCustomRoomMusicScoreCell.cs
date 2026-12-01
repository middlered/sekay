// Sekai.Dialog.ChangeCustomRoomMusicScoreCell
namespace Sekai.Dialog;

class ChangeCustomRoomMusicScoreCell
{
    public ChangeCustomRoomMusicScoreCell()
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

    public void Setup(ChangeCustomRoomMusicScoreCell.ViewData viewData)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x21 == 0) goto B18;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B18;
        UIPartsMusicDifficultyClearStatus.Setup(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        UIPartsMusicDifficultyPlayLevel.Setup(/* … */);

    B16:
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B18:
        UnresolvedCall();
    }

    public Action<ChangeCustomRoomMusicScoreCell> get_OnClick()
    {
        return Result();
    }

    public void set_OnClick(Action<ChangeCustomRoomMusicScoreCell> value)
    {
        TailCall(Unresolved);
    }

}
