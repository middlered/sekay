// Sekai.Core.Streaming.CharacterVisibilityControlBehaviour
namespace Sekai.Core.Streaming;

class CharacterVisibilityControlBehaviour
{
    public CharacterVisibilityControlBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
