// Sekai.MasterCardEpisode
namespace Sekai;

class MasterCardEpisode
{
    public MasterCardEpisode()
    {
        TailCall(System.Object..ctor);
    }

    public CardEpisodePartType get_CardEpisodePartType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

}
