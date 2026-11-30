// Sekai.Mysekai.MysekaiGateSkinDetailInfoViewDataModel
namespace Sekai.Mysekai;

class MysekaiGateSkinDetailInfoViewDataModel
{
    public MysekaiGateSkinDetailInfoViewDataModel(MysekaiGateSkinModel mysekaiGateSkinModel, bool isReleased, bool isSetting, bool isAbleToSetup, string notSetupMessage, MysekaiGateLevelUpMaterialCell.ViewData[] releaseMaterialCellViewDataArray, Action<MysekaiGateSkinModel> onReleaseGateSkin, Action<MysekaiGateSkinModel> onChangeGateSkin)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void InvokeOnChangeGateSkin()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void InvokeOnReleaseGateSkin()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public bool get_IsAbleToChange()
    {
        return Result();
    }

    public bool get_IsAbleToRelease()
    {
        return Result();
    }

    public bool get_IsReleased()
    {
        return Result();
    }

    public MysekaiGateSkinModel get_MysekaiGateSkinModel()
    {
        return Result();
    }

    public string get_NotSetupMessage()
    {
        return Result();
    }

    public Action<MysekaiGateSkinModel> get_OnChangeGateSkin()
    {
        return Result();
    }

    public Action<MysekaiGateSkinModel> get_OnReleaseGateSkin()
    {
        return Result();
    }

    public MysekaiGateLevelUpMaterialCell.ViewData[] get_ReleaseMaterialCellViewDataArray()
    {
        return Result();
    }

    public bool get_ShowsInSetupInfo()
    {
        return Result();
    }

}
