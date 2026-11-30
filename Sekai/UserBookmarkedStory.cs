// Sekai.UserBookmarkedStory
namespace Sekai;

class UserBookmarkedStory
{
    public UserBookmarkedStory()
    {
        TailCall(System.Object..ctor);
    }

    public StoryType get_BookMarkStoryType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
