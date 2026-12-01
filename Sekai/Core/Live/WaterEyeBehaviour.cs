// Sekai.Core.Live.WaterEyeBehaviour
namespace Sekai.Core.Live;

class WaterEyeBehaviour
{
    public WaterEyeBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.CharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
