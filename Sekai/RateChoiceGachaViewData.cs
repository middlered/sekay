// Sekai.RateChoiceGachaViewData
namespace Sekai;

class RateChoiceGachaViewData
{
    public RateChoiceGachaViewData(MasterGachaModel masterGacha)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B18;
        // cmp w8, #3
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = MasterGachaModel.Id;
        if (x20 == 0) goto B18;
        UserDataManager.GetUserRateChoiceGachaWishes(/* … */);
        if (x0 == 0) goto B16;
        if (w9 == 0) goto B11;
        if (x1 != 0) goto B15;
        goto B12;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        if (x1 != 0) goto B15;

    B12:
        if (w10 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
    }

    public bool get_IsSelectedMember()
    {
        if (x8 == 0) goto B6;
        // cmp w8, #3
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B4:
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

}
