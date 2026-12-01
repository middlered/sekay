// Sekai.Streaming.RealTimeLiveServerTimer
namespace Sekai.Streaming;

class RealTimeLiveServerTimer
{
    static RealTimeLiveServerTimer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.DateTime>(/* … */);
        return Result();
    }

    public RealTimeLiveServerTimer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.UtcNow;
        _ = System.DateTime.UtcNow;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool ParseResponse(SystemResponse response, long responseTime)
    {
        if (x1 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B3;
        Streaming.RealTimeLiveServerTimer.SetServerDate(/* … */);
        return Result();

    B3:
        UnresolvedCall();
        goto B11;
        goto B6;
        goto B6;

    B6:
        // cmp w1, #1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B10;
        UnresolvedCall();

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetServerDate(long serverDate, long responseTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B2:
        if (w8 == 0) goto B11;

    B3:
        if (w8 == 0) goto B12;

    B4:
        System.DateTime.AddSeconds(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = System.DateTime.Ticks;
        CallConstructor<System.DateTime>(/* … */);
        System.DateTime.op_Subtraction(/* … */);
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        return;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        goto B4;
    }

    public bool Setup()
    {
        // Generated implementations: 2, 292 bytes total.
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
        if (x19 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Diagnostics.Stopwatch>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        System.Diagnostics.Stopwatch.Start(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Streaming.Api.SendWebRequest(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void Start()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.Streaming.RealTimeLiveServerTimer.Setup);

    B2:
        return;
    }

    private DateTime UnixTimeToDateTime(long unixTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (w8 == 0) goto B6;

    B3:
        System.DateTime.AddSeconds(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        goto B3;
    }

    public float get_ElapsedSeconds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtil.TicksToSec(/* … */);
        return Result();
    }

    public bool get_IsPause()
    {
        return Result();
    }

    public long get_Ticks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Now;
        _ = System.DateTime.Ticks;
        return Result();
    }

    public int get_WebRequestResult()
    {
        return Result();
    }

    private void set_WebRequestResult(int value)
    {
        return;
    }

}
