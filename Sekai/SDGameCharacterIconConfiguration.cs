// Sekai.SDGameCharacterIconConfiguration
namespace Sekai;

class SDGameCharacterIconConfiguration
{
    public SDGameCharacterIconConfiguration(Character2DModel character2DModel, UIPartsCharacterIcon.Size iconSize, SDGameCharacterIconConfiguration.IconType iconType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B14;
        _ = Character2DModel.CharacterId;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        SDGameCharacterIconConfiguration.GetGameCharacterIconName(/* … */);
        goto B12;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterSubGameCharacter(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        SDGameCharacterIconConfiguration.GetIconNamePrefix(/* … */);
        if (x20 == 0) goto B14;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);

    B12:
        TailCall(Unresolved);

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    private string GetGameCharacterIconName(UnitType unitType, MasterGameCharacter gameCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        SDGameCharacterIconConfiguration.GetIconNamePrefix(/* … */);
        if (x22 == 0) goto B8;
        _ = MasterGameCharacter.SupportUnitType;
        // cmp w8, #1
        if (ArmCondition.HI) goto B5;
        SDGameCharacterIconConfiguration.GetGameCharacterVirtualSingerIconName(/* … */);
        TailCall(System.String.Concat);

    B5:
        if (w8 == 0) goto B7;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private string GetGameCharacterVirtualSingerIconName(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        // cmp w20, #3
        if (ArmCondition.GT) goto B17;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B21;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w20, #3
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B11;

    B17:
        // cmp w20, #4
        if (ArmCondition.EQ) goto B4;
        // cmp w20, #5
        if (ArmCondition.EQ) goto B10;
        // cmp w20, #6
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        goto B11;

    B21:
        UnresolvedCall();
        goto B11;

    B4:
        UnresolvedCall();
        goto B11;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        goto B11;

    B10:
        UnresolvedCall();

    B11:
        System.String.Format(/* … */);
        return Result();
    }

    private string GetIconNamePrefix()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private string GetSubGameCharacterIconName(MasterSubGameCharacter subGameCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        SDGameCharacterIconConfiguration.GetIconNamePrefix(/* … */);
        if (x19 == 0) goto B4;
        System.Int32.ToString(/* … */);
        TailCall(System.String.Concat);

    B4:
        UnresolvedCall();
    }

    private int Sekai.IUIPartsCharacterIconConfiguration.get_Character2DId()
    {
        return Result();
    }

    private SpriteAtlas Sekai.IUIPartsCharacterIconConfiguration.get_CharacterIconAtlas()
    {
        return Result();
    }

    private UIPartsCharacterIcon.Size Sekai.IUIPartsCharacterIconConfiguration.get_IconSize()
    {
        return Result();
    }

    private string Sekai.IUIPartsCharacterIconConfiguration.get_IconSpriteName()
    {
        return Result();
    }

    private bool Sekai.IUIPartsCharacterIconConfiguration.get_UseAssetBundle()
    {
        return Result();
    }

}
