// Sekai.CrystalShop.SelectCostumeColorDialog
namespace Sekai.CrystalShop;

class SelectCostumeColorDialog
{
    public SelectCostumeColorDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void InitSelectIndex(int value)
    {
        CrystalShop.SelectCostumeColorDialog.UpdateToggle(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.ListView.SetContentFirstIndex);

    B2:
        UnresolvedCall();
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        if (x19 == 0) goto B10;
        // cmp w10, w8
        if (ArmCondition.LO) goto B16;
        // cmp x9, x1
        if (ArmCondition.NE) goto B16;
        // cmp w10, w8
        if (ArmCondition.LO) goto B16;
        // cmp x8, x1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        if (x0 != 0) goto B11;
        goto B15;

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B11:
        if (x19 == 0) goto B15;
        // cmp w8, w9
        CrystalShop.SelectCostumeColorCell.Setup(/* … */);
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B15;
        TailCall(Unresolved);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x9, x1
        if (ArmCondition.NE) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void ResetListViewContentPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B4:
        UnresolvedCall();
    }

    private void SetCellData()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B5:
        if (x20 == 0) goto B32;
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B32;
        UI.ListView.SetContentPosition(/* … */);
        CrystalShop.SelectCostumeColorDialog.UpdateToggle(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B30;
        if (x8 == 0) goto B28;
        if (w8 == 0) goto B26;
        CrystalShop.SelectCostumeColorDialog.UpdateToggle(/* … */);
        goto B15;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();
        goto B31;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Setup(ShopBaseItemData.Setting setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        UnresolvedCall();
        CrystalShop.SelectCostumeColorDialog.SetCellData(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w8, #2
        if (ArmCondition.LE) goto B8;
        return;

    B8:
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B14;
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B14:
        UnresolvedCall();
    }

    private void UpdateToggle(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B16;
        // cmp w8, w19
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
        goto B17;

    B16:
        UnresolvedCall();

    B17:

    B18:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public ShopBaseItemData.Setting get_BuyItemData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
    }

    public int get_SelectIndex()
    {
        return Result();
    }

    public void set_SelectIndex(int value)
    {
        TailCall(Sekai.CrystalShop.SelectCostumeColorDialog.UpdateToggle);
    }

}
