// Sekai.CrystalShop.ValueShopBuyConfirmDialog
namespace Sekai.CrystalShop;

class ValueShopBuyConfirmDialog
{
    public ValueShopBuyConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private string FormatAnnotationText(string originalText, out bool isNewlineAdded)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        goto B13;

    B4:
        if (x19 == 0) goto B14;

    B6:

    B7:
        // cmp w23, w28
        if (ArmCondition.GT) goto B11;
        System.String.Substring(/* … */);
        if (x24 == 0) goto B14;
        TMPro.TMP_Text.GetPreferredValues(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LT) goto B7;
        goto B6;

    B11:
        if ((w22 & (1UL << 31)) != 0) goto B13;
        System.String.Substring(/* … */);
        System.String.Substring(/* … */);
        TailCall(System.String.Concat);

    B13:
        return Result();

    B14:
        UnresolvedCall();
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
        if (w8 == 0) goto B26;

    B8:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;

    B10:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B26:
        if (x9 == 0) goto B30;
        if (x8 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        System.DateTime.ToString(/* … */);
        System.String.Format(/* … */);
        if (x20 == 0) goto B24;
        UIPartsBalloon.set_Message(/* … */);
        if (x0 == 0) goto B24;
        UIPartsBalloon.set_Enable(/* … */);

    B22:
        return;

    B30:
        if (x8 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B10;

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
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B62:
        UnresolvedCall();
        if (x19 == 0) goto B61;
        // cmp w8, #0xa
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B66;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (x0 != 0) goto B7;
        goto B61;

    B66:
        if (x0 == 0) goto B61;

    B7:
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B61;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (w21 == 0) goto B80;
        if (x0 == 0) goto B61;
        TMPro.TMP_Text.set_fontSizeMax(/* … */);
        CrystalShop.ValueShopBuyConfirmDialog.FormatAnnotationText(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B61;
        TMPro.TMP_Text.set_fontSizeMax(/* … */);

    B9:
        if (x0 == 0) goto B61;
        UI.CustomTextMesh.SetText(/* … */);
        goto B81;

    B80:

    B81:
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
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B61;
        UnityEngine.GameObject.SetActive(/* … */);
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
        if (x0 != 0) goto B58;
        goto B61;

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
        goto B76;

    B52:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B61;
        if (x0 == 0) goto B61;
        CallIndirect(x9);
        if (x0 == 0) goto B61;
        // cmp w22, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B61;

    B58:

    B76:
        UnityEngine.Behaviour.set_enabled(/* … */);
        CrystalShop.ValueShopBuyConfirmDialog.SetBalloon(/* … */);
        return;

    B61:
        UnresolvedCall();
    }

}
