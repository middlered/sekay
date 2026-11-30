// Sekai.Mysekai.MysekaiDeliveryCharacterCellGroup
namespace Sekai.Mysekai;

class MysekaiDeliveryCharacterCellGroup
{
    public MysekaiDeliveryCharacterCellGroup()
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

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B15;
        UI.UITextureLoader.Unload(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void HandleClick(int nextSelectCellIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w1, w20
        if (ArmCondition.EQ) goto B18;
        if (x0 == 0) goto B19;
        // cmp w8, w20
        if (ArmCondition.LE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        Mysekai.MysekaiDeliveryCharacterCellGroup.SetItemNameText(/* … */);
        if (x8 == 0) goto B18;
        CallIndirect(x9);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void RegisterCharacterChangeAction(Action<int> action)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B6:
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetEnabled(bool isEnabled)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetItemNameText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(List<MysekaiDeliveryCharacterCell.ViewData> cellViewDataList)
    {
        // Generated implementations: 1, 28 bytes total.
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

    B2:
        if (x21 == 0) goto B47;
        // cmp w8, #3
        if (ArmCondition.LT) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Type.GetTypeFromHandle(/* … */);
        System.String.Format(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Debug.LogError(/* … */);

    B9:
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if (x22 == 0) goto B14;

    B11:
        if (x21 != 0) goto B17;
        goto B47;

    B13:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B47;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w0, #1
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B48;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B19;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        if (x8 == 0) goto B47;
        if (x9 == 0) goto B47;
        // cmp w8, w9
        // cmp w27, #1
        if (ArmCondition.LT) goto B46;

    B33:
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B47;
        Mysekai.MysekaiDeliveryCharacterCell.Setup(/* … */);
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B47;
        if (x22 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        // cmp w22, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w27, w21
        if (ArmCondition.NE) goto B33;

    B46:
        Mysekai.MysekaiDeliveryCharacterCellGroup.SetItemNameText(/* … */);
        return;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateView(List<MysekaiDeliveryCharacterCell.ViewData> cellViewDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        if (x8 == 0) goto B11;
        // cmp w9, w8
        // cmp w23, #1
        if (ArmCondition.LT) goto B10;

    B6:
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        if (x22 == 0) goto B11;
        Mysekai.MysekaiDeliveryCharacterCell.SetMaterialCount(/* … */);
        // cmp w23, w21
        if (ArmCondition.NE) goto B6;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

}
