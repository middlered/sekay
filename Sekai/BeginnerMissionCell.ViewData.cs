// Sekai.BeginnerMissionCell.ViewData
namespace Sekai;

class BeginnerMissionCell.ViewData
{
    public ViewData(MasterBeginnerMission masterData, UserBeginnerMission userData, UserMissionStatus status)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        _ = MasterBeginnerMission.BeginnerMissionCategory;
        // cmp w0, #0
        UnresolvedCall();
        if (x21 == 0) goto B3;
        goto B4;

    B3:

    B4:
        // cmp w8, w9
        _ = MasterBeginnerMission.BeginnerMissionType;
        return Result();

    B5:
        UnresolvedCall();
    }

    public ViewData(MasterBeginnerMissionV2 masterData, UserBeginnerMissionV2 userData, UserMissionStatus status)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        _ = MasterBeginnerMissionV2.BeginnerMissionV2Category;
        // cmp w0, #0
        UnresolvedCall();
        if (x21 == 0) goto B3;
        goto B4;

    B3:

    B4:
        // cmp w8, w9
        _ = MasterBeginnerMissionV2.BeginnerMissionV2Type;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void SetProgress(int currentProgress, int maxProgress)
    {
        return;
    }

    public int get_CurrentProgress()
    {
        return Result();
    }

    public int get_MaxProgress()
    {
        return Result();
    }

    public UserMissionStatus get_UserMissionStatusData()
    {
        return Result();
    }

    private void set_CurrentProgress(int value)
    {
        return;
    }

    private void set_MaxProgress(int value)
    {
        return;
    }

    public void set_UserMissionStatusData(UserMissionStatus value)
    {
        TailCall(Unresolved);
    }

}
