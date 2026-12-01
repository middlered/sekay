// Sekai.CostumeShopDetailDialog
namespace Sekai;

class CostumeShopDetailDialog
{
    public CostumeShopDetailDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    private void ClearItems()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        UnityEngine.Object.Destroy(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x19 == 0) goto B22;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);
        goto B20;

    B19:

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LoadItems()
    {
        if ((w8 & (1UL << 0)) != 0) goto B60;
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

    B60:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B25;
        if (x26 == 0) goto B26;
        // cmp w8, #1
        if (x20 == 0) goto B27;
        if (ArmCondition.LT) goto B64;

    B8:
        if (x8 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        // cmp w28, w8
        if (ArmCondition.LT) goto B8;

    B64:
        // cmp w23, #1
        if (ArmCondition.LT) goto B19;

    B12:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B22;
        UserResourcePriceCell.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B17:
        if (x0 == 0) goto B23;
        UnresolvedCall();
        // cmp w23, w21
        if (ArmCondition.NE) goto B12;

    B19:
        return;

    B20:
        UnresolvedCall();
        goto B71;

    B21:
        UnresolvedCall();
        goto B71;

    B22:
        UnresolvedCall();
        goto B71;

    B23:
        UnresolvedCall();
        goto B71;

    B24:
        UnresolvedCall();
        goto B71;

    B25:
        UnresolvedCall();
        goto B71;

    B26:
        UnresolvedCall();
        goto B71;

    B27:
        if (ArmCondition.LT) goto B30;
        if (x8 != 0) goto B31;

    B29:
        UnresolvedCall();
        goto B71;

    B30:
        UnresolvedCall();
        goto B71;

    B31:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        goto B71;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        CP.LogUtility.LogException(/* … */);
        goto B19;

    B70:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B10;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.ShowNetworkIndicatorScreen(/* … */);

    B10:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<PostUserCostume3DShopAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B14;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void OnFinishedPostUserCostumeShopAPI(APICore<EmptyRequest, UserCostume3DShopResponse> apiCore)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        // cmp w8, #0x12
        if (ArmCondition.EQ) goto B14;
        if (w8 == 0) goto B11;

    B5:
        _ = ScreenManager.ExistsInstance;
        if (w0 == 0) goto B12;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.ScreenManager.ReleaseNetworkIndicatorScreen);

    B14:
        CP.SystemUtility.SafeCallback(/* … */);
        CallIndirect(x9);
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        _ = ScreenManager.ExistsInstance;
        if (w0 != 0) goto B6;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void Setup(CostumeShopColorCell.ViewData viewData, Texture texture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        CostumeShopDetailDialog.UpdateItemInfo(/* … */);
        CostumeShopDetailDialog.LoadItems(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private void UpdateItemInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B21;
        if (w20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x8 == 0) goto B21;

    B6:
        if (x9 == 0) goto B21;
        if (w20 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x8 == 0) goto B21;

    B9:
        if (x0 == 0) goto B21;
        _ = MasterCostume3DDataModel.Name;
        if (x20 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = MasterCostume3DDataModel.ColorName;
        if (x20 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = MasterGameCharacter.FullName;
        if (x19 == 0) goto B21;
        TailJumpIndirect(x3);

    B21:
        UnresolvedCall();
    }

}
