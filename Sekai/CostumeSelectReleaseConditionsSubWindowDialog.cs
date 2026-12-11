// Sekai.CostumeSelectReleaseConditionsSubWindowDialog
namespace Sekai;

class CostumeSelectReleaseConditionsSubWindowDialog
{
    public CostumeSelectReleaseConditionsSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected void OnClickGoShopButton()
    {
        if (x0 == 0) goto B3;
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.CostumeSelectReleaseConditionsSubWindowDialog.TransitionCostumeShop);

    B3:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #1
        if (ArmCondition.NE) goto B7;
        CostumeSelectReleaseConditionsSubWindowDialog.TransitionCostumeShop(/* … */);

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public void Setup(UserResource userResource, CostumeSelectCell.ViewData viewData, UnitType selectUnitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x23 == 0) goto B12;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CostumeUtility.GetReleaseConditionText(/* … */);
        if (w21 == 0) goto B7;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B8;

    B7:

    B8:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        _ = TMPro.TMP_Text.rectTransform;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        CostumeSelectReleaseConditionsSubWindowDialog.SetupButton(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = MasterReleaseCondition.ReleaseConditionType;
        if (x20 == 0) goto B10;
        // cmp w0, #5
        goto B9;

    B5:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UserCostume3DStatus.Status;
        if (x20 == 0) goto B10;
        // cmp w0, #1

    B9:
        UI.CustomButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B10:
        UnresolvedCall();
    }

    public void SetupHairWarning(UserResource userResource, CostumeSelectCell.ViewData viewData, UnitType selectUnitType)
    {
        // Generated implementations: 1, 68 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (w22 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B6;

    B5:

    B6:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterCardCostume3DList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B19;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B19;
        _ = MasterGameCharacter.FullName;
        System.String.Format(/* … */);
        if (x21 == 0) goto B19;
        CallIndirect(x9);

    B17:
        if (x0 == 0) goto B19;
        _ = TMPro.TMP_Text.rectTransform;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        CostumeSelectReleaseConditionsSubWindowDialog.SetupButton(/* … */);
        return;

    B19:
        UnresolvedCall();
    }

    private void TransitionCostumeShop()
    {
        // Generated implementations: 2, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B40;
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

    B40:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterShopMap(/* … */);
        if (x0 == 0) goto B42;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B42;
        if (w9 == 0) goto B44;
        if (x20 != 0) goto B37;
        goto B34;

    B42:
        if (x19 != 0) goto B45;
        goto B30;

    B44:
        UnresolvedCall();
        if (x20 != 0) goto B37;

    B34:
        if (w10 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B30;

    B45:
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.ChangeUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Utility.ScreenUtility.RunWhenHomeActiveAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B19:
        if (x8 == 0) goto B50;
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B51;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B21:
        if (w8 == 0) goto B48;

    B51:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        CP.LogUtility.LogError(/* … */);
        return;

    B30:
        UnresolvedCall();
    }

}
