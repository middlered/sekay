// Sekai.LiveMissionCell
namespace Sekai;

class LiveMissionCell
{
    public LiveMissionCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(LiveMissionViewDataMap viewDataMap, Action<LiveMissionViewData> OnClickCell, bool hasReleasedMysekaiMission)
    {
        UnresolvedCall();
        if (x8 == 0) goto B41;
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B41;
        CallIndirect(x9);
        if (x0 == 0) goto B41;
        _ = LiveMissionViewDataMap.NormalViewData;
        if (x0 == 0) goto B48;
        if (x0 == 0) goto B41;
        _ = LiveMissionViewDataMap.NormalViewData;
        if (x23 == 0) goto B41;
        LiveMissionCellComponent.Setup(/* … */);

    B48:
        if (x0 == 0) goto B41;
        _ = LiveMissionViewDataMap.PremiumViewData;
        if (x0 == 0) goto B25;
        if (x0 == 0) goto B41;
        _ = LiveMissionViewDataMap.PremiumViewData;
        if (x23 == 0) goto B41;
        LiveMissionCellComponent.Setup(/* … */);

    B25:
        if (w19 == 0) goto B38;
        if (x0 == 0) goto B41;
        _ = LiveMissionViewDataMap.MysekaiViewData;
        if (x0 == 0) goto B38;
        if (x0 == 0) goto B41;
        _ = LiveMissionViewDataMap.MysekaiViewData;
        if (x22 == 0) goto B41;
        LiveMissionCellComponent.Setup(/* … */);

    B38:
        if (x0 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B41:
        UnresolvedCall();
    }

    private LiveMissionViewDataMap get_viewData()
    {
        return Result();
    }

    private void set_viewData(LiveMissionViewDataMap value)
    {
        TailCall(Unresolved);
    }

}
