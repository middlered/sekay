// Sekai.Core.Streaming.CharacterEyeTintBehaviour
namespace Sekai.Core.Streaming;

class CharacterEyeTintBehaviour
{
    public CharacterEyeTintBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
