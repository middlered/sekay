// Sekai.Mysekai.MysekaiChatBalloon
namespace Sekai.Mysekai;

class MysekaiChatBalloon
{
    public MysekaiChatBalloon()
    {
        TailCall(Sekai.Multiplay.VirtualLiveLobbyHUD..ctor);
    }

    public void Destroy()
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

    public void Setup(Transform normalfollowTarget, Transform useTimelineFixtureFollowTarget, string userId, string text, Camera lobbyCamera, Camera uiCamera, bool useTimelineFixture)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B36;
        CallIndirect(x9);

    B36:
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        TailCall(UnityEngine.Object.Destroy);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B16:
        UnresolvedCall();
        Multiplay.VirtualLiveLobbyHUD.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        // fcmp s0, s2
        // fcmp s0, s1
        if (x0 == 0) goto B35;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        // fcmp s0, s1
        // fcmp s0, s2
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        // fcmp s0, s1
        if (ArmCondition.LE) goto B25;
        if (x0 == 0) goto B35;
        goto B39;

    B25:
        if (x0 == 0) goto B35;

    B39:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x0 == 0) goto B35;
        UnityEngine.Transform.set_localScale(/* … */);
        Mysekai.MysekaiChatBalloon.UpdatePosition(/* … */);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B35;
        TweenBase.SetCallback(/* … */);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B35:
        UnresolvedCall();
    }

    private void Update()
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B20;
        CallIndirect(x9);

    B20:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B22;
        TailCall(UnityEngine.Object.Destroy);

    B22:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B16:
        Mysekai.MysekaiChatBalloon.UpdatePosition(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B19;

    B18:
        return;

    B19:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);
    }

    private void UpdatePosition()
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

    public Action<MysekaiChatBalloon> get_OnFinished()
    {
        return Result();
    }

    public string get_UserId()
    {
        return Result();
    }

    public void set_OnFinished(Action<MysekaiChatBalloon> value)
    {
        TailCall(Unresolved);
    }

    public void set_UserId(string value)
    {
        TailCall(Unresolved);
    }

}
