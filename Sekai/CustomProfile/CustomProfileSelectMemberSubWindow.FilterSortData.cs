// Sekai.CustomProfile.CustomProfileSelectMemberSubWindow.FilterSortData
namespace Sekai.CustomProfile;

class CustomProfileSelectMemberSubWindow.FilterSortData
{
    public FilterSortData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CharacterUtility.GetAllCharacterIds(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);
        UnresolvedCall();
        CharacterUtility.GetAllCharacterIds(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

}
