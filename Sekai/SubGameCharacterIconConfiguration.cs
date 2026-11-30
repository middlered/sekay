// Sekai.SubGameCharacterIconConfiguration
namespace Sekai;

class SubGameCharacterIconConfiguration
{
    public SubGameCharacterIconConfiguration(Character2DModel character2D, UIPartsCharacterIcon.Size iconSize, SpriteAtlas atlas)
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
        if (x22 == 0) goto B19;
        _ = Character2DModel.CharacterId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterSubGameCharacter(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B14;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B19:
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
        if (x0 == 0) goto B2;
        TailCall(Sekai.Character2DModel.get_IsUseCharacterIconAssetBundle);

    B2:
        UnresolvedCall();
    }

}
