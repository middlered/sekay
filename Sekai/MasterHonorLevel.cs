// Sekai.MasterHonorLevel
namespace Sekai;

class MasterHonorLevel
{
    public MasterHonorLevel()
    {
        TailCall(System.Object..ctor);
    }

    public HonorRarity get_HonorRarity()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
