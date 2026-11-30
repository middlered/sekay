// Sekai.CustomProfile.MasterCustomProfileCollectionGachaDetail
namespace Sekai.CustomProfile;

class MasterCustomProfileCollectionGachaDetail
{
    public MasterCustomProfileCollectionGachaDetail()
    {
        TailCall(System.Object..ctor);
    }

    public ResourceType get_CustomProfileResourceType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
