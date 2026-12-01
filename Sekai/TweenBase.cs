// Sekai.TweenBase
namespace Sekai;

class TweenBase
{
    public TweenBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddCallback(UnityAction<TweenBase> callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B4:
        UnresolvedCall();
    }

    protected virtual void Awake()
    {
        UnresolvedCall();
        CallIndirect(x9);
        if (w8 == 0) goto B2;
        return;

    B2:
        TailJumpIndirect(x3);
    }

    public void ClearCallback()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B5:
        UnresolvedCall();
    }

    public virtual void ForceFinish()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.Invoke);

    B4:
        return;
    }

    protected virtual void KillTween()
    {
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B4;
        CP.SystemUtility.StopCoroutine(/* … */);
        TailCall(Unresolved);

    B4:
        return;
    }

    protected virtual void OnDestroy()
    {
        TailJumpIndirect(x2);
    }

    protected virtual void OnDisable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        TailJumpIndirect(x2);
    }

    protected virtual void OnEnable()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    protected virtual void OnReference()
    {
        return;
    }

    public virtual void Pause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        TailCall(DG.Tweening.TweenExtensions.Pause<object>);

    B5:
        return;
    }

    public virtual void Play(TweenBase.PlayDirection playDirection)
    {
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;
        if (w8 != 0) goto B4;
        TailJumpIndirect(x3);

    B3:
        TailJumpIndirect(x2);

    B4:
        return;
    }

    public virtual void PlayCore(TweenBase.PlayDirection playDirection)
    {
        return;
    }

    public virtual void PlayReference()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    protected IEnumerator PlayReferenceCore()
    {
        // Generated implementations: 6, 392 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void Refresh()
    {
        CallIndirect(x9);
        CallIndirect(x9);
        TailJumpIndirect(x3);
    }

    public virtual void Restart()
    {
        if (x0 == 0) goto B2;
        TailCall(DG.Tweening.TweenExtensions.Restart);

    B2:
        return;
    }

    public virtual void Resume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B4:
        return;
    }

    public void SetCallback(UnityAction<TweenBase> callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B5:
        UnresolvedCall();
    }

    protected void SetTweenOptionCommon()
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        // cmp w8, #0
        // cmp w9, #0
        // cmp w9, #1
        // cmp w9, #2
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetDelay<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetLoops<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        // cmp w8, #2
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.MI) goto B5;
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnresolvedCall();

    B5:
        TailCall(DG.Tweening.TweenExtensions.Goto);

    B6:
        return;
    }

    public virtual void SetupTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B17;
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B17:
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        TailJumpIndirect(x3);

    B13:
        TailJumpIndirect(x3);

    B14:
        UnresolvedCall();
    }

    protected virtual void Start()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public virtual void Stop()
    {
        TailJumpIndirect(x2);
    }

    protected void SyncGameTime()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        // cmp w8, #2
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.MI) goto B3;
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnresolvedCall();

    B3:
        TailCall(DG.Tweening.TweenExtensions.Goto);

    B7:
        return;
    }

    protected virtual void ToTween(float normalizeTime)
    {
        return;
    }

    public TweenBase.BehaviourType get_Behaviour()
    {
        return Result();
    }

    public TweenBase.PlayComponentType get_ComponentType()
    {
        return Result();
    }

    public AnimationCurve get_Curve()
    {
        return Result();
    }

    public float get_Delay()
    {
        return Result();
    }

    public TweenBase.PlayDirection get_Direction()
    {
        return Result();
    }

    public bool get_DontKillIfDisable()
    {
        return Result();
    }

    public float get_Duration()
    {
        return Result();
    }

    public bool get_IsActive()
    {
        if (x8 == 0) goto B3;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return Result();

    B3:
        return Result();
    }

    public TweenBase.PlayLoopType get_Loop()
    {
        return Result();
    }

    public int get_LoopCount()
    {
        return Result();
    }

    public TweenBase get_ReferenceTween()
    {
        return Result();
    }

    public TweenBase.PlayTiming get_StartTiming()
    {
        return Result();
    }

    public ITweenTargetComponent get_TweenTarget()
    {
        return Result();
    }

    public void set_Behaviour(TweenBase.BehaviourType value)
    {
        return;
    }

    public void set_ComponentType(TweenBase.PlayComponentType value)
    {
        return;
    }

    public void set_Curve(AnimationCurve value)
    {
        TailCall(Unresolved);
    }

    public void set_Delay(float value)
    {
        return;
    }

    public void set_Direction(TweenBase.PlayDirection value)
    {
        return;
    }

    public void set_DontKillIfDisable(bool value)
    {
        return;
    }

    public void set_Duration(float value)
    {
        return;
    }

    public void set_Loop(TweenBase.PlayLoopType value)
    {
        return;
    }

    public void set_LoopCount(int value)
    {
        return;
    }

    public void set_ReferenceTween(TweenBase value)
    {
        TailCall(Unresolved);
    }

    public void set_StartTiming(TweenBase.PlayTiming value)
    {
        return;
    }

}
