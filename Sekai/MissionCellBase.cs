// Sekai.MissionCellBase
namespace Sekai;

class MissionCellBase
{
    public MissionCellBase()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void OnClickCell()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    protected void SetCompleteLabel(bool isComplete)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MissionCellView.SetCompleteLabel);

    B2:
        UnresolvedCall();
    }

    protected void SetMissionContent(string contentText)
    {
        if (x8 == 0) goto B3;
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x19 == 0) goto B3;
        TailJumpIndirect(x3);

    B3:
        UnresolvedCall();
    }

    protected void SetProgress(int current, int max)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MissionCellView.SetProgress);

    B2:
        UnresolvedCall();
    }

    public Action<MissionCellBase> get_OnClick()
    {
        return Result();
    }

    protected RectTransform get_RewardThumbnailRoot()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public void set_OnClick(Action<MissionCellBase> value)
    {
        TailCall(Unresolved);
    }

}
