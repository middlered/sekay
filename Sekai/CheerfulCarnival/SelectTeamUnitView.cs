// Sekai.CheerfulCarnival.SelectTeamUnitView
namespace Sekai.CheerfulCarnival;

class SelectTeamUnitView
{
    public SelectTeamUnitView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeStatus(CheerfulCarnivalTeamRecruitStatus status)
    {
        if (x0 == 0) goto B3;
        // cmp w1, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        // cmp w19, #2
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void Refresh(string name, Texture flag, CheerfulCarnivalTeamRecruitStatus status)
    {
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B6;
        // cmp w20, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        // cmp w20, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public void UpdateAlpha(float alpha)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    public void UpdateSelectStatus(bool select)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnSelected()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public RectTransform get_RectTransform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8

    B4:
        return Result();
    }

}
