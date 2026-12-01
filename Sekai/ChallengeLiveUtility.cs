// Sekai.ChallengeLiveUtility
namespace Sekai;

class ChallengeLiveUtility
{
    public ChallengeLiveUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static ValueTuple<int, int> GetChallengeLiveStageRandAndCurrentPoint(int characterId, int totalStagePoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ChallengeLiveUtility.GetMasterChallengeLiveStage(/* … */);
        if (x0 == 0) goto B17;
        goto B6;

    B4:

    B5:
        ChallengeLiveUtility.GetMasterChallengeLiveStage(/* … */);
        if (x0 == 0) goto B17;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w27, w19
        if (ArmCondition.LE) goto B13;
        goto B16;

    B12:
        CallIndirect(x8);
        // cmp w27, w19
        if (ArmCondition.GT) goto B16;

    B13:
        // cmp w11, w10
        if (ArmCondition.LO) goto B4;
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        goto B5;

    B16:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    public static int GetChallengeLiveStageTotalPoint(int characterId, int rank, int currentStagePoint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.LT) goto B13;
        goto B6;

    B16:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp w22, w20
        if (ArmCondition.EQ) goto B14;

    B6:
        ChallengeLiveUtility.GetMasterChallengeLiveStage(/* … */);
        if (x0 == 0) goto B15;
        if (x9 == 0) goto B16;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B9;
        goto B16;

    B18:
        CallIndirect(x9);
        // cmp w22, w20
        if (ArmCondition.NE) goto B6;
        goto B14;

    B13:

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static IMasterChallengeLiveStage GetMasterChallengeLiveStage(int characterId, int rank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.CheckChallengeLivExStage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w21 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B8;
        TailCall(Sekai.MasterDataManager.GetMasterChallengeLiveStageEx);

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.MasterDataManager.GetMasterChallengeLiveStage);

    B8:
        UnresolvedCall();
    }

    public static int GetRemainingCount()
    {
        // Generated implementations: 1, 24 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterChallengeLiveMap(/* … */);
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B17;
        if (x1 == 0) goto B18;

    B16:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B14;

    B9:
        CP.MathUtility.ClampMin(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if (x1 != 0) goto B16;

    B18:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 != 0) goto B9;

    B14:
        UnresolvedCall();
    }

}
