// Sekai.HonorUtility.HonorGroupData
namespace Sekai;

class HonorUtility.HonorGroupData
{
    public HonorGroupData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void AddHonor(HonorUtility.ViewData honor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x20 == 0) goto B7;
        if (w8 == 0) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public HonorSlot get_GroupEquipSlot()
    {
        return Result();
    }

    public List<HonorUtility.ViewData> get_Honors()
    {
        return Result();
    }

    public HonorUtility.ViewData get_MainViewData()
    {
        // Generated implementations: 3, 108 bytes total.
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

    B2:
        if (x8 != 0) goto B52;
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.NE) goto B63;
        if (x21 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B51;

    B63:
        if (w8 == 0) goto B66;
        if (x1 != 0) goto B68;
        goto B11;

    B66:
        UnresolvedCall();
        if (x1 != 0) goto B68;

    B11:
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B68:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B54;
        if (x8 != 0) goto B26;
        if (x8 == 0) goto B31;

    B26:
        if (w8 != 0) goto B30;
        UnresolvedCall();
        goto B17;

    B28:
        if (x0 != 0) goto B34;
        goto B53;

    B30:
        UnresolvedCall();

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B32:
        if (x8 != 0) goto B35;
        if (x0 == 0) goto B53;

    B34:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B53;

    B35:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B43;
        // cmp w8, #1
        if (ArmCondition.NE) goto B52;
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        if (x1 != 0) goto B72;
        if (w9 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B72:
        goto B74;

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x22 != 0) goto B73;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B73:

    B74:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B51:
        UnresolvedCall();

    B52:
        return Result();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B32;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
