// Sekai.DeckCostumeCell
namespace Sekai;

class DeckCostumeCell
{
    public DeckCostumeCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UserCharacterCostume3D GetUserCharacterLiveCostume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B26;
        if (x8 == 0) goto B17;
        if (w9 == 0) goto B17;
        if (w8 == 0) goto B17;
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        MVOnlyDeckCacheData.GetMVOnlyDeckFixCostumeUnitType(/* … */);
        if (x0 == 0) goto B52;
        DeckCostumeCell.CellData.IsCostumeLock(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x0 == 0) goto B52;
        DeckCostumeCell.CellData.IsCostumeAndCharacterValid(/* … */);
        if (w0 == 0) goto B33;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;

    B15:
        if (x0 == 0) goto B52;
        TailCall(Sekai.UserDataManager.GetCharacterCostume3D);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B52;
        ScreenManager.IsInstantiatedScreen(/* … */);
        if (w0 == 0) goto B28;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B52;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B52;
        ScreenLayerLiveCostumeSelect.GetIgnoreFixCostumeAPI(/* … */);
        goto B29;

    B26:

    B27:
        return Result();

    B28:

    B29:
        if (x8 == 0) goto B52;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        TailCall(Sekai.CostumeUtility.GetWearingCostumeFromCard);

    B33:
        if (x0 == 0) goto B52;
        _ = MVOnlyDeckFixCostumeLocalData.IsValid;
        if (w0 == 0) goto B47;
        if (x0 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        // cmp w10, w9
        if (ArmCondition.NE) goto B48;
        _ = MVOnlyDeckFixCostumeLocalData.IsValid;
        if (w0 == 0) goto B44;
        if (x9 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x10 == 0) goto B52;
        // cmp w9, w10
        if (ArmCondition.EQ) goto B48;

    B44:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B52;
        if (x8 != 0) goto B15;
        goto B52;

    B47:
        if (x8 == 0) goto B52;

    B48:
        if (x8 == 0) goto B52;
        System.Enum.ToString(/* … */);
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<UserCharacterCostume3D>(/* … */);
        goto B27;

    B52:
        UnresolvedCall();
    }

    public void Setup(DeckCostumeCell.CellData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B17;
        if (x8 == 0) goto B16;
        DeckCostumeCell.GetUserCharacterLiveCostume(/* … */);
        if (x0 == 0) goto B8;
        // cmp x8, #0
        DeckCostumeCell.SetupThumbnail(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.DeckCostumeCell.SetupCostumeButton);

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B17;
        UnresolvedCall();
        if (x19 == 0) goto B17;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B12:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupCostumeButton()
    {
        // Generated implementations: 2, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B5;
        if (w8 == 0) goto B13;

    B5:
        if (w8 == 0) goto B8;
        if (x20 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B13:
        if (x23 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B16:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.HS) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B16;

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private void SetupLockObject()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);
    }

    private void SetupThumbnail(UIPartsItemThumbnail uiPartsItemThumbnail, int costume3dId, UnitType unitType)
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
        CallConstructor<UserResource>(/* … */);
        // cmp w8, #6
        if (ArmCondition.HS) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterCostume3DModel(/* … */);
        if (x0 == 0) goto B11;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x19 == 0) goto B25;
        TailCall(Sekai.UIPartsItemThumbnail.Setup);

    B9:
        if (w20 == 0) goto B11;
        // cmp w20, #7
        if (ArmCondition.NE) goto B13;

    B11:
        if (x19 == 0) goto B25;
        TailCall(Sekai.UIPartsItemThumbnail.Setup);

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B19:
        if (w8 == 0) goto B16;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    private void SetupThumbnail(UserCharacterCostume3D userCharacterLiveCostume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B5:
        if (x22 == 0) goto B22;
        // cmp w8, #1
        if (x19 == 0) goto B16;
        if (ArmCondition.LT) goto B17;
        goto B11;

    B9:

    B10:
        _ = UserCharacterCostume3D.UnitType;
        DeckCostumeCell.SetupThumbnail(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B17;

    B11:
        if (x8 == 0) goto B22;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B9;
        // cmp w9, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w9, #3
        if (ArmCondition.EQ) goto B9;
        goto B10;

    B16:
        if (ArmCondition.GE) goto B18;

    B17:
        return;

    B18:
        if (x8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B22;
        // cmp w8, #3

    B22:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
