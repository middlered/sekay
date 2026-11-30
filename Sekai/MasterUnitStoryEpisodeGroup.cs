// Sekai.MasterUnitStoryEpisodeGroup
namespace Sekai;

class MasterUnitStoryEpisodeGroup
{
    public MasterUnitStoryEpisodeGroup()
    {
        TailCall(System.Object..ctor);
    }

    public UnitType get_EpisodeCategoryToUnitType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #5
        if (ArmCondition.HI) goto B4;
        return Result();

    B4:
        return Result();
    }

    public bool get_IsKeyStory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #5
        return Result();
    }

    public UnitEpisodeCategoryType get_UnitEpisodeCategoryType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public UnitType get_UnitType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
