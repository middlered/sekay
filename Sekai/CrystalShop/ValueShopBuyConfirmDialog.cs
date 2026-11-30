// Sekai.CrystalShop.ValueShopBuyConfirmDialog
namespace Sekai.CrystalShop;

class ValueShopBuyConfirmDialog
{
    public ValueShopBuyConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void OnClickSpecifiedCommercialTransactionLawArticle12()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B7;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        CrystalShop.ShopRewardCell.Setup(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B6;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;
        TailJumpIndirect(x2);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void SetBalloon(ShopBaseItemData.Setting data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterBillingShopItem(/* … */);
        if (x0 == 0) goto B24;
        // cmp w8, #0
        // ccmp w8, #2, #4, ne
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (w8 == 0) goto B12;

    B8:
        if (x0 == 0) goto B24;

    B9:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B12:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.DateTime.ToString(/* … */);
        System.String.Format(/* … */);
        if (x21 == 0) goto B24;
        UIPartsBalloon.set_Message(/* … */);
        if (x0 == 0) goto B24;
        UIPartsBalloon.set_Enable(/* … */);

    B22:
        return;

    B23:
        if (x0 != 0) goto B9;

    B24:
        UnresolvedCall();
    }

    private void SetCellData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x21 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B5:
        if (x20 == 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.UI.ListView.CreateViewItem);

    B10:
        UnresolvedCall();
    }

    public void SetReopen(Action onReopen)
    {
        TailCall(Unresolved);
    }

    public override void Setup(ShopBaseItemData.Setting setting)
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
        if (x19 == 0) goto B61;
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        goto B6;

    B5:

    B6:
        if (x0 == 0) goto B61;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B61;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (w21 == 0) goto B11;
        if (x0 == 0) goto B61;
        UI.CustomTextMesh.SetText(/* … */);
        goto B12;

    B11:

    B12:
        if (x0 == 0) goto B61;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B61;
        UI.CustomTextMesh.SetText(/* … */);
        CrystalShop.ValueShopBuyConfirmDialog.SetCellData(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B61;
        CallIndirect(x9);
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B61;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B61;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if (x0 == 0) goto B61;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B61;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B61;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B61;
        if (x0 == 0) goto B61;
        CallIndirect(x9);
        if (x0 == 0) goto B61;
        // cmp w22, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (x0 == 0) goto B61;
        goto B44;

    B33:
        if (x0 == 0) goto B61;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B61;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B61;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B61;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B60;

    B38:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B61;
        CallIndirect(x9);
        if (x0 == 0) goto B61;

    B44:
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, w9
        if (ArmCondition.GE) goto B52;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B61;
        if (x0 == 0) goto B61;
        CallIndirect(x9);
        if (x0 == 0) goto B61;
        // cmp w22, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B61;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        goto B59;

    B52:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B61;
        if (x0 == 0) goto B61;
        CallIndirect(x9);
        if (x0 == 0) goto B61;
        // cmp w22, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B61;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;

    B59:
        UnityEngine.GameObject.SetActive(/* … */);

    B60:
        CrystalShop.ValueShopBuyConfirmDialog.SetBalloon(/* … */);
        return;

    B61:
        UnresolvedCall();
    }

}
