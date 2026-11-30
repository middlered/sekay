// Sekai.CostumeShopColorCell
namespace Sekai;

class CostumeShopColorCell
{
    public CostumeShopColorCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B10:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    private void SetThumbnail(UserResource userResource)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        CallIndirect(x9);
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(CostumeShopColorCell.ViewData data, TweenRotation newIconMaster, ScreenLayerCostumeShop.ShopMode mode)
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
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B5;
        _ = MasterCostume3DDataModel.Id;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        CostumeShopColorCell.SetThumbnail(/* … */);

    B5:
        if (x0 == 0) goto B7;
        _ = MasterCostume3DDataModel.Id;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        CostumeShopColorCell.SetThumbnail(/* … */);

    B7:
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (x23 == 0) goto B28;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B28;
        _ = MasterCostume3DDataModel.ColorName;
        if (x22 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B21;
        if (w21 != 0) goto B22;
        CostumeShopColorCell.SetupBuy(/* … */);
        goto B22;

    B21:
        CostumeShopColorCell.SetupTryOn(/* … */);

    B22:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B28;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B28;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    private void SetupBuy(CostumeShopColorCell.ViewData data)
    {
        if (x1 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UserCostume3DShopItem.Status;
        if (w0 == 0) goto B7;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B12;
        // cmp w0, #2
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B19;
        goto B9;

    B7:
        if (x0 == 0) goto B19;

    B9:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        goto B16;

    B12:
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;

    B16:
        UnityEngine.Behaviour.set_enabled(/* … */);

    B17:
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        UnresolvedCall();
    }

    private void SetupTryOn(CostumeShopColorCell.ViewData data)
    {
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UserCostume3DShopItem.Status;
        if (x0 == 0) goto B7;
        // cmp w8, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    public CostumeShopColorCell.ViewData get_Data()
    {
        return Result();
    }

    public bool get_IsLock()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public bool get_IsNew()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public bool get_IsSelected()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public bool get_IsSoldOut()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public bool get_IsUnrelease()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public Action<CostumeShopColorCell> get_OnClickItem()
    {
        return Result();
    }

    public void set_IsLock(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void set_IsNew(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void set_IsSelected(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void set_IsSoldOut(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void set_IsUnrelease(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void set_IsUseButton(bool value)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B2:
        UnresolvedCall();
    }

    public void set_OnClickItem(Action<CostumeShopColorCell> value)
    {
        TailCall(Unresolved);
    }

}
