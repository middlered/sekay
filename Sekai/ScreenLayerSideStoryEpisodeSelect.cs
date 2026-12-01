// Sekai.ScreenLayerSideStoryEpisodeSelect
namespace Sekai;

class ScreenLayerSideStoryEpisodeSelect
{
    public ScreenLayerSideStoryEpisodeSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void FadeInScreen()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);

    B7:
        UnresolvedCall();
    }

    private void FadeOutScreen()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B7:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArgBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        if (x1 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B24;

    B5:
        if (w8 == 0) goto B7;
        TailCall(Sekai.ScreenLayer.OnBoot);

    B7:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B9:
        if (w8 == 0) goto B18;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        TailCall(Sekai.DialogUtility.ShowToTitleDialog);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B24:
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.OnBoot);
    }

    private void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.SideStoryEpisodeSelectFilterDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnCloseFilterDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        SideStoryEpisodeSelectFilterDialog.GetFilteredData(/* … */);
        if (x0 == 0) goto B10;
        SideStoryEpisodeSelectListView.ViewData.SetFilteredData(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.SideStoryEpisodeSelectListView.Refresh);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnFinishedSideStory()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        ScreenLayerSideStoryEpisodeSelect.FadeInScreen(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B11:
        UnresolvedCall();
        ScreenLayerSideStoryEpisodeSelect.FadeInScreen(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ActiveArea(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.ShowBackground(/* … */);
        TailCall(Sekai.HeaderUtility.ShowHeader);

    B8:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        SideStoryEpisodeSelectContentView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<SideStoryEpisodeSelectListView.ViewData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailCall(Sekai.SideStoryEpisodeSelectListView.Setup);

    B6:
        UnresolvedCall();
    }

}
