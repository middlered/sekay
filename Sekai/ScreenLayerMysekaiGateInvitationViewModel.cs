// Sekai.ScreenLayerMysekaiGateInvitationViewModel
namespace Sekai;

class ScreenLayerMysekaiGateInvitationViewModel
{
    public ScreenLayerMysekaiGateInvitationViewModel(UnitType unitType, int[] visitGameCharacterUnitIdArray, int gameCharacterUnitIdInInvitation, int selectedGameCharacterUnitId, TimeSpan reserveWaitingTime, Action<int> onSelectCharacter, Action onRefreshReserveWaitingTime, Action onReserve, Action onCancelReserve, Action onClickInfo)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private string GetGameCharacterName(int gameCharacterUnitId)
    {
        CharacterUtility.GetMasterCharacterId(/* … */);
        CharacterUtility.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.MasterGameCharacter.get_FullNameEnglish);

    B2:
        return Result();
    }

    public string GetToGameCharacterName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w0, #1
        if (ArmCondition.GE) goto B4;
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;

    B4:
        CharacterUtility.GetMasterCharacterId(/* … */);
        CharacterUtility.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.MasterGameCharacter.get_FullNameEnglish);

    B6:

    B7:
        return Result();
    }

    public void InvokeOnCancelReserve()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void InvokeOnClickInfo()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void InvokeOnRefreshReserveWaitingTime()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void InvokeOnReserve()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void InvokeOnSelectCharacter(int gameCharacterUnitId)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void SetGameCharacterUnitIdInInvitation(int gameCharacterUnitId)
    {
        return;
    }

    public void SetReserveWaitingTime(TimeSpan reserveWaitingTime)
    {
        return;
    }

    public void SetSelectedGameCharacterUnitId(int gameCharacterUnitId)
    {
        return;
    }

    public int get_GameCharacterUnitIdInInvitation()
    {
        return Result();
    }

    public bool get_InInvitation()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsAllowedToReserve()
    {
        // cmp w8, #0
        if (ArmCondition.LE) goto B11;
        return Result();

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        System.TimeSpan.op_GreaterThan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        System.TimeSpan.op_GreaterThan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B8:
        // cmp w8, #0
        return Result();
    }

    public bool get_IsSelectable()
    {
        // cmp w8, #0
        if (ArmCondition.LE) goto B9;
        return Result();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.TimeSpan.op_GreaterThan(/* … */);
        return Result();
    }

    public bool get_IsSelected()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsWaitingToReserve()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.TimeSpan.op_GreaterThan);
    }

    public TimeSpan get_ReserveWaitingTime()
    {
        return Result();
    }

    public int get_SelectedGameCharacterUnitId()
    {
        return Result();
    }

    public bool get_ShowsInvitationMessage()
    {
        // cmp w8, #0
        if (ArmCondition.LE) goto B9;
        return Result();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.TimeSpan.op_GreaterThan(/* … */);
        return Result();
    }

    public UnitType get_UnitType()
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
