// Sekai.RankLiveLoadingContent
namespace Sekai;

class RankLiveLoadingContent
{
    public RankLiveLoadingContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetUp(string name)
    {
        if (x0 == 0) goto B3;
        MultiLiveLoadingPlayerCell.ResetProgress(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MultiLiveLoadingPlayerCell.SetNameText);

    B3:
        UnresolvedCall();
    }

    public void UpdateProgress(float progress)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MultiLiveLoadingPlayerCell.UpdateProgress);

    B5:
        UnresolvedCall();
    }

    public float get_Progress()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MultiLiveLoadingPlayerCell.get_Progress);

    B5:
        UnresolvedCall();
    }

}
