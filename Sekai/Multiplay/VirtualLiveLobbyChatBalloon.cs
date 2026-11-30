// Sekai.Multiplay.VirtualLiveLobbyChatBalloon
namespace Sekai.Multiplay;

class VirtualLiveLobbyChatBalloon
{
    public VirtualLiveLobbyChatBalloon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B6;
        TailCall(UnityEngine.Object.Destroy);

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void Setup(Transform followTarget, string userId, string text, Camera lobbyCamera, Camera uiCamera)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.Object.Destroy);

    B10:
        UnresolvedCall();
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        if (x0 == 0) goto B31;
        // fcmp s0, s2
        // fcmp s0, s1
        if (x0 == 0) goto B31;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        // fcmp s0, s1
        // fcmp s0, s2
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        // fcmp s0, s1
        if (ArmCondition.LE) goto B21;
        if (x0 == 0) goto B31;
        goto B23;

    B21:
        if (x0 == 0) goto B31;

    B23:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x20 == 0) goto B31;
        UnityEngine.Transform.set_localScale(/* … */);
        Multiplay.VirtualLiveLobbyChatBalloon.UpdatePosition(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B31;
        TweenBase.SetCallback(/* … */);
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B31:
        UnresolvedCall();
    }

    private void Update()
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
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
        Multiplay.VirtualLiveLobbyChatBalloon.UpdatePosition(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B15;

    B14:
        return;

    B15:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScale(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);
    }

    private void UpdatePosition()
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

    public Action<VirtualLiveLobbyChatBalloon> get_OnFinished()
    {
        return Result();
    }

    public string get_UserId()
    {
        return Result();
    }

    public void set_OnFinished(Action<VirtualLiveLobbyChatBalloon> value)
    {
        TailCall(Unresolved);
    }

    public void set_UserId(string value)
    {
        TailCall(Unresolved);
    }

}
