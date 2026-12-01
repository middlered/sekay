// Sekai.Core.Streaming.StampView
namespace Sekai.Core.Streaming;

class StampView
{
    static StampView()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public StampView()
    {
        TailCall(Sekai.Core.VirtualLive.StampViewBase..ctor);
    }

    protected override void CleanupTween()
    {
        Core.VirtualLive.StampViewBase.CleanupTween(/* … */);
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        TailCall(Unresolved);
    }

    private void InitializePlayAsOtherPlayer(Vector3 stageCenterPosition, float stageRadius, GyroCamera gyroCamera)
    {
        UnresolvedCall();
        Core.Streaming.StampView.IsNecessaryAlphaCorrection(/* … */);
        // cmp w0, #0
        TailJumpIndirect(x2);
    }

    private bool IsNecessaryAlphaCorrection()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s12
        if (ArmCondition.GT) goto B16;
        if ((w22 & (1UL << 0)) == 0) goto B35;
        if (w8 == 0) goto B36;

    B34:
        UnresolvedCall();
        if ((w22 & (1UL << 0)) == 0) goto B37;

    B13:
        if (w8 == 0) goto B21;

    B14:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B38;

    B15:
        goto B17;

    B16:

    B17:
        return Result();

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if ((w22 & (1UL << 0)) != 0) goto B13;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.MI) goto B15;

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        // fcmp s0, s2
        if (ArmCondition.MI) goto B30;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        // fcmp s1, s8
        goto B17;

    B31:
        UnresolvedCall();
    }

    public void PlayAsOtherPlayer(MasterStampModel masterStamp, float stageBaseScale, float stageAmplification, Vector3 stageCenterPosition, float stageRadius, Transform cameraTransform, PlayerView followPlayer, GyroCamera gyroCamera)
    {
        CallIndirect(x9);
        Core.VirtualLive.StampViewBase.PlaySetup(/* … */);
        UnresolvedCall();
        Core.Streaming.StampView.IsNecessaryAlphaCorrection(/* … */);
        // cmp w0, #0
        TailJumpIndirect(x2);
    }

    public void PlayAsOtherPlayer(string assetbundleName, bool shouldAdjustSize, string balloonAssetbundleName, float stageBaseScale, float stageAmplification, Vector3 stageCenterPosition, float stageRadius, Transform cameraTransform, PlayerView followPlayer, GyroCamera gyroCamera)
    {
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        Core.Streaming.StampView.IsNecessaryAlphaCorrection(/* … */);
        // cmp w0, #0
        TailJumpIndirect(x2);
    }

    public void PlayAsOtherPlayerPenlightTalk(int colorID, float stageBaseScale, float stageAmplification, Vector3 stageCenterPosition, float stageRadius, Transform cameraTransform, PlayerView followPlayer, GyroCamera gyroCamera)
    {
        CallIndirect(x9);
        Core.Streaming.StampView.PlaySetupAsPenlightTalk(/* … */);
        UnresolvedCall();
        Core.Streaming.StampView.IsNecessaryAlphaCorrection(/* … */);
        // cmp w0, #0
        TailJumpIndirect(x2);
    }

    public void PlayAsPenlightTalk(int colorID, float stageBaseScale, float stageAmplification)
    {
        CallIndirect(x9);
        Core.Streaming.StampView.PlaySetupAsPenlightTalk(/* … */);
        TailJumpIndirect(x2);
    }

    protected override void PlaySetup(string assetbundleName, bool shouldAdjustSize, string balloonAssetbundleName, float stageBaseScale, float stageAmplification, Transform cameraTransform, PlayerView followPlayer)
    {
        Core.VirtualLive.StampViewBase.PlaySetup(/* … */);
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    protected void PlaySetupAsPenlightTalk(int colorID, float stageBaseScale, float stageAmplification, Transform cameraTransform, PlayerView followPlayer)
    {
        // Generated implementations: 5, 352 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        Core.Live.LiveAssetBundleUtility.GetStampBalloonNameFromCache(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        AssetBundleNames.GetStampBalloonBundleName(/* … */);
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x21 == 0) goto B31;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B14;
        if (x8 != 0) goto B15;
        goto B35;

    B14:
        UnresolvedCall();
        if (x8 == 0) goto B35;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B31;

    B17:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B35;
        if (x0 == 0) goto B31;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);

    B35:
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x0 == 0) goto B31;
        UnityEngine.Transform.set_localScale(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        DG.Tweening.DOTween.To(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnKill<object>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        return;

    B31:
        UnresolvedCall();
    }

    private void SetStampAlpha(float alpha)
    {
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        CallIndirect(x9);

    B8:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (x0 == 0) goto B15;
        TailJumpIndirect(x2);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    protected override void UpdateStamp()
    {
        Core.VirtualLive.StampViewBase.UpdateStamp(/* … */);
        Core.Streaming.StampView.UpdateStampAlpha(/* … */);
        TailCall(Sekai.Core.Streaming.StampView.UpdateZoomScale);
    }

    private void UpdateStampAlpha()
    {
        // Generated implementations: 4, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        Core.Streaming.StampView.IsNecessaryAlphaCorrection(/* … */);
        if (w0 == 0) goto B21;
        if (w8 == 0) goto B21;
        if (x0 == 0) goto B10;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B10:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        goto B19;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        if (x0 == 0) goto B16;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B16:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:

    B19:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();

    B20:
        TailCall(Sekai.Core.Streaming.StampView.SetStampAlpha);
    }

    private void UpdateZoomScale()
    {
        if (x0 == 0) goto B4;
        _ = Core.VirtualLive.GyroCamera.ZoomRate;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localScale;
        if (x19 == 0) goto B5;
        // fcmp s8, s3
        // fcmp s8, #0.0
        TailCall(UnityEngine.Transform.set_localScale);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

}
