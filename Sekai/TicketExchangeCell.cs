// Sekai.TicketExchangeCell
namespace Sekai;

class TicketExchangeCell
{
    public TicketExchangeCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    private void SetItemName(string displayName)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    private void SetThumbnailSize(Vector3 size)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localScale);

    B5:
        UnresolvedCall();
    }

    public void Setup(TicketExchangeCell.ViewData data, string iconName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B18;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (w9 == 0) goto B26;
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        TicketExchangeCell.SetupThumbnail(/* … */);
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B25;
        CallIndirect(x9);
        TicketExchangeCell.SetupByRemainNum(/* … */);
        TicketExchangeCell.SetupCost(/* … */);
        if (x8 == 0) goto B25;
        // cmp w9, #1
        if (ArmCondition.NE) goto B29;
        goto B30;

    B18:
        return;

    B29:

    B30:
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        // cmp x8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    private void SetupByRemainNum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B25;
        if (w9 == 0) goto B17;
        if (x8 == 0) goto B25;
        if (w8 == 0) goto B21;
        if (x0 == 0) goto B25;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B25;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B25;
        CallIndirect(x9);
        return;

    B17:
        if (x0 == 0) goto B25;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 != 0) goto B24;
        goto B25;

    B21:
        if (x0 == 0) goto B25;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B25;

    B24:
        TailCall(UnityEngine.GameObject.SetActive);

    B25:
        UnresolvedCall();
    }

    private void SetupCost(string iconName)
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
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<ExchangeShopExchangeCostParts.ViewData>(/* … */);
        goto B16;

    B8:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B10:
        if (w8 == 0) goto B20;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        ExchangeShopExchangeCostParts.ViewData.CreateFreeViewData(/* … */);

    B16:
        if (x0 == 0) goto B21;
        ExchangeShopExchangeCostParts.Setup(/* … */);
        return;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B20:
        UnresolvedCall();
        goto B11;

    B21:
        UnresolvedCall();
    }

    private void SetupThumbnail(UserResource resource, string thumbnailAssetBundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B4:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        goto B18;

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B27;
        UnityEngine.Object.Destroy(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B10:
        if (x0 != 0) goto B14;
        goto B24;

    B27:
        UnresolvedCall();
        UnityEngine.Object.Destroy(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B14:
        UnityEngine.Transform.set_localScale(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleNames.GetMaterialExchangeThumbnailName(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);

    B18:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UIPartsThumbnail.Stretch(/* … */);
        if (x0 == 0) goto B33;
        // cmp w11, w10
        if (ArmCondition.LO) goto B33;
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        UIPartsCardThumbnail.SetMemorialEffect(/* … */);

    B33:
        if (x20 == 0) goto B24;
        _ = UserResource.ResourceType;
        // cmp w0, #9
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B24;
        TailCall(UnityEngine.Transform.set_localScale);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    private void SoldOut(bool isSoldOut)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public TicketExchangeCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<TicketExchangeCell> get_OnClick()
    {
        return Result();
    }

    private void set_Data(TicketExchangeCell.ViewData value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClick(Action<TicketExchangeCell> value)
    {
        TailCall(Unresolved);
    }

}
