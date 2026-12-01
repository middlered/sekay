// Sekai.Mysekai.ScreenLayerMysekaiGateInvitationModel
namespace Sekai.Mysekai;

class ScreenLayerMysekaiGateInvitationModel
{
    static ScreenLayerMysekaiGateInvitationModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        System.Array.AsReadOnly<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public ScreenLayerMysekaiGateInvitationModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private void ApplyCurrentUnit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        if (x8 == 0) goto B11;

    B3:
        // cmp w9, w10
        if (ArmCondition.HS) goto B12;
        Mysekai.ScreenLayerMysekaiGateInvitationModel.GetUnitGateVisitCharacters(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        ScreenLayerMysekaiGateInvitationViewModel.SetUnitType(/* … */);
        if (x0 == 0) goto B8;
        ScreenLayerMysekaiGateInvitationViewModel.SetVisitGameCharacterUnitIdArray(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.SetCurrentUnitIndex);

    B8:
        return;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void CreateViewModel(Action<int> onSelectCharacter, Action onRefreshReserveWaitingTime, Action onReserve, Action onCancelReserve, Action onClickInfo, Action<int> onSwitchUnit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<ScreenLayerMysekaiGateInvitationViewModel>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.SetCurrentUnitIndex);

    B8:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.Dispose);

    B2:
        return;
    }

    private int[] GetUnitGateVisitCharacters(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMysekaiGateByUnitType(/* … */);
        if (x0 == 0) goto B17;
        Mysekai.MysekaiGateUtility.CreateMysekaiGateModel(/* … */);
        if (x0 == 0) goto B33;
        if (x21 != 0) goto B15;
        if (x8 == 0) goto B25;

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B11:
        if (w8 == 0) goto B27;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:

    B15:
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B19:
        if (w8 == 0) goto B31;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        if (x8 != 0) goto B10;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B33:
        UnresolvedCall();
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

    private int ResolveInitialUnitIndex(int gameCharacterUnitIdInInvitation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.LT) goto B7;
        CharacterUtility.GetCharacterUnitType(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B7;
        return Result();

    B7:
        return Result();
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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.MysekaiGateUtility.GetGateModelInSetting(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        // cmp w21, #1
        if (ArmCondition.LT) goto B25;
        CharacterUtility.GetCharacterUnitType(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B25;
        if (w8 == 0) goto B26;

    B18:
        if (x8 == 0) goto B6;

    B19:
        // cmp w9, w10
        if (ArmCondition.HS) goto B27;
        Mysekai.ScreenLayerMysekaiGateInvitationModel.GetUnitGateVisitCharacters(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B2;
        goto B3;

    B22:
        UnresolvedCall();
        if (x0 == 0) goto B3;

    B2:
        ScreenLayerMysekaiGateInvitationViewModel.SetGameCharacterUnitIdInInvitation(/* … */);

    B3:
        Mysekai.MysekaiGateUtility.GetReserveWaitingTime(/* … */);
        if (x0 == 0) goto B24;
        ScreenLayerMysekaiGateInvitationViewModel.SetReserveWaitingTime(/* … */);

    B24:
        return;

    B25:
        if (w8 != 0) goto B18;

    B26:
        UnresolvedCall();
        if (x8 != 0) goto B19;

    B6:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public void SwitchToUnit(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B10;
        // cmp w8, w20
        if (ArmCondition.LE) goto B9;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGateInvitationModel.ApplyCurrentUnit);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public int get_CurrentUnitIndex()
    {
        return Result();
    }

    public int get_GameCharacterUnitIdInInvitation()
    {
        return Result();
    }

    public MysekaiGateViewType get_GateViewType()
    {
        return Result();
    }

    public bool get_IsShuffleGate()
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

    private void set_CurrentUnitIndex(int value)
    {
        return;
    }

    private void set_GameCharacterUnitIdInInvitation(int value)
    {
        return;
    }

    private void set_IsShuffleGate(bool value)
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
