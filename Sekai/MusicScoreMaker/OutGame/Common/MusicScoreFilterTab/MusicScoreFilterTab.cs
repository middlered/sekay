// Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab.MusicScoreFilterTab
namespace Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab;

class MusicScoreFilterTab
{
    public MusicScoreFilterTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.UI.GenericTabItem<object>..ctor);
    }

    public override void ApplySelected()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UI.GenericTabItem<object>.ApplySelected(/* … */);
        if (x8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B9;
        goto B7;

    B6:

    B7:
        _ = UI.GenericTabItem<object>.IsSelected;
        if (x20 == 0) goto B10;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreFilterTab.TabViewBase.ApplySelected);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    protected override void RefreshInternal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x8 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        if (w8 != 0) goto B22;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        _ = UI.GenericTabItem<object>.IsSelected;
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B23;
        UI.CustomTextMesh.Show(/* … */);
        if (x0 == 0) goto B23;
        UI.CustomTextMesh.SetText(/* … */);
        MusicScoreMaker.OutGame.Common.MusicScoreFilterTab.TabViewBase.ApplySelected(/* … */);
        if (x0 != 0) goto B20;
        goto B23;

    B15:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        _ = UI.GenericTabItem<object>.IsSelected;
        if (x20 == 0) goto B23;
        MusicScoreMaker.OutGame.Common.MusicScoreFilterTab.MusicDifficultyTabView.Refresh(/* … */);
        if (x0 == 0) goto B23;

    B20:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.GameObject.SetActive);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

}
