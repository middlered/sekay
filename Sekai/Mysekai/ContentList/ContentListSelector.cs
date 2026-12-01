// Sekai.Mysekai.ContentList.ContentListSelector
namespace Sekai.Mysekai.ContentList;

class ContentListSelector
{
    public ContentListSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected int CalcColumnCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B37;
        if (x9 == 0) goto B5;

    B5:
        // cmp w9, w10
        if (ArmCondition.HS) goto B38;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B37;
        // cmp x9, x8
        if (ArmCondition.NE) goto B37;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B37;
        if (x9 == 0) goto B13;

    B13:
        // cmp w9, w10
        if (ArmCondition.HS) goto B38;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = UnityEngine.RectOffset.left;
        if (x8 == 0) goto B37;
        if (x9 == 0) goto B20;

    B20:
        // cmp w9, w10
        if (ArmCondition.HS) goto B38;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = UnityEngine.RectOffset.right;
        if (x8 == 0) goto B37;
        if (x9 == 0) goto B27;

    B27:
        // cmp w9, w10
        if (ArmCondition.HS) goto B38;
        if (x0 == 0) goto B37;
        CallIndirect(x9);
        if (x8 == 0) goto B37;
        if (x9 == 0) goto B32;

    B32:
        // cmp w9, w10
        if (ArmCondition.HS) goto B38;
        if (x0 == 0) goto B37;
        CallIndirect(x9);
        // fcmp s1, s8
        if (ArmCondition.HI) goto B36;

    B35:
        // fcmp s1, s8
        if (ArmCondition.LS) goto B35;

    B36:
        return Result();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x21 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x20 == 0) goto B8;
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.Extensions.TransformExtensions.DestroyAllChildren);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ExcutePickCell(int index, Action<ListViewItem, int> onExcutePickCell)
    {
        if (x21 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w22, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected T GetContentList<T>(ContentListType type)
    {
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.ContentListSelector.<>c__DisplayClass22_0<object>>(/* … */);
        if (x20 == 0) goto B8;

    B9:
        if (x8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x22 == 0) goto B13;
        System.Linq.Enumerable.OfTypeIterator<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.ContentList.ContentListSelector.<>c__DisplayClass22_0<object>>(/* … */);
        if (x20 != 0) goto B9;

    B8:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        System.Linq.Error.ArgumentNull(/* … */);
        UnresolvedCall();
    }

    protected void Initialize(ContentListType[] tabGroupTypes)
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B87;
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

    B87:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x19 == 0) goto B84;
        // cmp w8, #1
        if (ArmCondition.LT) goto B83;

    B6:
        if (x0 == 0) goto B84;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B6;
        goto B83;

    B9:
        UnresolvedCall();
        if (x20 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B84;
        // cmp w8, #1
        if (ArmCondition.LT) goto B59;

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp w24, w8
        if (ArmCondition.HS) goto B85;
        if (x25 == 0) goto B84;
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B35;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x28 == 0) goto B84;
        // cmp w24, w8
        if (ArmCondition.HS) goto B85;
        UnresolvedCall();
        if (x8 == 0) goto B84;
        // cmp w24, w9
        if (ArmCondition.HS) goto B85;
        if (x8 == 0) goto B84;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Mysekai.MysekaiUtility.GetContentListTabWordingKey(/* … */);
        if (x26 == 0) goto B84;
        UI.CustomTextMesh.SetWordingKey(/* … */);
        if (x8 == 0) goto B84;
        // cmp w24, w9
        if (ArmCondition.HS) goto B85;
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B84;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B84;
        UnityEngine.GameObject.SetActive(/* … */);

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<UIPartsSelectorCell.ViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B86;
        // cmp w24, w8
        if (ArmCondition.HS) goto B85;
        UnresolvedCall();
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B44;
        if (x26 == 0) goto B84;
        if (x25 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B42:
        // cmp w24, w8
        if (ArmCondition.HS) goto B85;
        UnresolvedCall();
        goto B55;

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B84;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x28 == 0) goto B84;
        if (x0 == 0) goto B50;
        UnresolvedCall();
        if (x0 == 0) goto B86;

    B50:
        // cmp w24, w8
        if (ArmCondition.HS) goto B85;
        UnresolvedCall();
        if (x8 == 0) goto B84;
        // cmp w24, w9
        if (ArmCondition.HS) goto B85;
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B55:
        if (x8 == 0) goto B84;
        // cmp w24, w9
        if (ArmCondition.HS) goto B85;
        CallIndirect(x9);
        if (x25 == 0) goto B84;
        CallIndirect(x9);
        // cmp w24, w8
        if (ArmCondition.LT) goto B13;

    B59:
        if (w8 == 0) goto B62;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B63;
        goto B66;

    B62:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B66;

    B63:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B84;
        UnresolvedCall();
        if (x0 == 0) goto B84;
        UI.UIPartsTabGroup.Setup(/* … */);

    B66:
        if (x8 == 0) goto B84;
        if (x0 == 0) goto B70;
        // cmp w9, w8
        if (ArmCondition.GE) goto B94;
        goto B96;

    B70:
        // cmp w9, w8
        if (ArmCondition.LT) goto B96;

    B94:
        if (w9 == 0) goto B97;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 != 0) goto B98;

    B96:
        if (x0 == 0) goto B79;

    B74:
        if (x8 != 0) goto B80;
        goto B84;

    B97:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B96;

    B98:
        if (x0 == 0) goto B84;
        UI.UIPartsTabGroup.SetSelectedIndexWithoutCallback(/* … */);
        if (x0 != 0) goto B74;

    B79:
        if (x8 == 0) goto B84;

    B80:
        // cmp w9, w10
        if (ArmCondition.HS) goto B85;
        if (x0 == 0) goto B84;
        CallIndirect(x9);

    B83:
        return;

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeContentList(ContentListBase contentList)
    {
        CallIndirect(x9);
        if (x19 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    protected virtual void OnSelectorCell(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        goto B5;

    B28:
        CallIndirect(x8);
        if (x8 == 0) goto B26;

    B5:
        // cmp x22, x9
        if (ArmCondition.GE) goto B11;
        // cmp x23, x22
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B26;
        goto B28;

    B9:
        if (x0 == 0) goto B26;
        goto B28;

    B11:
        if (x9 == 0) goto B13;
        CallIndirect(x8);
        if (x8 == 0) goto B20;

    B13:
        if (x9 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B17;
        goto B27;

    B16:
        // cmp w11, w10
        if (ArmCondition.HS) goto B27;

    B17:
        if (x19 == 0) goto B20;
        // cmp w14, w13
        if (ArmCondition.LO) goto B20;
        // cmp x12, x11
        if (ArmCondition.EQ) goto B21;

    B20:
        return;

    B21:
        if (x9 == 0) goto B23;

    B23:
        // cmp w9, w10
        if (ArmCondition.HS) goto B27;
        if (x8 == 0) goto B26;
        // cmp w8, #0x14
        Mysekai.ContentList.CraftContentList.SetFixtureFilterToggleActive(/* … */);
        Mysekai.ContentList.CraftContentList.UpdateCells(/* … */);
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    protected virtual void PreInitializeContentList(ContentListBase contentList)
    {
        return;
    }

    public virtual void SetOnSearch(Action onSearch)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    protected void SetTabCellHorizontalFitUnconstrained()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B7;

    B5:
        UnityEngine.UI.ContentSizeFitter.set_horizontalFit(/* … */);

    B6:
        // cmp x22, x8
        if (ArmCondition.GE) goto B20;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B11:
        if (x20 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w9 == 0) goto B17;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B18;

    B16:
        UnresolvedCall();
        if (w9 != 0) goto B14;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B18:
        if (x0 != 0) goto B5;

    B19:
        UnresolvedCall();

    B20:
        return;
    }

    public void SetTabClickSe(string seName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.UIPartsTabGroup.SetClickSe);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public virtual void Setup(ContentListType[] tabGroupTypes, Action<ContentListBase, object, int> selectContent, bool isCalcColumnCount = true, Action onSelectNull, Action onSelectGenreTab)
    {
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ContentList.ContentListSelector.Initialize(/* … */);
        if (x22 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B14;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.LT) goto B3;

    B5:
        if (w20 == 0) goto B13;
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B9;

    B9:
        // cmp w9, w10
        if (ArmCondition.HS) goto B15;
        if (x8 == 0) goto B14;
        Mysekai.ContentList.ContentListSelector.CalcColumnCount(/* … */);
        if (x20 == 0) goto B14;

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void UpdateCellDataListAll()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void UpdateListViewAll()
    {
        if (x19 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public Action<int> get_OnSelectContentType()
    {
        return Result();
    }

    public ContentListBase get_SelectList()
    {
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B3;

    B3:
        // cmp w9, w10
        if (ArmCondition.HS) goto B9;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public ContentListType get_SelectTagGroupType()
    {
        if (x9 == 0) goto B2;

    B2:
        if (x8 == 0) goto B5;
        // cmp w9, w10
        if (ArmCondition.HS) goto B6;
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public ContentListType[] get_TabGroupTypes()
    {
        return Result();
    }

    public void set_OnSelectContentType(Action<int> value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
