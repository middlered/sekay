// Sekai.Mysekai.Timeline.ChangeBlinkStateBehaviour
namespace Sekai.Mysekai.Timeline;

class ChangeBlinkStateBehaviour
{
    public ChangeBlinkStateBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.Timeline.MysekaiCharacterBehaviour<__Il2CppFullySharedGenericType>..ctor);
    }

}
