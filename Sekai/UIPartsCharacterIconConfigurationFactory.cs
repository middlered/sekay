// Sekai.UIPartsCharacterIconConfigurationFactory
namespace Sekai;

class UIPartsCharacterIconConfigurationFactory
{
    public static IUIPartsCharacterIconConfiguration Create(Character2DModel character2D, UIPartsCharacterIcon.Size iconSize, AreaTimeType areaTimeType, SpriteAtlas atlas)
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
        if (x20 == 0) goto B22;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B25;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B24;
        if (w8 != 0) goto B9;
        UnresolvedCall();
        CallConstructor<GameCharacterIconConfiguration>(/* … */);
        return Result();

    B24:
        UnresolvedCall();
        CallConstructor<SubGameCharacterIconConfiguration>(/* … */);
        return Result();

    B25:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B11:
        if (w8 == 0) goto B20;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B22:
        UnresolvedCall();
    }

    public static IUIPartsCharacterIconConfiguration CreateVirtualLiveCharacterIcon(MasterVirtualLiveCharacter virtualLiveCharacter, UIPartsCharacterIcon.Size iconSize, IReadOnlyDictionary<string, SpriteAtlas> atlases)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w23, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        if (x0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        if (x21 == 0) goto B24;
        _ = Character2DModel.CharacterIconAssetBundleName;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        AssetBundleNames.GetUIPartsCharacterIconAssetBundleName(/* … */);
        if (x20 == 0) goto B24;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B22;

    B15:
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B32;
        _ = MasterGameCharacterUnit.UnitType;
        UnresolvedCall();
        CallConstructor<GameCharacterIconConfiguration>(/* … */);
        goto B31;

    B21:

    B22:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<SubGameCharacterIconConfiguration>(/* … */);

    B31:

    B32:
        return Result();

    B24:
        UnresolvedCall();
    }

}
