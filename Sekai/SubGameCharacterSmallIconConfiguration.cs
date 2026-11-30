// Sekai.SubGameCharacterSmallIconConfiguration
namespace Sekai;

class SubGameCharacterSmallIconConfiguration
{
    public SubGameCharacterSmallIconConfiguration(Character2DModel character2D, SpriteAtlas characterIconAtlas)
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
        if (x21 == 0) goto B18;
        _ = Character2DModel.CharacterId;
        if (x22 == 0) goto B18;
        MasterDataManager.GetMasterSubGameCharacter(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        _ = Character2DModel.CharacterId;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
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
        if (x0 == 0) goto B2;
        TailCall(Sekai.Character2DModel.get_IsUseCharacterIconAssetBundle);

    B2:
        UnresolvedCall();
    }

}
