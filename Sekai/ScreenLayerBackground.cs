// Sekai.ScreenLayerBackground
namespace Sekai;

class ScreenLayerBackground
{
    public ScreenLayerBackground()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void ChangeBackground(ScreenLayerBackground.BackgroundType type, Action<CrossFader.FinishedStatus> onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w19
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B6;
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
        ScreenLayerBackground.TryShowBackground(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerBackground.LoadBackground);

    B9:
        UnresolvedCall();
    }

    public void ChangeBackground(string bundleName, string fileName, Action<CrossFader.FinishedStatus> onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerBackground.TryShowBackground(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.AssetManager.LoadAssetBundleAndDownload);

    B9:
        UnresolvedCall();
    }

    public ScreenLayerBackground.BackgroundType GetCurrentBackgroundType()
    {
        return Result();
    }

    public void HideBackground(Action<CrossFader.FinishedStatus> onFinished)
    {
        // cmp w8, #3
        if (ArmCondition.LE) goto B18;
        // cmp w8, #5
        if (ArmCondition.GT) goto B30;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #5
        if (ArmCondition.NE) goto B12;
        if (x0 != 0) goto B15;
        goto B16;

    B18:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #3
        if (ArmCondition.NE) goto B12;
        if (x0 != 0) goto B15;
        goto B16;

    B30:
        // cmp w8, #6
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #7
        if (ArmCondition.NE) goto B12;
        if (x0 != 0) goto B15;
        goto B16;

    B10:
        if (x0 != 0) goto B15;
        goto B16;

    B12:
        if (x0 == 0) goto B16;
        TailCall(Sekai.CrossFader.Hide);

    B24:
        if (x0 != 0) goto B15;

    B16:
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B16;

    B15:
        TailCall(Sekai.CommonBackground.Hide);

    B31:
        if (x0 != 0) goto B15;
        goto B16;
    }

    private void HideBackgroundAll()
    {
        if (x0 == 0) goto B8;
        CommonBackground.Hide(/* … */);
        if (x0 == 0) goto B8;
        CommonBackground.Hide(/* … */);
        if (x0 == 0) goto B8;
        CommonBackground.Hide(/* … */);
        if (x0 == 0) goto B8;
        CommonBackground.Hide(/* … */);
        if (x0 == 0) goto B8;
        CommonBackground.Hide(/* … */);
        if (x0 == 0) goto B8;
        CommonBackground.Hide(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.CommonBackground.Hide);

    B8:
        UnresolvedCall();
    }

    public void HideCommonParticle()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void HideFrontParticle()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void LoadBackground(ScreenLayerBackground.BackgroundType type, Action<AssetManager.BundleElement> onFinishLoadAssetBundle)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        System.String.Concat(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.LoadAssetBundleAndDownload(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void LoadBackground(string bundleName, string fileName, Action<AssetManager.BundleElement> onFinishLoadAssetBundle)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetManager.LoadAssetBundleAndDownload);

    B4:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        ScreenLayer.ScreenBootDone(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.CrossFader.Initialize);

    B10:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.SetSiblingIndex);

    B2:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void SetActiveCommonParticle(bool active)
    {
        // cmp w1, #0
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    private void SetActiveFrontParticle(bool active)
    {
        // cmp w1, #0
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    public void ShowBackground(Action<CrossFader.FinishedStatus> onFinished)
    {
        ScreenLayerBackground.TryShowBackground(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        if (x0 == 0) goto B4;
        CrossFader.Show(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B4:
        UnresolvedCall();
    }

    public void ShowBackground(ScreenLayerBackground.BackgroundType type, Action<CrossFader.FinishedStatus> onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerBackground.TryShowBackground(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.ScreenLayerBackground.LoadBackground);

    B6:
        UnresolvedCall();
    }

    public void ShowBackground(string bundleName, string fileName, Action<CrossFader.FinishedStatus> onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerBackground.HideBackgroundAll(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.AssetManager.LoadAssetBundleAndDownload);

    B7:
        UnresolvedCall();
    }

    public void ShowBackgroundSync(string bundleName, string fileName, Action<CrossFader.FinishedStatus> onFinished, ScreenLayerBackground.BackgroundType backgroundType = (ScreenLayerBackground.BackgroundType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerBackground.TryShowBackground(/* … */);
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B7:
        if (x19 == 0) goto B12;
        goto B11;

    B9:
        if (x19 == 0) goto B12;

    B11:
        CallIndirect(x8);

    B12:
        return;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B14:
        if (x0 == 0) goto B16;
        TailCall(Sekai.CrossFader.Show);

    B16:
        UnresolvedCall();
    }

    public void ShowCommonParticle()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void ShowFrontParticle()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private bool TryShowBackground(ScreenLayerBackground.BackgroundType type, Action<CrossFader.FinishedStatus> onFinished)
    {
        ScreenLayerBackground.HideBackgroundAll(/* … */);
        // cmp w21, #3
        if (ArmCondition.LE) goto B24;
        // cmp w21, #5
        if (ArmCondition.GT) goto B29;
        // cmp w21, #4
        if (ArmCondition.EQ) goto B31;
        // cmp w21, #5
        if (ArmCondition.NE) goto B4;
        if (x0 != 0) goto B14;
        goto B19;

    B24:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B7;
        // cmp w21, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w21, #3
        if (ArmCondition.NE) goto B4;
        if (x0 != 0) goto B14;
        goto B19;

    B29:
        // cmp w21, #6
        if (ArmCondition.EQ) goto B9;
        // cmp w21, #7
        if (ArmCondition.NE) goto B4;
        if (x0 != 0) goto B14;
        goto B19;

    B7:
        if (x0 != 0) goto B14;
        goto B19;

    B4:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        return Result();

    B31:
        if (x0 == 0) goto B19;

    B14:
        goto B17;

    B9:
        if (x0 != 0) goto B16;
        goto B19;

    B15:
        if (x0 == 0) goto B19;

    B16:

    B17:
        CommonBackground.Show(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B19;
        CrossFader.Hide(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 6.
}
