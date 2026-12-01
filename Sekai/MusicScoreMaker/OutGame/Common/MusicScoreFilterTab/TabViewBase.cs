// Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab.TabViewBase
namespace Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab;

class TabViewBase
{
    protected TabViewBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplySelected(bool isSelected)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B9;

    B6:
        // cmp w19, #0
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    protected void ApplyTitle(string title)
    {
        if (x0 == 0) goto B3;
        UI.CustomTextMesh.Show(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void RefreshTitleColor(bool isSelected)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        // cmp w20, #0
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
