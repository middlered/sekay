// Sekai.MasterMusicAssetVariant
namespace Sekai;

class MasterMusicAssetVariant
{
    public MasterMusicAssetVariant()
    {
        TailCall(System.Object..ctor);
    }

    public MusicAssetType get_MusicAssetType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
