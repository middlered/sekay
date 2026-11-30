// Sekai.MasterColorfulPassV2
namespace Sekai;

class MasterColorfulPassV2
{
    public MasterColorfulPassV2()
    {
        TailCall(System.Object..ctor);
    }

    public ColorfulPassTier get_ColorfulPassTier()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
