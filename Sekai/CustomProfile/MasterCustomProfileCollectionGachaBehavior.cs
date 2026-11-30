// Sekai.CustomProfile.MasterCustomProfileCollectionGachaBehavior
namespace Sekai.CustomProfile;

class MasterCustomProfileCollectionGachaBehavior
{
    public MasterCustomProfileCollectionGachaBehavior()
    {
        TailCall(System.Object..ctor);
    }

    public ResourceType get_CostResourceType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
