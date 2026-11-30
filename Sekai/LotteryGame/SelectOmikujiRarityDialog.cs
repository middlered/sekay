// Sekai.LotteryGame.SelectOmikujiRarityDialog
namespace Sekai.LotteryGame;

class SelectOmikujiRarityDialog
{
    public SelectOmikujiRarityDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Refresh(Dictionary<UnitType, List<UserOmikuji>> omikujiTable)
    {
        // Generated implementations: 2, 240 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B53;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B7;
        if (x23 == 0) goto B8;

    B5:
        if (x22 != 0) goto B11;
        goto B53;

    B7:
        UnresolvedCall();
        if (x23 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B53;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B46;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B47;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B34;

    B26:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        // cmp w25, w8
        if (ArmCondition.GE) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        MasterDataManager.GetMasterOmikuji(/* … */);
        UnresolvedCall();
        goto B26;

    B34:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.GE) goto B51;

    B36:
        if (x23 == 0) goto B49;
        if (x0 == 0) goto B48;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B50;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnitUtility.GetName(/* … */);
        LotteryGame.SelectOmikujiUnitGroup.Refresh(/* … */);
        goto B14;

    B42:

    B43:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B56;
        return;

    B45:
        UnresolvedCall();
        goto B62;

    B46:
        UnresolvedCall();
        goto B62;

    B47:
        UnresolvedCall();
        goto B62;

    B48:
        UnresolvedCall();
        goto B62;

    B49:
        UnresolvedCall();
        goto B62;

    B50:
        UnresolvedCall();
        goto B62;

    B51:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B54;

    B52:
        UnresolvedCall();
        goto B62;

    B53:
        UnresolvedCall();

    B54:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B57;

    B55:
        UnresolvedCall();
        goto B62;

    B56:
        UnresolvedCall();

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        MasterDataManager.GetMasterOmikuji(/* … */);

    B61:
        UnresolvedCall();

    B62:
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;
        goto B91;

    B91:
        // cmp w1, #1
        if (ArmCondition.NE) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        goto B43;

    B94:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public SelectOmikujiRarityButton.ClickEvent get_OnSelected()
    {
        return Result();
    }

    public void set_OnSelected(SelectOmikujiRarityButton.ClickEvent value)
    {
        TailCall(Unresolved);
    }

}
