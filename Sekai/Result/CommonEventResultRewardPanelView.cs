// Sekai.Result.CommonEventResultRewardPanelView
namespace Sekai.Result;

class CommonEventResultRewardPanelView
{
    public CommonEventResultRewardPanelView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int getPoint, int totalPoint, int getBadge, int totalBadge, MasterEvent masterEvent)
    {
        TailCall(Sekai.Result.EventResultRewardPanelViewBase.SetupInternal);
    }

}
