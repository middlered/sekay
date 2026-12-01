// Sekai.ScreenLayerMusicShop.BootArg
namespace Sekai;

class ScreenLayerMusicShop.BootArg
{
    public BootArg(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.ScreenLayerMusicShopBase.MusicShopBaseBootArg<__Il2CppFullySharedGenericType>..ctor);
    }

}
