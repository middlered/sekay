// Sekai.CostumeShopCell
namespace Sekai;

class CostumeShopCell
{
    public CostumeShopCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private SaleStatus GetCostumeStatus()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        if (x9 == 0) goto B18;
        // cmp w8, w9
        if (ArmCondition.NE) goto B19;
        return Result();

    B19:
        CostumeShopCell.ViewData.IsAlreadyMade(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        return Result();

    B15:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UserCostume3DShopItem.Status;
        // cmp w0, #2
        return Result();

    B18:
        UnresolvedCall();
    }

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B7;
        TailJumpIndirect(x3);

    B6:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnLongPress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        ReleaseConditionUtility.IsClear(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        TailCall(Sekai.LiveCostumeInfoDialog.Setup);

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x8 == 0) goto B15;
        TailJumpIndirect(x3);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void Setup(CostumeShopCell.ViewData data, TweenRotation newIconMaster, ScreenLayerCostumeShop.ShopMode shopMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x21 == 0) goto B20;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CostumeUtility.GetCostumeShopMainItem(/* … */);
        if (x0 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B20;
        UIPartsThumbnail.SetSizeDelta(/* … */);
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B13;
        if (w20 != 0) goto B14;
        CostumeShopCell.SetupLabelBuyMode(/* … */);
        goto B14;

    B13:
        CostumeShopCell.SetupLabelTryOnMode(/* … */);

    B14:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B20;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B20;
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

    private void SetupLabelBuyMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B39:
        CostumeShopCell.GetCostumeStatus(/* … */);
        // cmp w8, #1
        if (ArmCondition.GT) goto B45;
        if (w8 == 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.NE) goto B49;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        goto B30;

    B45:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B52;
        // cmp w8, #2
        if (ArmCondition.NE) goto B49;
        if (x0 == 0) goto B38;
        goto B23;

    B49:
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        UI.CustomImage.SetActive(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B11:
        if (w8 == 0) goto B36;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        goto B31;

    B51:
        if (x0 == 0) goto B38;

    B23:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B29;
        goto B38;

    B52:
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B38;

    B29:

    B30:
        UI.CustomImage.SetActive(/* … */);

    B31:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B38;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B38:
        UnresolvedCall();
    }

    private void SetupLabelTryOnMode()
    {
        CostumeShopCell.GetCostumeStatus(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        // cmp w20, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        // cmp w20, #1
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public CostumeShopCell.ViewData get_Data()
    {
        return Result();
    }

    private bool get_IsLock()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public Action<CostumeShopCell> get_OnClickItem()
    {
        return Result();
    }

    public Action<CostumeShopCell> get_OnPurchase()
    {
        return Result();
    }

    public Action<CostumeShopCell.ViewData> get_OnShowReleaseConditions()
    {
        return Result();
    }

    private void set_IsLock(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_IsNew(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_IsSoldOut(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void set_IsUnrelease(bool value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void set_OnClickItem(Action<CostumeShopCell> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPurchase(Action<CostumeShopCell> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnShowReleaseConditions(Action<CostumeShopCell.ViewData> value)
    {
        TailCall(Unresolved);
    }

}
