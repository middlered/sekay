// Sekai.UIPartsCardBonusCostume
namespace Sekai;

class UIPartsCardBonusCostume
{
    public UIPartsCardBonusCostume()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int cardId, List<MasterCardCostume3D> cardCostume3DList, Action<int, MasterCostume3D> onClickHairPartInfo)
    {
        // Generated implementations: 1, 76 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B35;
        UI.CustomButton.SetActive(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CostumeUtility.SortCostumeReward(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B30;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterCostume3D(/* … */);
        if (x0 == 0) goto B29;
        // cmp w8, #3
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B33;
        UI.CustomButton.SetActive(/* … */);
        UnresolvedCall();

    B20:
        // cmp w8, #2
        if (ArmCondition.NE) goto B22;

    B22:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        CallConstructor<IconLayout.IconData>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        goto B8;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        if (x20 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x22 == 0) goto B35;
        IconLayout.SetIcon(/* … */);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        return;

    B29:
        UnresolvedCall();
        goto B34;

    B30:
        UnresolvedCall();
        goto B34;

    B31:
        UnresolvedCall();
        goto B34;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B48;
        goto B48;
        goto B48;
        goto B49;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B25;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public int get_ColorId()
    {
        return Result();
    }

    public int get_Costume3DGroupId()
    {
        return Result();
    }

    private void set_ColorId(int value)
    {
        return;
    }

    private void set_Costume3DGroupId(int value)
    {
        return;
    }

}
