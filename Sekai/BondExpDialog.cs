// Sekai.BondExpDialog
namespace Sekai;

class BondExpDialog
{
    public BondExpDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public static BondExpDialogViewData CreateBondExpDialogViewData(DeckView.DeckData data)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B48;
        UnresolvedCall();
        if (x8 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x1 != 0) goto B40;
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        if (x21 == 0) goto B47;

    B15:
        if (x8 == 0) goto B48;
        LevelUtility.GetNeedsLvUpExp(/* … */);
        UnresolvedCall();
        CallConstructor<UpdateExpResult>(/* … */);
        // cmp w19, w8
        if (ArmCondition.HS) goto B31;
        if (x8 == 0) goto B48;
        if (x24 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B28;
        // cmp w19, w8
        if (ArmCondition.HS) goto B31;
        UnresolvedCall();
        // cmp w19, w8
        if (ArmCondition.LT) goto B15;

    B22:
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (w9 == 0) goto B31;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B28:
        UnresolvedCall();
        UnresolvedCall();

    B47:
        if (x8 != 0) goto B30;

    B48:
        UnresolvedCall();

    B30:
        LevelUtility.GetNeedsLvUpExp(/* … */);
        UnresolvedCall();
        CallConstructor<UpdateExpResult>(/* … */);
        if (w8 != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (x8 == 0) goto B48;
        if (x19 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static BondExpDialogViewData CreateBondExpDialogViewData(int leaderCharacterId, int[] characterIds, UserBondsUpdateExpResult[] bondsUpdateExpResults)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B14;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        if (x22 == 0) goto B13;

    B6:
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        // cmp w28, w8
        if (ArmCondition.HS) goto B12;
        UnresolvedCall();
        // cmp w28, w8
        if (ArmCondition.LT) goto B6;

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B11:
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        if (x8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(BondExpDialogViewData bondExpDialogViewData)
    {
        // Generated implementations: 2, 660 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.FixedSizeReuseScroller.Refresh);

    B9:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 4.
}
