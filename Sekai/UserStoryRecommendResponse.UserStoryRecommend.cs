// Sekai.UserStoryRecommendResponse.UserStoryRecommend
namespace Sekai;

class UserStoryRecommendResponse.UserStoryRecommend
{
    public UserStoryRecommend()
    {
        TailCall(System.Object..ctor);
    }

    public UserStoryRecommendResponse.CategoryType get_Category()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public UserStoryRecommendResponse.ReasonType get_ReasonType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public StoryType get_StoryType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
