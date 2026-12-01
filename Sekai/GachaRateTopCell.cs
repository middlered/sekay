// Sekai.GachaRateTopCell
namespace Sekai;

class GachaRateTopCell
{
    public GachaRateTopCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(GachaRateTopCell.CellData[] cellDatas)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B38;

    B36:
        if (x1 == 0) goto B7;

    B37:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B10;
        goto B33;

    B5:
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
        if (w8 != 0) goto B36;

    B38:
        UnresolvedCall();
        if (x1 != 0) goto B37;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B33;

    B10:
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;

    B12:
        if (x28 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (w9 == 0) goto B34;
        if (x25 == 0) goto B33;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B33;
        if (x23 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B20:
        if (w8 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B23:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.GetFormat(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        Utility.CollectionGachaUtility.CalcGachaPickRate(/* … */);
        if (x22 == 0) goto B33;
        GachaRateCell.Setup(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B12;

    B29:
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

}
