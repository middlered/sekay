// Sekai.Mysekai.NormalCameraState
namespace Sekai.Mysekai;

class NormalCameraState
{
    public NormalCameraState(FieldCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
        _ = ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private bool CanSwitchToFpsMode(PlayerAvatarPresenter player, float value)
    {
        if (x1 == 0) goto B8;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0x1c
        if (ArmCondition.EQ) goto B7;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #7
        if (ArmCondition.EQ) goto B7;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B7;
        // fcmp s8, #0.0
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void FadeInPlayerIfNeeded()
    {
        // Generated implementations: 2, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B10;
        Mysekai.NormalCameraState.GetFollowPlayer(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.PlayerAvatarPresenter.SetDitherValue(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        DG.Tweening.DOTween.To(/* … */);
        TailCall(Unresolved);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private PlayerAvatarPresenter GetFollowPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        // cmp w0, #0
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private GameObject GetFollowTarget()
    {
        Mysekai.NormalCameraState.GetFollowPlayer(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Component.get_gameObject);

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    private Vector2 GetInterpolatedTrackingRange(float minAtMinZoom, float minAtMaxZoom, float maxAtMinZoom, float maxAtMaxZoom, float t)
    {
        // fcmp s4, s5
        // fcmp s4, #0.0
        return Result();
    }

    private bool IsInheritCameraSetting()
    {
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.HI) goto B4;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B7;
        // cmp w8, #5
        return Result();

    B4:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w8, #0x11
        return Result();

    B7:
        UnresolvedCall();
    }

    public override void OnDrag(Vector2 pos, Vector2 delta)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        if (x8 == 0) goto B8;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        // fcmp s12, s10
        // fcmp s0, s3
        // fcmp s0, s2
        // fcmp s1, s2
        if (ArmCondition.EQ) goto B7;
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (x8 == 0) goto B8;

    B10:
        // fcmp s0, #0.0
        // fcmp s0, s1

    B1:
        return;

    B7:
        if (x8 != 0) goto B10;

    B8:
        UnresolvedCall();
    }

    public override void OnDuoDrag(Vector2 pos, Vector2 delta)
    {
        return;
    }

    public void OnEnter()
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<Mysekai.NormalCameraState.<>c__DisplayClass13_0>(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        if (x9 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.HI) goto B18;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B28;
        // cmp w8, #4
        if (ArmCondition.HI) goto B31;

    B10:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B28;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        if (x9 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Mysekai.FieldCameraStateBase.DoTweenCameraSetting(/* … */);
        goto B26;

    B18:
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        // cmp w8, #0x11
        if (ArmCondition.NE) goto B10;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        Mysekai.NormalCameraState.SetupTutorialCameraSettingIfNeeded(/* … */);
        goto B26;

    B35:
        Mysekai.NormalCameraState.TransferCameraSettings(/* … */);

    B26:
        Mysekai.NormalCameraState.FadeInPlayerIfNeeded(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        return;

    B28:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B16;

    B7:
        if (x0 == 0) goto B9;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B9:
        Mysekai.NormalCameraState.GetFollowPlayer(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.PlayerAvatarPresenter.SetDitherValue(/* … */);

    B11:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B16;
        Mysekai.Site.SiteManager.GetCurrentSiteId(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public override void OnPinch(float distance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        Mysekai.NormalCameraState.GetFollowPlayer(/* … */);
        if (x0 == 0) goto B29;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #0x1c
        if (ArmCondition.EQ) goto B12;
        _ = Mysekai.PlayerAvatarPresenter.CurrentState;
        // cmp w0, #7
        if (ArmCondition.NE) goto B7;

    B12:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        // fcmp s1, s0
        // fcmp s1, s2
        if (x9 == 0) goto B29;
        // fcmp s2, s0
        if (ArmCondition.EQ) goto B17;
        // fcmp s0, s1
        // fcmp s0, #0.0
        goto B18;

    B17:

    B18:
        UnresolvedCall();
        if (x0 == 0) goto B29;
        // fcmp s9, #0.0
        if (w9 == 0) goto B30;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B30;
        if (x8 == 0) goto B29;
        // cmp w9, #2
        if (ArmCondition.LS) goto B30;
        if (ArmCondition.LT) goto B26;

    B25:
        // fcmp s1, s0
        if (ArmCondition.NE) goto B25;

    B26:
        if (x9 == 0) goto B29;
        if (x9 == 0) goto B29;
        // fcmp s1, s2
        // fcmp s1, s0

    B3:
        return;

    B7:
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B12;
        // fcmp s8, #0.0
        if (ArmCondition.PL) goto B12;
        TailCall(Sekai.Mysekai.FieldCamera.ChangeState);

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.NormalCameraState.GetFollowPlayer(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B34;
        DG.Tweening.TweenExtensions.IsPlaying(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;

    B32:
        if (x8 != 0) goto B10;
        goto B29;

    B34:
        _ = UnityEngine.Time.deltaTime;
        if (x8 == 0) goto B29;

    B10:
        if (x21 == 0) goto B29;
        if (x20 == 0) goto B29;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        // fcmp s8, s3
        // fcmp s8, #0.0

    B15:
        if (x0 == 0) goto B29;
        if (x8 == 0) goto B29;
        // fcmp s2, s3
        if (ArmCondition.EQ) goto B19;
        // fcmp s1, s2
        // fcmp s1, #0.0

    B19:
        // fcmp s1, #0.0
        // fcmp s3, s2
        // fcmp s3, s1
        // fcmp s5, s0
        // fcmp s5, s4
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        Mysekai.FieldCameraStateBase.UpdateHouseDither(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B29;
        Mysekai.Site.SiteManager.IsInHarvestSite(/* … */);
        if (w0 == 0) goto B24;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        Mysekai.FieldCameraStateBase.UpdateCameraCollision(/* … */);

    B24:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B29;
        if (x0 == 0) goto B29;
        TailCall(UnityEngine.Transform.LookAt);

    B29:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x10 == 0) goto B7;
        if (x9 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenCameraSetting);

    B7:
        UnresolvedCall();
    }

    private void SetupTutorialCameraSettingIfNeeded()
    {
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        // cmp w8, #9
        if (ArmCondition.NE) goto B15;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B9;
        if (x9 == 0) goto B9;
        if (x10 == 0) goto B9;
        if (x9 == 0) goto B9;
        // cmp w8, #1
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenCameraSetting);

    B15:
        TailCall(Sekai.Mysekai.NormalCameraState.TransferCameraSettings);

    B9:
        UnresolvedCall();
    }

    private void TransferCameraSettings()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B40;
        if (x9 == 0) goto B40;
        // cmp w9, #0xa
        if (ArmCondition.GT) goto B44;
        // cmp w9, #5
        if (ArmCondition.GT) goto B51;
        // cmp w10, #2
        if (ArmCondition.HS) goto B57;
        if (x8 == 0) goto B40;
        if (x9 == 0) goto B40;
        goto B38;

    B44:
        // cmp w9, #0x11
        if (ArmCondition.GT) goto B56;
        // cmp w9, #0xb
        if (ArmCondition.EQ) goto B22;
        // cmp w9, #0x10
        if (ArmCondition.EQ) goto B25;
        // cmp w9, #0x11
        if (ArmCondition.NE) goto B38;
        if (x9 == 0) goto B40;
        if (x8 == 0) goto B40;
        goto B38;

    B51:
        // cmp w9, #6
        if (ArmCondition.EQ) goto B15;
        // cmp w9, #8
        if (ArmCondition.NE) goto B38;
        if (x8 == 0) goto B40;
        if (x9 == 0) goto B40;
        goto B58;

    B56:
        // cmp w9, #2
        if (ArmCondition.HS) goto B38;
        if (x9 == 0) goto B40;
        if (x8 == 0) goto B40;
        goto B38;

    B57:
        // cmp w9, #5
        if (ArmCondition.NE) goto B38;
        if (x8 == 0) goto B40;
        if (x9 == 0) goto B40;
        goto B34;

    B15:
        if (x8 == 0) goto B40;
        if (x9 == 0) goto B40;

    B58:

    B38:
        if (x8 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenCameraSetting);

    B22:
        if (x9 == 0) goto B40;
        if (x8 == 0) goto B40;
        goto B34;

    B25:
        Mysekai.NormalCameraState.GetFollowPlayer(/* … */);
        if (x0 == 0) goto B40;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x9 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B38;

    B34:
        return;

    B40:
        UnresolvedCall();
    }

}
