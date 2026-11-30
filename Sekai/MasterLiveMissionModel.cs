// Sekai.MasterLiveMissionModel
namespace Sekai;

class MasterLiveMissionModel
{
    public MasterLiveMissionModel(MasterLiveMission master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x9 == 0) goto B7;
        if (x0 != 0) goto B8;

    B7:

    B8:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);

    B9:
        return Result();
    }

    public bool get_Exist()
    {
        // cmp x8, #0
        return Result();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_LiveMissionPeriodId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public string get_LiveMissionTypeString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public int get_Requirement()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public MasterMissionReward[] get_Rewards()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        TailCall(Unresolved);
    }

    public string get_Sentence()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        return Result();
    }

    public MasterLiveMissionModel.LiveMissionType get_Type()
    {
        return Result();
    }

    private void set_Type(MasterLiveMissionModel.LiveMissionType value)
    {
        return;
    }

}
