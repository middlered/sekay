// Sekai.Core.Live.CharacterDrawCameraSelectBehaviour
namespace Sekai.Core.Live;

class CharacterDrawCameraSelectBehaviour
{
    public CharacterDrawCameraSelectBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
