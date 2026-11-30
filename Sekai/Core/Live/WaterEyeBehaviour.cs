// Sekai.Core.Live.WaterEyeBehaviour
namespace Sekai.Core.Live;

class WaterEyeBehaviour
{
    public WaterEyeBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Core.Live.CharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
