// Sekai.CustomProfile.SelectBondsHonorState
namespace Sekai.CustomProfile;

class SelectBondsHonorState
{
    public SelectBondsHonorState(CustomProfileSelectHonorSubWindow owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void OnEnter()
    {
        // Generated implementations: 2, 288 bytes total.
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

    B2:
        if (x0 == 0) goto B20;
        CustomProfile.CustomProfileSelectHonorSubWindow.GetHonorListInCurrentState(/* … */);
        if (x0 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B6:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B20;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;

    B8:
        if (w8 == 0) goto B12;
        if (x21 == 0) goto B13;

    B10:
        if (x20 != 0) goto B16;
        goto B20;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B20;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        CustomProfile.CustomProfileSelectHonorSubWindow.RefreshList(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public void OnExit()
    {
        TailCall(Unresolved);
    }

    private void OnSelectedItem(int index)
    {
        // Generated implementations: 1, 216 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        BondsUtility.OpenBondsHonorRarityAndSizeSelectDialog(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

}
