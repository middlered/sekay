// Sekai.VocalCardExchangeCell
namespace Sekai;

class VocalCardExchangeCell
{
    public VocalCardExchangeCell()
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

    private void SetItemName(UserResource resource, ResourceBoxDetail itemData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B20;
        System.String.op_Equality(/* … */);
        if (w8 == 0) goto B13;
        if (x0 == 0) goto B20;
        // cmp w11, w10
        if (ArmCondition.LO) goto B20;
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        UIPartsCardThumbnail.set_Interactable(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B18;
        _ = MasterGameCharacter.FullName;
        System.String.Concat(/* … */);
        goto B17;

    B13:
        if (x0 == 0) goto B20;
        // cmp w11, w10
        if (ArmCondition.LO) goto B20;
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        UIPartsItemThumbnail.set_Interactable(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);

    B17:

    B18:
        if (x0 == 0) goto B20;
        TailJumpIndirect(x3);

    B20:
        UnresolvedCall();
    }

    public void Setup(VocalCardExchangeCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B11;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w9 == 0) goto B13;
        if (x20 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        VocalCardExchangeCell.SetupThumbnail(/* … */);
        VocalCardExchangeCell.SetItemName(/* … */);
        VocalCardExchangeCell.SetupByRemainNum(/* … */);
        VocalCardExchangeCell.SetupCost(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B11:
        return;

    B12:
        UnresolvedCall();

    B13:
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

    private void SetupCost()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B25;
        if (x0 == 0) goto B23;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        goto B19;

    B8:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B19;
        goto B23;

    B10:
        // cmp x21, x9
        if (ArmCondition.GE) goto B21;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        // cmp x21, x9
        if (ArmCondition.HS) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B23;
        MasterMaterialModel.GetIconName(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<ExchangeShopExchangeCostParts.ViewData>(/* … */);
        if (x22 == 0) goto B23;
        ExchangeShopExchangeCostParts.Setup(/* … */);
        if (x8 == 0) goto B23;

    B19:
        // cmp x21, x9
        if (ArmCondition.LT) goto B10;
        goto B24;

    B21:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B8;

    B23:
        UnresolvedCall();

    B24:
        return;

    B25:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        if (w9 == 0) goto B34;
        ExchangeShopExchangeCostParts.ViewData.CreateFreeViewData(/* … */);
        if (x20 == 0) goto B23;
        ExchangeShopExchangeCostParts.Setup(/* … */);
        if (x8 == 0) goto B23;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.GameObject.SetActive);

    B34:
        UnresolvedCall();
    }

    private void SetupThumbnail(UserResource resource)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Destroy(/* … */);

    B10:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Sekai.UIPartsThumbnail.Stretch);

    B12:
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

    public VocalCardExchangeCell.ViewData get_Data()
    {
        return Result();
    }

    public Action<VocalCardExchangeCell> get_OnClick()
    {
        return Result();
    }

    private void set_Data(VocalCardExchangeCell.ViewData value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClick(Action<VocalCardExchangeCell> value)
    {
        TailCall(Unresolved);
    }

}
