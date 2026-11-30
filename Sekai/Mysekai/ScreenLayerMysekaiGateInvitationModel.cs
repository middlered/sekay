// Sekai.Mysekai.ScreenLayerMysekaiGateInvitationModel
namespace Sekai.Mysekai;

class ScreenLayerMysekaiGateInvitationModel
{
    public ScreenLayerMysekaiGateInvitationModel()
    {
        TailCall(System.Object..ctor);
    }

    public void CreateViewModel(Action<int> onSelectCharacter, Action onRefreshReserveWaitingTime, Action onReserve, Action onCancelReserve, Action onClickInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerMysekaiGateInvitationViewModel>(/* … */);
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.Dispose);

    B2:
        return;
    }

    public void Refresh()
    {
        Mysekai.MysekaiGateUtility.GetGateModelInSetting(/* … */);
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B4;
        ScreenLayerMysekaiGateInvitationViewModel.SetGameCharacterUnitIdInInvitation(/* … */);
        if (x0 == 0) goto B4;
        ScreenLayerMysekaiGateInvitationViewModel.SetSelectedGameCharacterUnitId(/* … */);

    B4:
        Mysekai.MysekaiGateUtility.GetReserveWaitingTime(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.SetReserveWaitingTime);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void RefreshReserveWaitingTime()
    {
        Mysekai.MysekaiGateUtility.GetReserveWaitingTime(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.SetReserveWaitingTime);

    B2:
        return;
    }

    public void ResetSelectedGameCharacterUnitId()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.SetSelectedGameCharacterUnitId);

    B2:
        return;
    }

    public void SetGameCharacterUnitIdInInvitation(int gameCharacterUnitId)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.SetGameCharacterUnitIdInInvitation);

    B2:
        return;
    }

    public void SetSelectedGameCharacterUnitId(int gameCharacterUnitId)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.SetSelectedGameCharacterUnitId);

    B2:
        return;
    }

    public void Setup()
    {
        Mysekai.MysekaiGateUtility.GetGateModelInSetting(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B3;
        ScreenLayerMysekaiGateInvitationViewModel.SetGameCharacterUnitIdInInvitation(/* … */);

    B3:
        Mysekai.MysekaiGateUtility.GetReserveWaitingTime(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.SetReserveWaitingTime);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public int get_GameCharacterUnitIdInInvitation()
    {
        return Result();
    }

    public TimeSpan get_ReserveWaitingTime()
    {
        return Result();
    }

    public int get_SelectedGameCharacterUnitId()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    public ScreenLayerMysekaiGateInvitationViewModel get_ViewModel()
    {
        return Result();
    }

    public int[] get_VisitGameCharacterUnitIdArray()
    {
        return Result();
    }

    private void set_GameCharacterUnitIdInInvitation(int value)
    {
        return;
    }

    private void set_ReserveWaitingTime(TimeSpan value)
    {
        return;
    }

    private void set_SelectedGameCharacterUnitId(int value)
    {
        return;
    }

    private void set_UnitType(UnitType value)
    {
        return;
    }

    private void set_VisitGameCharacterUnitIdArray(int[] value)
    {
        TailCall(Unresolved);
    }

}
