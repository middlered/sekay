// Sekai.Mysekai.MysekaiConvertFurnitureItemSelectView
namespace Sekai.Mysekai;

class MysekaiConvertFurnitureItemSelectView
{
    public MysekaiConvertFurnitureItemSelectView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        UnresolvedCall();
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private IEnumerable<IMysekaiConvertItemModel> GetValidConvertItemModels()
    {
        // Generated implementations: 1, 8 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B65;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B60;
        goto B12;

    B11:
        if (x21 == 0) goto B60;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x21 == 0) goto B62;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B61;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x19 == 0) goto B63;
        UnresolvedCall();
        goto B11;

    B43:
        if (x21 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x20 != 0) goto B66;
        if (w8 == 0) goto B55;
        if (x20 != 0) goto B59;
        goto B56;

    B55:
        UnresolvedCall();
        if (x20 != 0) goto B59;

    B56:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B59:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B60:
        UnresolvedCall();
        goto B64;

    B61:
        UnresolvedCall();
        goto B64;

    B62:
        UnresolvedCall();
        goto B64;

    B63:
        UnresolvedCall();

    B64:

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B44;
        goto B51;

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

    private void OnSelectTab(UIPartsLeftTabListCellBase.ViewData viewData)
    {
        if (x1 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectView.Refresh);

    B5:
        UnresolvedCall();
    }

    private void OnSelectedConvertItem(IMysekaiConvertItemModel convertItemModel)
    {
        UnresolvedCall();
        Mysekai.MysekaiConvertFurnitureItemSelectView.GetValidConvertItemModels(/* … */);
        Mysekai.MysekaiConvertFurnitureItemSelectView.RefreshListView(/* … */);
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectView.RefreshItemDetailView);
    }

    private void OnStartConvert()
    {
        if (x2 == 0) goto B6;
        if (x8 == 0) goto B6;
        CallIndirect(x9);

    B6:
        return;
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.MysekaiConvertFurnitureItemSelectView.GetValidConvertItemModels(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiConvertFurnitureItemSelectView.RefreshListView(/* … */);
        Mysekai.MysekaiConvertFurnitureItemSelectView.RefreshItemDetailView(/* … */);
        return;
    }

    private void RefreshItemDetailView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Mysekai.MysekaiConvertUtility.CreateItemSelectDetailViewModel(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiConvertFurnitureItemSelectDetailView.Setup);

    B4:
        UnresolvedCall();
    }

    private void RefreshListView(IEnumerable<IMysekaiConvertItemModel> convertItemModels, bool resetContentPosition = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiConvertUtility.CreateItemSelectListCellDataList(/* … */);
        if (x20 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        Mysekai.MysekaiConvertFurnitureItemSelectListView.SetupScroller(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    private void RefreshSelectedConvertItemModel(IEnumerable<IMysekaiConvertItemModel> convertItemModels)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    public void Setup(int convertSlotId, Action<int, IMysekaiConvertItemModel> onConvertStart)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Mysekai.MysekaiConvertUtility.CreateItemSelectTabListCellDataList(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B7:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B11;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        Mysekai.MysekaiConvertUtility.CreateMysekaiConvertItemModels(/* … */);
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_interactable(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B4:
        UnresolvedCall();
    }

}
