// Sekai.CharaTicketExchangeMemberDetailPage
namespace Sekai;

class CharaTicketExchangeMemberDetailPage
{
    public CharaTicketExchangeMemberDetailPage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickChangeCardType()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardHorizontal.UpdateCard);

    B5:
        UnresolvedCall();
    }

    public UniTask Setup(TicketExchangeCell.ViewData data)
    {
        // Async MoveNext: 1704 bytes, 114 blocks, 45 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.CardSkillInfo.Setup x1
        // Async call: Sekai.CardUtility.CanDoSpecialTraining x1
        // Async call: Sekai.CardUtility.GetCardLvMax x1
        // Async call: Sekai.CardViewDataBase..ctor x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x1
        // Async call: Sekai.UI.CardUnitInfo.Setup x1
        // Async call: Sekai.UI.TotalPowerInfoView.Setup x1
        // Async call: Sekai.UIPartsCardHorizontal.Setup x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Generated implementations: 2, 1716 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
