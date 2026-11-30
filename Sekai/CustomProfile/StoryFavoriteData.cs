// Sekai.CustomProfile.StoryFavoriteData
namespace Sekai.CustomProfile;

class StoryFavoriteData
{
    public StoryFavoriteData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ObjectData>(/* … */);
        TailCall(Unresolved);
    }

    public StoryFavoriteData(StoryFavoriteContentView content)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<CustomProfile.ObjectData>(/* … */);
        TailCall(Unresolved);
    }

}
