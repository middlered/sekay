// Sekai.Multiplay.VirtualLiveLobbyStamp
namespace Sekai.Multiplay;

class VirtualLiveLobbyStamp
{
    public VirtualLiveLobbyStamp()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;
        TailCall(UnityEngine.Object.Destroy);

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    private void OnLoadStamp(AssetManager.BundleElement element, bool isA)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    private void OnLoadStampBalloon(AssetManager.BundleElement element)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TweenBase.SetCallback(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B7:
        UnresolvedCall();
    }

    private void SetToFollowPosition()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.Camera.ScreenToWorldPoint(/* … */);
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_position);

    B5:
        UnresolvedCall();
    }

    public void Setup(Transform followTarget, string userId, int stampId, Camera lobbyCamera, Camera uiCamera)
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B30;
        UnresolvedCall();
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B42;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B31;
        CallIndirect(x9);

    B31:
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        TailCall(UnityEngine.Object.Destroy);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B30;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B19:
        Multiplay.VirtualLiveLobbyStamp.SetToFollowPosition(/* … */);
        UnresolvedCall();
        CallConstructor<MasterStampModel>(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleNames.GetStampBalloonBundleName(/* … */);
        if (x22 == 0) goto B30;
        _ = MasterStampModel.BalloonAssetBundleName;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B30;
        UI.UITextureLoader.Load(/* … */);
        _ = MasterStampModel.IsIllustration;
        if ((w0 & (1UL << 0)) == 0) goto B25;
        goto B38;

    B25:
        _ = MasterStampModel.IsNoCharacterIllustration;

    B38:
        _ = MasterStampModel.AssetBundleName;
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        AssetBundleNames.GetStampBundleName(/* … */);
        _ = MasterStampModel.AssetBundleName;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B30;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B30:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B16;
        CallIndirect(x9);

    B16:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B18;
        TailCall(UnityEngine.Object.Destroy);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B12:
        Multiplay.VirtualLiveLobbyStamp.SetToFollowPosition(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B15;

    B14:
        return;

    B18:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B15:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);
    }

    public Action<VirtualLiveLobbyStamp> get_OnFinished()
    {
        return Result();
    }

    public string get_UserId()
    {
        return Result();
    }

    public void set_OnFinished(Action<VirtualLiveLobbyStamp> value)
    {
        TailCall(Unresolved);
    }

    public void set_UserId(string value)
    {
        TailCall(Unresolved);
    }

}
