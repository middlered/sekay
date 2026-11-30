// Sekai.Mysekai.Timeline.ChangeBlinkStateBehaviour
namespace Sekai.Mysekai.Timeline;

class ChangeBlinkStateBehaviour
{
    public ChangeBlinkStateBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Mysekai.Timeline.MysekaiCharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
