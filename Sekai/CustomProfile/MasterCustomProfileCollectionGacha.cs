// Sekai.CustomProfile.MasterCustomProfileCollectionGacha
namespace Sekai.CustomProfile;

class MasterCustomProfileCollectionGacha
{
    public MasterCustomProfileCollectionGacha()
    {
        TailCall(System.Object..ctor);
    }

    public CustomProfileGachaCategory get_CustomProfileGachaCategory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
