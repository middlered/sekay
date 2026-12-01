// Sekai.ScreenLayerAnotherVocalShop.BootArg
namespace Sekai;

class ScreenLayerAnotherVocalShop.BootArg
{
    public BootArg(int musicId, int musicVocalId = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.ScreenLayerMusicShopBase.MusicShopBaseBootArg<__Il2CppFullySharedGenericType>..ctor);
    }

}
