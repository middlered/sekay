// Sekai.Core.Live.CharacterReflectionOffBehaviour
namespace Sekai.Core.Live;

class CharacterReflectionOffBehaviour
{
    public CharacterReflectionOffBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.CharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
