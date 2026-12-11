// Sekai.CommandAnimator
namespace Sekai;

class CommandAnimator
{
    public CommandAnimator()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddIgnoreSe(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B4:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return;

    B6:
        if (x0 == 0) goto B8;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add);

    B8:
        UnresolvedCall();
    }

    private IEnumerator AutoStop(float time)
    {
        // Generated implementations: 6, 428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<CommandAnimator.<AutoStop>d__30>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    private IEnumerator AutoStopCurrent()
    {
        // Generated implementations: 6, 604 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<CommandAnimator.<AutoStopCurrent>d__29>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    protected virtual void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B4:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B5:
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;
        goto B5;
    }

    public void ClearIgnoreSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear);

    B4:
        return;
    }

    protected virtual void DestroyMySelf()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    private void FinishLoopSE()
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
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B18;
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.StopSE(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void ForceStop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B7:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B10:
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B13:
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        // cmp w21, w8
        if (ArmCondition.LT) goto B13;

    B15:
        CommandAnimator.FinishLoopSE(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (x0 == 0) goto B25;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B20:
        // cmp w8, #1
        if (ArmCondition.NE) goto B40;

    B21:
        TailJumpIndirect(x2);

    B22:
        UnresolvedCall();
        goto B42;

    B23:
        UnresolvedCall();
        goto B42;

    B24:
        UnresolvedCall();
        goto B42;

    B25:
        UnresolvedCall();
        goto B42;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.LogUtility.LogException(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B21;

    B40:
        return;

    B41:
        UnresolvedCall();
        UnresolvedCall();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual bool IsAliveParticles()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        goto B6;

    B5:
        // cmp x21, x8
        if (ArmCondition.GE) goto B21;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x19 == 0) goto B12;
        UnityEngine.ParticleSystem.IsAlive(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B12:
        UnresolvedCall();
        goto B23;
        goto B16;
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogException(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void OnEnable()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void OnPlayAnimator(string animatorCommand)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x1 == 0) goto B18;
        if (w8 == 0) goto B19;
        if (x19 == 0) goto B18;
        System.String.Split(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, #2
        if (ArmCondition.LT) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x20 == 0) goto B21;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x20 == 0) goto B22;
        CommandAnimator.Play(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B41;

    B19:
        UnresolvedCall();
        goto B41;

    B20:
        UnresolvedCall();
        goto B41;

    B21:
        UnresolvedCall();
        goto B41;

    B22:
        UnresolvedCall();
        goto B41;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.LogUtility.LogException(/* … */);
        return;

    B40:
        UnresolvedCall();
        UnresolvedCall();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnPlayColorFader(string objectPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B15;
        ColorFader.PlayColorTable(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B31;

    B14:
        UnresolvedCall();
        goto B31;

    B15:
        UnresolvedCall();
        goto B31;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogException(/* … */);
        return;

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnPlayEnvironmentSE(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        SoundManager.PlayEnvironmentSE(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.GetPlayback(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
        goto B27;

    B10:
        UnresolvedCall();
        goto B27;

    B11:
        UnresolvedCall();
        goto B27;

    B12:
        UnresolvedCall();
        goto B27;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogException(/* … */);
        return;

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnPlayParticle(string objectPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B15;
        UnityEngine.ParticleSystem.Play(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B31;

    B14:
        UnresolvedCall();
        goto B31;

    B15:
        UnresolvedCall();
        goto B31;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogException(/* … */);
        return;

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnPlaySE(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        SoundManager.PlaySEOneShot(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
        goto B16;
        goto B10;
        goto B10;

    B10:
        // cmp w1, #1
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogException);

    B15:
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnPlayTweener(string objectPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B15;
        UnityEngine.Component.GetComponents<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x20 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp w21, w8
        if (ArmCondition.LT) goto B10;

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B31;

    B14:
        UnresolvedCall();
        goto B31;

    B15:
        UnresolvedCall();
        goto B31;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(CP.LogUtility.LogException);

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnPlayTweenerReverse(string objectPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();

    B34:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B15;
        UnityEngine.Component.GetComponents<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x20 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        CallIndirect(x9);
        // cmp w21, w8
        if (ArmCondition.LT) goto B10;

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B30;

    B14:
        UnresolvedCall();
        goto B30;

    B15:
        UnresolvedCall();
        goto B30;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(CP.LogUtility.LogException);

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnSetEnvironmentSEFadeTime(float fadeTime)
    {
        return;
    }

    public void OnSetEnvironmentSEVolume(float volume)
    {
        return;
    }

    public void OnStopAndResetColorFader(string objectPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();

    B37:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B15;
        ColorFader.Set(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B33;

    B14:
        UnresolvedCall();
        goto B33;

    B15:
        UnresolvedCall();
        goto B33;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogException(/* … */);
        return;

    B32:
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnStopAnimator(string objectPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B15;
        CallIndirect(x9);

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B31;

    B14:
        UnresolvedCall();
        goto B31;

    B15:
        UnresolvedCall();
        goto B31;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogException(/* … */);
        return;

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnStopColorFader(string objectPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B15;
        CP.SystemUtility.StopCoroutine(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B31;

    B14:
        UnresolvedCall();
        goto B31;

    B15:
        UnresolvedCall();
        goto B31;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogException(/* … */);
        return;

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnStopEnvironmentSE(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.StopEnvironmentSE(/* … */);
        return;

    B9:
        UnresolvedCall();
        goto B26;

    B10:
        UnresolvedCall();
        goto B26;

    B11:
        UnresolvedCall();
        goto B26;

    B12:
        UnresolvedCall();
        goto B26;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogException(/* … */);
        return;

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnStopParticle(string objectPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B15;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B31;

    B14:
        UnresolvedCall();
        goto B31;

    B15:
        UnresolvedCall();
        goto B31;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.LogUtility.LogException(/* … */);
        return;

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnStopUITweener(string objectPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();

    B34:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        UnityEngine.Transform.Find(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B15;
        UnityEngine.Component.GetComponents<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B10;

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B30;

    B14:
        UnresolvedCall();
        goto B30;

    B15:
        UnresolvedCall();
        goto B30;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(CP.LogUtility.LogException);

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void Play()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        CommandAnimator.SetupAutoStop(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Play(string animationName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Animator.Play(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.CommandAnimator.SetupAutoStop);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void RemoveIgnoreSe(string seName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected void SetupAutoStop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        if (x0 == 0) goto B32;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.length;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<CommandAnimator.<AutoStopCurrent>d__29>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B3:
        return;

    B32:
        UnresolvedCall();
        goto B26;

    B13:
        UnresolvedCall();
        goto B26;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogException(/* … */);
        return;

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected virtual void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public virtual void Stop()
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B4;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x0 == 0) goto B39;
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B9:
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B12:
        if (x0 == 0) goto B40;
        CallIndirect(x9);
        // cmp w21, w8
        if (ArmCondition.LT) goto B12;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Animator.runtimeAnimatorController;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Animator.runtimeAnimatorController;
        if (x0 == 0) goto B44;
        _ = UnityEngine.RuntimeAnimatorController.animationClips;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x0 == 0) goto B48;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B35;

    B31:
        if (x0 == 0) goto B45;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B46;
        UnityEngine.Animator.Play(/* … */);
        if (x20 == 0) goto B47;
        _ = UnityEngine.AnimationClip.length;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B82;

    B36:
        UnresolvedCall();

    B82:
        UnresolvedCall();
        CallConstructor<CommandAnimator.<WaitAllStop>d__34>(/* … */);
        if (x20 == 0) goto B84;
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        return;

    B39:
        UnresolvedCall();
        goto B79;

    B40:
        UnresolvedCall();
        goto B79;

    B84:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B79;

    B43:
        UnresolvedCall();
        goto B79;

    B44:
        UnresolvedCall();
        goto B79;

    B45:
        UnresolvedCall();
        goto B79;

    B46:
        UnresolvedCall();
        goto B79;

    B47:
        UnresolvedCall();
        goto B79;

    B48:
        UnresolvedCall();
        goto B79;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        CP.LogUtility.LogException(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B82;

    B78:
        UnresolvedCall();
        UnresolvedCall();

    B79:
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator WaitAllStop()
    {
        // Generated implementations: 6, 524 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<CommandAnimator.<WaitAllStop>d__34>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public CommandAnimator.State get_CurrentState()
    {
        return Result();
    }

}
