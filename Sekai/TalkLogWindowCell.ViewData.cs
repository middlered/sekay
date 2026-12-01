// Sekai.TalkLogWindowCell.ViewData
namespace Sekai;

class TalkLogWindowCell.ViewData
{
    public ViewData(int character2dId, string viewName, string voiceId, string bodyText, int bookmarkSequenceId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w21 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        if (x20 == 0) goto B8;
        _ = Character2DModel.IsUseCharacterIconAssetBundle;
        if (w0 == 0) goto B9;
        TalkLogWindowCell.ViewData.LoadCharacterIconAtlas(/* … */);

    B9:
        UIPartsCharacterIconConfigurationFactory.Create(/* … */);
        goto B11;

    B10:
        UnresolvedCall();
        CallConstructor<MobCharacterIconConfiguration>(/* … */);

    B11:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private SpriteAtlas LoadCharacterIconAtlas(Character2DModel character2D)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CharacterIconAtlasAssetBundleInfo>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B5;
        _ = CharacterIconAtlasAssetBundleInfo.AtlasFileName;
        if (x19 == 0) goto B5;
        TailCall(Sekai.AssetManager.LoadAssetBundle<object>);

    B5:
        UnresolvedCall();
    }

    public string get_BodyText()
    {
        return Result();
    }

    public int get_BookmarkSequenceId()
    {
        return Result();
    }

    public int get_Character2dId()
    {
        return Result();
    }

    public IUIPartsCharacterIconConfiguration get_CharacterIconConfiguration()
    {
        return Result();
    }

    public string get_ViewName()
    {
        return Result();
    }

    public string get_VoiceId()
    {
        return Result();
    }

    public void set_BodyText(string value)
    {
        TailCall(Unresolved);
    }

    public void set_BookmarkSequenceId(int value)
    {
        return;
    }

    public void set_Character2dId(int value)
    {
        return;
    }

    public void set_ViewName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_VoiceId(string value)
    {
        TailCall(Unresolved);
    }

}
