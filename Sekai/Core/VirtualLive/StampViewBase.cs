// Sekai.Core.VirtualLive.StampViewBase
namespace Sekai.Core.VirtualLive;

class StampViewBase
{
    protected StampViewBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected void CallEndHandler()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleUtility.UnloadAssetBundle(/* … */);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    protected virtual void CleanupTween()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (x20 != 0) goto B4;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);

    B10:
        return;

    B11:
        return;
    }

    protected void OnEndTween()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.Core.VirtualLive.StampViewBase.CallEndHandler);

    B2:
        UnresolvedCall();
    }

    public void Play(MasterStampModel masterStamp, float stageBaseScale, float stageAmplification)
    {
        CallIndirect(x9);
        if (x20 == 0) goto B5;
        _ = MasterStampModel.IsIllustration;
        if ((w0 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B3:
        _ = MasterStampModel.IsNoCharacterIllustration;

    B4:
        _ = MasterStampModel.AssetBundleName;
        _ = MasterStampModel.BalloonAssetBundleName;
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void Play(string assetbundleName, string balloonAssetbundleName, float stageBaseScale, float stageAmplification)
    {
        CallIndirect(x9);
        CallIndirect(x9);
        TailJumpIndirect(x2);
    }

    protected virtual void PlaySetup(string assetbundleName, bool shouldAdjustSize, string balloonAssetbundleName, float stageBaseScale, float stageAmplification, Transform cameraTransform, PlayerView followPlayer)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetStampBalloonBundleName(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x23 == 0) goto B32;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        AssetBundleNames.GetStampBundleName(/* … */);
        UnresolvedCall();
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x22 == 0) goto B32;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if ((w20 & (1UL << 0)) == 0) goto B17;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        goto B20;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:

    B20:
        if (x21 == 0) goto B32;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        if (x0 == 0) goto B32;
        CallIndirect(x9);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x20 == 0) goto B32;
        UnityEngine.Transform.set_localScale(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        DG.Tweening.DOTween.To(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnKill<object>(/* … */);
        if (x20 == 0) goto B32;
        TailCall(Unresolved);

    B32:
        UnresolvedCall();
    }

    protected void PlaySetup(MasterStampModel masterStamp, float stageBaseScale, float stageAmplification, Transform cameraTransform, PlayerView followPlayer)
    {
        if (x1 == 0) goto B5;
        _ = MasterStampModel.IsIllustration;
        if ((w0 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B3:
        _ = MasterStampModel.IsNoCharacterIllustration;

    B4:
        _ = MasterStampModel.AssetBundleName;
        _ = MasterStampModel.BalloonAssetBundleName;
        TailJumpIndirect(x7);

    B5:
        UnresolvedCall();
    }

    public void Setup()
    {
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void Update()
    {
        TailJumpIndirect(x2);
    }

    protected virtual void UpdateStamp()
    {
        TailCall(Sekai.Core.VirtualLive.StampViewBase.UpdateStampTransform);
    }

    protected void UpdateStampTransform()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B3:
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B29;
        goto B32;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B16:
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.NE) goto B27;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x20 == 0) goto B44;
        UnityEngine.Transform.set_position(/* … */);
        if (w8 != 0) goto B5;
        goto B4;

    B27:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        TailCall(UnityEngine.GameObject.SetActive);

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:

    B32:
        if (x20 == 0) goto B44;
        UnityEngine.Transform.set_forward(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B44;
        _ = UnityEngine.Transform.position;
        if (w8 == 0) goto B42;
        if (w8 == 0) goto B43;

    B37:

    B38:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x20 == 0) goto B44;
        TailCall(UnityEngine.Transform.set_localScale);

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B37;

    B43:
        UnresolvedCall();
        goto B37;

    B44:
        UnresolvedCall();
    }

    public void add_OnEndHandler(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    protected CustomRawImage get_BalloonImage()
    {
        return Result();
    }

    protected CustomRawImage get_StampImage()
    {
        return Result();
    }

    public void remove_OnEndHandler(Action value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B4;

    B3:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B7;

    B4:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B3;
        UnresolvedCall();

    B7:
        return;
    }

    // Generated implementations without a unique parent method: 5.
}
