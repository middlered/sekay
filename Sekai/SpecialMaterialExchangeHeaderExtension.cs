// Sekai.SpecialMaterialExchangeHeaderExtension
namespace Sekai;

class SpecialMaterialExchangeHeaderExtension
{
    public SpecialMaterialExchangeHeaderExtension()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.HeaderExtensionBase..ctor);
    }

    private string GetCeilItemName(MasterMaterialExchangeSummary summary)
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

    B2:
        if (x19 == 0) goto B27;
        if (x19 == 0) goto B15;
        if (w8 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B32;
        if (x0 == 0) goto B32;
        return Result();

    B15:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        goto B18;

    B32:
        return Result();

    B27:
        UnresolvedCall();
    }

    public void Setup(MasterMaterialExchangeSummary summary)
    {
        // Generated implementations: 1, 236 bytes total.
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
        if (x20 == 0) goto B23;
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x1 != 0) goto B28;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.SpecialMaterialExchangeHeaderExtension.UpdateExchangeCeilItem);

    B13:
        SpecialMaterialExchangeHeaderExtension.GetCeilItemName(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (x22 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B18;
        if (x0 == 0) goto B23;
        CallIndirect(x9);

    B18:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        MaterialExchangeUtility.GetHasUserCostFrom(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (w8 == 0) goto B25;
        UnresolvedCall();
        TailCall(Sekai.SpecialMaterialExchangeHeaderExtension.UpdateExchangeCeilItem);

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    private void UpdateExchangeCeilItem(MaterialExchangeHeaderCeilItem.ViewData[] data)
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

    B2:
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x19 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;

    B17:
        if (x0 == 0) goto B30;
        // cmp x21, x8
        if (ArmCondition.LT) goto B23;
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x21, x8
        if (ArmCondition.HS) goto B34;
        if (x0 == 0) goto B30;
        MaterialExchangeHeaderCeilItem.Setup(/* … */);
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B17;

    B29:
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        goto B33;

    B32:
        UnresolvedCall();

    B33:

    B34:
        UnresolvedCall();
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override HeaderCategory get_HeaderCategory()
    {
        return Result();
    }

}
