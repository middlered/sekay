// Sekai.AreaClock
namespace Sekai;

class AreaClock
{
    public AreaClock()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddTimeEvent(int hour, int minute, AreaClock.ClockEventHandler timeEventCallBack)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B8;
        if (x20 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B7;
        // cmp x8, x1
        if (ArmCondition.NE) goto B11;

    B7:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B8:
        if (x20 == 0) goto B10;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    private void CalcProgressTime()
    {
        return;
    }

    private int GenerateEventKey(int hour, int minute)
    {
        return Result();
    }

    public void Init(float initTime, Action hourlyEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s8, s1
        // fcmp s2, s1
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if ((w1 & (1UL << 0)) != 0) goto B2;
        _ = UnityEngine.Time.realtimeSinceStartup;

    B2:
        return;
    }

    private void OnDisable()
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;
    }

    private void OnEnable()
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;
    }

    public void RemoveTimeEvent(int hour, int minute, AreaClock.ClockEventHandler timeEventCallBack)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x21 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B7;
        // cmp x8, x1
        if (ArmCondition.NE) goto B16;

    B7:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        return;

    B10:
        if (x21 == 0) goto B15;
        goto B14;

    B12:
        if (x0 == 0) goto B15;

    B14:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public void ResetInternalProgress()
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        return;
    }

    public void SetTime(float time)
    {
        // fcmp s0, s1
        // fcmp s0, s1
        return;
    }

    public void SetTime(int hour, int minute)
    {
        // fcmp s1, s0
        return;
    }

    public void StartClock(float timeScale)
    {
        return;
    }

    public void StopClock()
    {
        return;
    }

    public static float TickToTime(float tick)
    {
        return Result();
    }

    public static float TimeToTick(float time)
    {
        return Result();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B4;

    B4:
        // fcmp s0, s1
        // fcmp s2, s1
        // cmp w9, w10
        if (ArmCondition.EQ) goto B7;
        if (x9 == 0) goto B7;
        CallIndirect(x8);

    B7:
        // cmp w8, w9
        if (ArmCondition.EQ) goto B22;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B22;
        goto B21;

    B10:
        // fcmp s8, s0
        if (ArmCondition.PL) goto B16;

    B21:
        // fcmp s8, s10
        // fcmp s0, s10
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        CallIndirect(x9);
        goto B10;

    B16:

    B22:
        return;

    B18:
        UnresolvedCall();
    }

    private void UpdateInternalParam()
    {
        // fcmp s0, s1
        // fcmp s0, s1
        return;
    }

    private void UpdatePostProcess()
    {
        return;
    }

    public float get_ClockTime()
    {
        return Result();
    }

    public int get_Hour()
    {
        return Result();
    }

    public int get_Minute()
    {
        return Result();
    }

    public float get_ProgressTime()
    {
        return Result();
    }

    public float get_TimeScale()
    {
        return Result();
    }

    public float get_TimeSpeed()
    {
        return Result();
    }

    public void set_TimeScale(float value)
    {
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B3;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B3;
        _ = UnityEngine.Time.realtimeSinceStartup;
        goto B4;

    B3:

    B4:
        return;
    }

    public void set_TimeSpeed(float value)
    {
        return;
    }

}
