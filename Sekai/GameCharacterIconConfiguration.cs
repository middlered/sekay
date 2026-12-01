// Sekai.GameCharacterIconConfiguration
namespace Sekai;

class GameCharacterIconConfiguration
{
    static GameCharacterIconConfiguration()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public GameCharacterIconConfiguration(Character2DModel character2D, UIPartsCharacterIcon.Size iconSize, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B5;
        _ = Character2DModel.CharacterId;
        if (x23 == 0) goto B5;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        TailCall(Sekai.GameCharacterIconConfiguration..ctor);

    B5:
        UnresolvedCall();
    }

    public GameCharacterIconConfiguration(MasterGameCharacter gameCharacter, UnitType unitType, UIPartsCharacterIcon.Size iconSize, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B4;
        UnresolvedCall();
        GameCharacterIconConfiguration.GetGameCharacterIconName(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    private string GetGameCharacterIconName(UnitType unitType, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = MasterGameCharacter.SupportUnitType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.GameCharacterIconConfiguration.GetGameCharacterMikuIconName);

    B7:
        if (w21 == 0) goto B10;
        if (w8 == 0) goto B11;
        TailCall(Sekai.GameCharacterIconConfiguration.GetGameCharacterIconName);

    B10:
        return Result();

    B11:
        UnresolvedCall();
        TailCall(Sekai.GameCharacterIconConfiguration.GetGameCharacterIconName);

    B12:
        UnresolvedCall();
    }

    public static string GetGameCharacterIconName(int gameCharacterId, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        UserDataManager.GetCharacterResourceName(/* … */);
        System.String.Concat(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public static string GetGameCharacterMikuIconName(int gameCharacterId, UnitType unitType, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if (x0 == 0) goto B21;

    B16:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w21, #3
        if (ArmCondition.GT) goto B22;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B5;
        // cmp w21, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w21, #3
        if (ArmCondition.NE) goto B5;
        goto B15;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if (x0 != 0) goto B16;

    B21:
        UnresolvedCall();

    B22:
        // cmp w21, #4
        if (ArmCondition.EQ) goto B12;
        // cmp w21, #5
        if (ArmCondition.EQ) goto B14;
        // cmp w21, #6
        if (ArmCondition.NE) goto B5;
        goto B15;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        GameCharacterIconConfiguration.GetGameCharacterIconName(/* … */);
        return Result();

    B12:
        goto B15;

    B13:
        goto B15;

    B14:

    B15:
        System.String.Concat(/* … */);
        return Result();
    }

    private int Sekai.IUIPartsCharacterIconConfiguration.get_Character2DId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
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
