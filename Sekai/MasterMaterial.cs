// Sekai.MasterMaterial
namespace Sekai;

class MasterMaterial
{
    public MasterMaterial()
    {
        TailCall(System.Object..ctor);
    }

    public MaterialType get_MaterialType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
