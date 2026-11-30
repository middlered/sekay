// Sekai.Result.CommonEventResultRewardPanelView
namespace Sekai.Result;

class CommonEventResultRewardPanelView
{
    public CommonEventResultRewardPanelView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int getPoint, int totalPoint, int getBadge, int totalBadge, bool isInBreakTime, MasterEvent masterEvent)
    {
        Result.EventResultRewardPanelViewBase.SetupInternal(/* … */);
        return;
    }

}
