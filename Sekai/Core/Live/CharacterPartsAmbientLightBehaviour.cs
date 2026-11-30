// Sekai.Core.Live.CharacterPartsAmbientLightBehaviour
namespace Sekai.Core.Live;

class CharacterPartsAmbientLightBehaviour
{
    public CharacterPartsAmbientLightBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
