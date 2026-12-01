// Sekai.Mysekai.MysekaiStamp
namespace Sekai.Mysekai;

class MysekaiStamp
{
    public MysekaiStamp()
    {
        TailCall(Sekai.Multiplay.VirtualLiveLobbyHUD..ctor);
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
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x0 != 0) goto B4;
        goto B6;

    B3:
        if (x0 == 0) goto B6;

    B4:
        _ = UnityEngine.Transform.position;
        // cmp w8, #0
        _ = UnityEngine.Component.transform;
        Multiplay.VirtualLiveLobbyHUD.LobbyToUIPosition(/* … */);
        if (x20 == 0) goto B6;
        TailCall(UnityEngine.Transform.set_position);

    B6:
        UnresolvedCall();
    }

    public void Setup(Transform normalfollowTarget, Transform useTimelineFixtureFollowTarget, string userId, int stampId, Camera lobbyCamera, Camera uiCamera, bool useTimelineFixture)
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
        if (x20 == 0) goto B34;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B7:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B38;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B35;
        CallIndirect(x9);

    B35:
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        TailCall(UnityEngine.Object.Destroy);

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Multiplay.VirtualLiveLobbyHUD.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x0 == 0) goto B34;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B23:
        Mysekai.MysekaiStamp.SetToFollowPosition(/* … */);
        UnresolvedCall();
        CallConstructor<MasterStampModel>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        AssetBundleNames.GetStampBalloonBundleName(/* … */);
        if (x22 == 0) goto B34;
        _ = MasterStampModel.BalloonAssetBundleName;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B34;
        UI.UITextureLoader.Load(/* … */);
        _ = MasterStampModel.IsIllustration;
        if ((w0 & (1UL << 0)) == 0) goto B29;
        goto B42;

    B29:
        _ = MasterStampModel.IsNoCharacterIllustration;

    B42:
        _ = MasterStampModel.AssetBundleName;
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        AssetBundleNames.GetStampBundleName(/* … */);
        _ = MasterStampModel.AssetBundleName;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B34;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B34:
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
        Mysekai.MysekaiStamp.SetToFollowPosition(/* … */);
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

    public Action<MysekaiStamp> get_OnFinished()
    {
        return Result();
    }

    public string get_UserId()
    {
        return Result();
    }

    public void set_OnFinished(Action<MysekaiStamp> value)
    {
        TailCall(Unresolved);
    }

    public void set_UserId(string value)
    {
        TailCall(Unresolved);
    }

}
