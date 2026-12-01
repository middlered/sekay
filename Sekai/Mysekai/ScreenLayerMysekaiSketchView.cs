// Sekai.Mysekai.ScreenLayerMysekaiSketchView
namespace Sekai.Mysekai;

class ScreenLayerMysekaiSketchView
{
    public ScreenLayerMysekaiSketchView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeTarget(FixtureController target)
    {
        if (x1 == 0) goto B11;
        _ = Mysekai.FixtureController.FixtureId;
        Mysekai.SketchUtility.IsFixtureCanSketch(/* … */);
        if (x8 == 0) goto B4;
        Mysekai.SketchUtility.HasTargetBluePrint(/* … */);
        if (x0 != 0) goto B12;
        goto B11;

    B4:
        Mysekai.SketchUtility.HasTargetBluePrint(/* … */);
        if (x0 == 0) goto B11;

    B12:
        Mysekai.MysekaiSketchFixtureSelectorIcon.SetFixtureThumbnailIcon(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        // cmp w8, #0
        goto B15;

    B14:

    B15:
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        UI.CustomButton.SetActive(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.DisposeImmediate(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(DG.Tweening.DOTween.Kill);

    B6:
        UnresolvedCall();
    }

    public void HideSketch()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        Mysekai.ActionButton.MysekaiActionInternalButton.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiSketchFixtureSelectorIcon.SetSketchSelectorIconVisible);

    B4:
        UnresolvedCall();
    }

    public void LoadSketchLogoImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B6:
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B8:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B17:
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B22:
        UnresolvedCall();
    }

    public void OpenSketchResultSubWindowDialog(string description, Action callBack)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Scripts.UI.Dialog.PresetSubWindowDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public void ScreenFade(float toAlpha, float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Kill(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(Unresolved);
    }

    public void SetActiveChangeTargetButton(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiSketchFixtureSelectorIcon.SetActiveChangeTargetButton);

    B5:
        UnresolvedCall();
    }

    public void SetActiveScreenButton(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetEnableSketchButton(bool enable)
    {
        if (x0 == 0) goto B3;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetWhiteBluePrintCount(int count)
    {
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B2;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void Setup(Action<UserResource> onClickSketchButton, Action onClickLeftButton, Action onClickRightButton, Action onSketchingTapScreen)
    {
        // Generated implementations: 3, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        Mysekai.ActionButton.MysekaiActionInternalButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B17;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B17;
        Mysekai.MysekaiSketchFixtureSelectorIcon.Setup(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B17;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (w8 == 0) goto B19;
        if (x1 != 0) goto B21;
        goto B13;

    B19:
        UnresolvedCall();
        if (x1 != 0) goto B21;

    B13:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B21:
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B17:
        UnresolvedCall();
    }

    public void ShowSketch()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        Mysekai.ActionButton.MysekaiActionInternalButton.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiSketchFixtureSelectorIcon.SetSketchSelectorIconVisible);

    B4:
        UnresolvedCall();
    }

    public SelectFixtureHeadUpDisplayView get_SelectFixtureHeadUpDisplayView()
    {
        return Result();
    }

}
