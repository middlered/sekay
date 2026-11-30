// Sekai.GameCharacterSmallIconConfiguration
namespace Sekai;

class GameCharacterSmallIconConfiguration
{
    static GameCharacterSmallIconConfiguration()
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

    public GameCharacterSmallIconConfiguration(Character2DModel character2D)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B10;
        _ = Character2DModel.CharacterId;
        if (x20 == 0) goto B10;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B17;
        _ = MasterGameCharacter.SupportUnitType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        // cmp w8, #4
        if (ArmCondition.HI) goto B11;
        if (x19 != 0) goto B12;

    B10:
        UnresolvedCall();

    B11:
        if (x19 == 0) goto B10;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        GameCharacterSmallIconConfiguration.GetSmallCharacterIconSpriteName(/* … */);
        TailCall(Unresolved);

    B17:
        _ = Character2DModel.CharacterId;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B23:
        if (w8 == 0) goto B20;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        return Result();
    }

    public GameCharacterSmallIconConfiguration(int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        GameCharacterSmallIconConfiguration.GetSmallCharacterIconSpriteName(/* … */);
        TailCall(Unresolved);
    }

    private string GetAppendText(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #4
        if (ArmCondition.HI) goto B4;
        return Result();

    B4:
        return Result();
    }

    public static string GetSmallCharacterIconSpriteName(int gameCharacterId, string appendText, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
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
        if (x0 == 0) goto B17;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B17;
        if (w8 == 0) goto B16;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UserDataManager.GetCharacterResourceName(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B16;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        System.String.Concat(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private void Initialize(int gameCharacterId, string appendText, AreaTimeType areaTimeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        GameCharacterSmallIconConfiguration.GetSmallCharacterIconSpriteName(/* … */);
        TailCall(Unresolved);
    }

    private SpriteAtlas Sekai.IUIPartsSmallCharacterIconConfiguration.get_CharacterIconAtlas()
    {
        return Result();
    }

    private string Sekai.IUIPartsSmallCharacterIconConfiguration.get_IconSpriteName()
    {
        return Result();
    }

    private bool Sekai.IUIPartsSmallCharacterIconConfiguration.get_UseAssetBundle()
    {
        return Result();
    }

}
