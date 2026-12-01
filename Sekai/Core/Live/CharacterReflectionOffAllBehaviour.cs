// Sekai.Core.Live.CharacterReflectionOffAllBehaviour
namespace Sekai.Core.Live;

class CharacterReflectionOffAllBehaviour
{
    public CharacterReflectionOffAllBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.CharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
