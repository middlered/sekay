// Sekai.EventBreakTimeUtilityTest
namespace Sekai;

class EventBreakTimeUtilityTest
{
    public EventBreakTimeUtilityTest()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float CalculateRatioManual(int currentPoint, int minPoint, int maxPoint)
    {
        if (ArmCondition.LE) goto B2;
        // cmp w1, w3
        // cmp w1, w2

    B2:
        return Result();
    }

    private float CalculateTimeUntilFullRecoveryManual(int currentPoint, int decreasePoint, int decreaseMinutes, long lastDecreaseAt, long playTimeUsedMillis, long currentTimeMillis)
    {
        // cmp w1, #1
        if (ArmCondition.LT) goto B5;
        // cmp w2, #1
        if (ArmCondition.LT) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s1, #0.0
        // fcmp s0, s3
        // fcmp s0, #0.0

    B5:
        return Result();
    }

    private float CalculateTimeUntilNextRecoveryManual(long lastDecreaseAt, long playTimeUsedMillis, long currentTimeMillis, int decreaseMinutes)
    {
        // fcmp s0, #0.0
        return Result();
    }

    private void RunSimulation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Debug.Log(/* … */);
        UnityEngine.Debug.Log(/* … */);
        EventBreakTimeUtilityTest.SimulateScenario1(/* … */);
        EventBreakTimeUtilityTest.SimulateScenario2(/* … */);
        EventBreakTimeUtilityTest.SimulateScenario3(/* … */);
        TailCall(UnityEngine.Debug.Log);
    }

    private void SimulateScenario1()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        return;
    }

    private void SimulateScenario2()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Debug.Log(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = System.DateTimeOffset.Now;
        System.DateTimeOffset.ToUnixTimeMilliseconds(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B30;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B17:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B20:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B23:
        // cmp w8, #2
        if (ArmCondition.LS) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B26:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    private void SimulateScenario3()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Debug.Log(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        _ = System.DateTimeOffset.Now;
        System.DateTimeOffset.ToUnixTimeMilliseconds(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B30;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B17:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B20:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B23:
        // cmp w8, #2
        if (ArmCondition.LS) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B26:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Debug.Log(/* … */);
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();
    }

    private void Start()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.EventBreakTimeUtilityTest.RunSimulation);

    B2:
        return;
    }

    private void TestWithActualUtility()
    {
        return;
    }

}
