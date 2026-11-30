// Sekai.Mysekai.MysekaiGateUnitDetailInfoViewDataModel
namespace Sekai.Mysekai;

class MysekaiGateUnitDetailInfoViewDataModel
{
    public MysekaiGateUnitDetailInfoViewDataModel(MysekaiGateModel mysekaiGateModel, MysekaiGateLevelUpMaterialCell.ViewData[] levelUpMaterialCellViewDataArray, Action<MysekaiGateModel> onLevelUpGate, Action<MysekaiGateModel> onSetupGate, Action<MysekaiGateModel> onShowDetailGate)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (w9 == 0) goto B3;
        goto B4;

    B3:
        Mysekai.MysekaiGateUtility.IsAllowedToChangeGate(/* … */);
        if (x8 == 0) goto B8;

    B4:
        if (w9 == 0) goto B6;
        goto B7;

    B6:
        // cmp w8, #0

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public string GetChangeGateWaitingTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        Mysekai.MysekaiGateUtility.GetChangeGateWaitingTime(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Extensions.TimeSpanExtensions.ToTimeString(/* … */);
        TailCall(System.String.Format);
    }

    public void InvokeOnLevelUpGate()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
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

    public bool get_IsAbleToSetup()
    {
        return Result();
    }

    public bool get_IsMaxLevel()
    {
        return Result();
    }

    public MysekaiGateLevelUpMaterialCell.ViewData[] get_LevelUpMaterialCellViewDataArray()
    {
        return Result();
    }

    public MysekaiGateModel get_MysekaiGateModel()
    {
        return Result();
    }

    public Action<MysekaiGateModel> get_OnLevelUpGate()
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

    public bool get_ShowsNotEnoughMaterial()
    {
        return Result();
    }

}
