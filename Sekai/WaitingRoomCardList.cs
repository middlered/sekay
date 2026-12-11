// Sekai.WaitingRoomCardList
namespace Sekai;

class WaitingRoomCardList
{
    public WaitingRoomCardList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

}
