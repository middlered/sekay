// Sekai.Mysekai.MysekaiGateShuffleDetailInfoViewDataModel
namespace Sekai.Mysekai;

class MysekaiGateShuffleDetailInfoViewDataModel
{
    public MysekaiGateShuffleDetailInfoViewDataModel(MysekaiGateModel mysekaiGateModel, Action<MysekaiGateModel> onSetupGate, Action<MysekaiGateModel> onShowDetailGate)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        Mysekai.MysekaiGateUtility.IsAllowedToChangeGate(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public string GetChangeGateWaitingTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Mysekai.MysekaiGateUtility.GetChangeGateWaitingTime(/* … */);
        if (w9 != 0) goto B4;
        UnresolvedCall();

    B4:
        Extensions.TimeSpanExtensions.ToTimeString(/* … */);
        if (x19 == 0) goto B11;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B13;

    B7:
        if (w8 == 0) goto B12;
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.WordingManager.GetFormat);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void InvokeOnSetupGate()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiGateModel.ResetPutTime);

    B4:
        UnresolvedCall();
    }

    public void InvokeOnShowDetailGate()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private static bool IsAbleToSetupShuffleGate(MysekaiGateModel mysekaiGateModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        TailCall(Sekai.Mysekai.MysekaiGateUtility.IsAllowedToChangeGate);

    B7:
        UnresolvedCall();
    }

    public bool get_IsAbleToSetup()
    {
        return Result();
    }

    public MysekaiGateModel get_MysekaiGateModel()
    {
        return Result();
    }

    public Action<MysekaiGateModel> get_OnSetupGate()
    {
        return Result();
    }

    public Action<MysekaiGateModel> get_OnShowDetailGate()
    {
        return Result();
    }

    public bool get_ShowsInSetup()
    {
        return Result();
    }

}
