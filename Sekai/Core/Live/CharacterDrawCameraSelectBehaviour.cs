// Sekai.Core.Live.CharacterDrawCameraSelectBehaviour
namespace Sekai.Core.Live;

class CharacterDrawCameraSelectBehaviour
{
    public CharacterDrawCameraSelectBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.CharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
