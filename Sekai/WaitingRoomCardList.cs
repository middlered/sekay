// Sekai.WaitingRoomCardList
namespace Sekai;

class WaitingRoomCardList
{
    public WaitingRoomCardList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

}
