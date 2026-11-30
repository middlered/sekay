// Sekai.Core.Live.SpringBoneControlBehaviour
namespace Sekai.Core.Live;

class SpringBoneControlBehaviour
{
    public SpringBoneControlBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
