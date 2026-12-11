// Sekai.Core.Streaming.StreamingCharacterWindVolumeBehaviour
namespace Sekai.Core.Streaming;

class StreamingCharacterWindVolumeBehaviour
{
    public StreamingCharacterWindVolumeBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
