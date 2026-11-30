// Sekai.BeginnerMissionData
namespace Sekai;

class BeginnerMissionData
{
    public BeginnerMissionData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        MissionUtility.HasBeginnerMissionV2s(/* … */);
        MissionUtility.HasBeginnerMissions(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        UserDataManager.GetBeginnerMissionBehaviorType(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void ResetHasBeginnerMissionFlag()
    {
        return;
    }

    public BeginnerMissionBehaviorType get_BehaviourType()
    {
        return Result();
    }

    public bool get_HasBeginnerMission()
    {
        return Result();
    }

    public bool get_HasBeginnerMissionV2()
    {
        return Result();
    }

    public BeginnerMissionData.DisplayType get_MissionDisplayType()
    {
        // cmp w9, #0
        // ccmp w8, #1, #4, ne
        if (ArmCondition.NE) goto B2;
        // cmp w9, #0
        // ccmp w8, #1, #0, ne
        return Result();

    B2:
        return Result();
    }

    private void set_HasBeginnerMission(bool value)
    {
        return;
    }

}
