// Sekai.CustomProfile.CustomProfileSelectMemberSubWindow.FilterSortData
namespace Sekai.CustomProfile;

class CustomProfileSelectMemberSubWindow.FilterSortData
{
    public FilterSortData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        CharacterUtility.GetAllCharacterIds(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CardList.NormalizeFilterIllustVariants(/* … */);
        UnresolvedCall();
        CharacterUtility.GetAllCharacterIds(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

}
