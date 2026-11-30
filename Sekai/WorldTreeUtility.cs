// Sekai.WorldTreeUtility
namespace Sekai;

class WorldTreeUtility
{
    public static MasterAreaSpiritWorldTreeReactionLottery GetRandomLottery(MasterAreaSpiritWorldTree masterTree)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Random.Range(/* … */);
        if (x19 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B13:
        if (x0 == 0) goto B18;
        // fcmp s1, s0
        if (ArmCondition.GT) goto B17;
        if (ArmCondition.NE) goto B13;

    B16:

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

}
