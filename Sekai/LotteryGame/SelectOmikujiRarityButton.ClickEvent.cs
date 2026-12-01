// Sekai.LotteryGame.SelectOmikujiRarityButton.ClickEvent
namespace Sekai.LotteryGame;

class SelectOmikujiRarityButton.ClickEvent
{
    public ClickEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>..ctor);
    }

}
