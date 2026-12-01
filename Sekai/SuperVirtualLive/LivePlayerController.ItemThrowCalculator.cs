// Sekai.SuperVirtualLive.LivePlayerController.ItemThrowCalculator
namespace Sekai.SuperVirtualLive;

class LivePlayerController.ItemThrowCalculator
{
    public ItemThrowCalculator()
    {
        TailCall(System.Object..ctor);
    }

    private static Nullable<Vector2> CalcLineIntersection(Vector2 startA, Vector2 endA, Vector2 startB, Vector2 endB)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // fcmp s3, #0.0
        if (ArmCondition.EQ) goto B3;
        // fcmp s3, #0.0
        if (ArmCondition.GT) goto B3;
        // fcmp s2, #0.0
        if (ArmCondition.MI) goto B3;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B4;

    B3:

    B4:
        return Result();
    }

    public static Nullable<Vector3> GetSpawnPoint(Vector3 throwPos, Vector3 forward, VirtualLiveStageSettings settings)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        SuperVirtualLive.LivePlayerController.ItemThrowCalculator.CalcLineIntersection(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // fcmp s0, s2
        // fcmp s0, s1
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnityEngine.Random.Range(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B8;

    B7:

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

}
