// Sekai.UserLiveMissionModel
namespace Sekai;

class UserLiveMissionModel
{
    public UserLiveMissionModel(UserLiveMission userData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B7;
        if (x0 != 0) goto B8;

    B7:
        if (x0 == 0) goto B10;

    B8:
        System.String.ToLower(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public int[] get_AchievedMissionIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B7:
        if (w8 == 0) goto B13;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        return Result();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

    public bool get_Exist()
    {
        // cmp x8, #0
        return Result();
    }

    public bool get_IsPurchasedMysekaiPass()
    {
        // cmp w8, #2
        return Result();
    }

    public bool get_IsPurchasedPremiumPass()
    {
        // cmp w8, #1
        return Result();
    }

    public int get_LiveMissionPeriodId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public UserLiveMissionModel.LiveMissionPurchaseStatusDefine get_LiveMissionPurchasePurchaseStatus()
    {
        return Result();
    }

    public string get_LiveMissionStatusString()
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

    public int get_PaidProgress()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public int get_Progress()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public long get_UserId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

}
