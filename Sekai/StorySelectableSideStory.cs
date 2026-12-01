// Sekai.StorySelectableSideStory
namespace Sekai;

class StorySelectableSideStory
{
    public StorySelectableSideStory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.StorySelectableBase<__Il2CppFullySharedGenericType>..ctor);
    }

    public StorySelectableSideStory(MasterGameCharacter masterGameCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<StorySelectableBase<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public StorySelectableSideStory(int eventId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<StorySelectableBase<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public override List<SideStoryCell.ViewData> CreateStoryList()
    {
        StoryViewUtility.GetSideStoryList(/* … */);
        UnresolvedCall();
        return Result();
    }

    public List<string> GetAssetBundles()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public override void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AssetManager.Dispose);

    B6:
        UnresolvedCall();
    }

    public override string get_BackgroundImageBundleName()
    {
        return Result();
    }

    public List<SideStoryCell.ViewData> get_StoryList()
    {
        return Result();
    }

    public override ScreenLayerStorySelect.StorySelectType get_StorySelectType()
    {
        return Result();
    }

    public override string get_TitleImageBundleName()
    {
        return Result();
    }

    private void set_StoryList(List<SideStoryCell.ViewData> value)
    {
        TailCall(Unresolved);
    }

}
