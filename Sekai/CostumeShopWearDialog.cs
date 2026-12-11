// Sekai.CostumeShopWearDialog
namespace Sekai;

class CostumeShopWearDialog
{
    public CostumeShopWearDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    protected override void OnClickOK()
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UserDataManager.GetCharacterCostume3D(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<UserCharacterCostume3DRequest>(/* … */);
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B25;
        if (x20 == 0) goto B25;
        // cmp w10, #0
        // cmp w10, #0
        if (x8 == 0) goto B25;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PutUserCharacterCostume3DAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B25;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B12:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (w8 == 0) goto B23;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B25;
        TailJumpIndirect(x2);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B25:
        UnresolvedCall();
    }

    private void OnFinishAPI(APICore<UserCharacterCostume3DRequest, SuiteUserCommonResponse> apiCore)
    {
        if (x1 == 0) goto B15;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B14;
        CP.SystemUtility.SafeCallback(/* … */);
        TailJumpIndirect(x2);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void Setup(CostumeShopColorCell.ViewData viewData, UnitType unitType)
    {
        UnresolvedCall();
        TailCall(Sekai.CostumeShopWearDialog.UpdateItemInfo);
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
