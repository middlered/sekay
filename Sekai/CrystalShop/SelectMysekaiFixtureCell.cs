// Sekai.CrystalShop.SelectMysekaiFixtureCell
namespace Sekai.CrystalShop;

class SelectMysekaiFixtureCell
{
    public SelectMysekaiFixtureCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void DeactivateGameObjects(GameObject[] gameObjects)
    {
        if (x1 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void DeactivateIcons(UIPartsIcon[] icons)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private string GetSizeText(string assetbundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (x19 == 0) goto B7;

    B3:
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        System.String.Contains(/* … */);
        // cmp w0, #0

    B9:
        System.Enum.ToString(/* … */);
        return Result();
    }

    private SelectMysekaiFixtureCell.SizeType GetSizeType(string assetbundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        System.String.Contains(/* … */);
        // cmp w0, #0
        return Result();

    B6:
        UnresolvedCall();
    }

    public virtual void Initialize()
    {
        return;
    }

    private void ResetAllIcons()
    {
        if (x20 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B3:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B3;

    B6:
        if (x20 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B9:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B9;

    B12:
        if (x20 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B15:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B15;

    B17:
        if (x19 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B20:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x20, x8
        if (ArmCondition.LT) goto B20;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void SetToggleIsOn(bool isOn)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.Toggle.set_isOn);

    B5:
        UnresolvedCall();
    }

    public void Setup(ShopBaseItemData.Setting data, int index, bool isSelected, Action onPointerClickAction)
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x8 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        CrystalShop.SelectMysekaiFixtureCell.ResetAllIcons(/* … */);
        if (x20 == 0) goto B25;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterBillingShopItemGroup(/* … */);
        if (x0 == 0) goto B25;
        _ = MasterBillingShopItemGroup.GetMasterBillingShopItems;
        if (x0 == 0) goto B25;
        // cmp w8, w22
        if (ArmCondition.LS) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterMysekaiLiveMissionRewardGameCharacter(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x25 != 0) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        CrystalShop.SelectMysekaiFixtureCell.SetupIcons(/* … */);
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        CrystalShop.SelectMysekaiFixtureCell.SetupItemText(/* … */);
        CrystalShop.SelectMysekaiFixtureCell.SetupPrices(/* … */);
        if (x21 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        // cmp w8, #2
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    private void SetupIcons(MasterBillingShopItem item, ResourceBoxDetail[] details)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B24;
        if (x0 == 0) goto B24;
        // cmp w21, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B24;
        // cmp w21, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B24;
        // cmp w21, #1
        if (x23 == 0) goto B35;
        // cmp w8, #1
        if (x26 == 0) goto B36;
        if (ArmCondition.LT) goto B23;
        goto B31;

    B9:
        UnityEngine.GameObject.SetActive(/* … */);

    B30:
        // cmp w27, w8
        if (ArmCondition.GE) goto B23;

    B31:
        // cmp w27, w8
        if (ArmCondition.GE) goto B23;
        if (x20 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UIPartsIcon.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B30;
        // cmp w27, w8
        if (ArmCondition.GE) goto B30;
        // cmp w27, w8
        if (ArmCondition.GE) goto B30;
        if (x0 != 0) goto B9;
        goto B24;

    B35:
        // cmp w8, #0
        if (ArmCondition.GT) goto B24;

    B23:
        return;

    B36:
        if (ArmCondition.LT) goto B23;

    B38:
        // cmp w26, w8
        if (ArmCondition.GE) goto B23;
        if (x20 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UIPartsIcon.Setup(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B24;
        // cmp w26, w8
        if (ArmCondition.LT) goto B38;
        goto B23;

    B24:
        UnresolvedCall();
    }

    private void SetupItemText(MasterBillingShopItem item, ResourceBoxDetail[] details, int otherFixtureCount)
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
        if (x22 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B21;
        CallIndirect(x9);
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B21;
        CallIndirect(x9);
        return;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B21;
        if (w8 == 0) goto B22;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMysekaiBlueprint(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B21;
        CrystalShop.SelectMysekaiFixtureCell.GetSizeText(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x20 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        TailJumpIndirect(x3);

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void SetupPrices(ShopBaseItemData.Setting data, ShopBaseItemData.Setting detailSetting)
    {
        if (x2 == 0) goto B5;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B5;
        CrystalShop.ShopConfirmDialogPriceParts.Setup(/* … */);
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B5;
        if (x21 == 0) goto B5;
        CrystalShop.ShopConfirmDialogPriceParts.Setup(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

}
