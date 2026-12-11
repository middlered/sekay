// Sekai.ScreenLayerPracticeItemSelect
namespace Sekai;

class ScreenLayerPracticeItemSelect
{
    public ScreenLayerPracticeItemSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CreateCellData()
    {
        // Generated implementations: 2, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B38;
        goto B4;

    B7:
        UnresolvedCall();

    B35:
        // cmp w27, w8
        if (ArmCondition.GE) goto B38;

    B4:
        if (x19 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterPracticeTicket(/* … */);
        if (x0 == 0) goto B19;
        if (w8 == 0) goto B37;
        if (x9 == 0) goto B19;
        if (x9 == 0) goto B19;
        // cmp w8, w9
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        CallConstructor<PracticeSelectNumberItemCellViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 != 0) goto B7;

    B19:
        UnresolvedCall();

    B38:
        if (w8 == 0) goto B40;
        if (x1 != 0) goto B42;
        goto B24;

    B40:
        UnresolvedCall();
        if (x1 != 0) goto B42;

    B24:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x1 != 0) goto B47;
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    protected override void CreateData()
    {
        ScreenLayerPracticeItemSelectBase.CreateData(/* … */);
        TailCall(Sekai.ScreenLayerPracticeItemSelect.CreateCellData);
    }

    protected override int GetMaxExpValue()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B27;
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B18;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CardUtility.GetCardLvMax(/* … */);
        CardUtility.GetNeedsCardLvUpExp(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        return Result();

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B27;
        UnresolvedCall();
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B14:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B26;

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B27;
        UnresolvedCall();
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B22:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayerPracticeItemSelectBase.OnBoot);
    }

    protected override void OnClickAuto()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        ScreenLayerPracticeItemSelectBase.CalcAutoExp(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        UI.ListView.OnExcuteAllCell(/* … */);
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    protected override void OnClickDecide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B13;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B10:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (x19 == 0) goto B13;
        TailCall(Sekai.Common2ButtonDialog.SetWordingText);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnClickReset()
    {
        TailCall(Sekai.ScreenLayerPracticeItemSelectBase.OnClickReset);
    }

    private void OnExecutePractice()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UserCardPracticeTicketRequest>(/* … */);
        if (w8 == 0) goto B16;
        if (x22 == 0) goto B17;

    B6:
        if (x21 != 0) goto B20;
        goto B34;

    B8:
        UnresolvedCall();
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (x20 == 0) goto B34;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B12:
        if (w8 == 0) goto B38;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        goto B33;

    B16:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B34;

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x20 == 0) goto B34;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;

    B24:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B34;
        if (x24 == 0) goto B34;
        UnresolvedCall();
        if (x20 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B35;
        // cmp x23, x8
        if (ArmCondition.HS) goto B38;
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LT) goto B24;

    B30:
        if (x8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<PostUserCardPracticeTicketAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B34;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnExecutedPracticeAPICallBackResponce(APICore<UserCardPracticeTicketRequest, UserCardPracticeTicketResponse> param)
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
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        // cmp w9, #0x12
        if (ArmCondition.NE) goto B15;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<PracticeResultSubWindowDialog.DataShip>(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B20;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Sekai.PracticeResultDialogBase<object>.Setup);

    B15:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x0 != 0) goto B19;

    B18:

    B19:
        System.String.op_Equality(/* … */);
        TailCall(Sekai.PracticeUtility.ShowErrorDialog);

    B20:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B6;
        TailCall(Sekai.CardThumbnailArea.Unload);

    B8:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnExitedPracticeResultCallBack()
    {
        TailJumpIndirect(x2);
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        TailCall(Sekai.ScreenLayerPracticeItemSelectBase.OnInitComponent);
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;
    }

    protected override void SetButtonCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        ScreenLayerPracticeItemSelectBase.SetButtonCallback(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    protected override void SetDataFromBootArgs(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B9;

    B8:
        return;

    B9:
        CallConstructor<ScreenLayerPracticeItemSelectBase.DataShip>(/* … */);
        return;
    }

    private void UpdateAutoButton(int lvAfter, int lvMax)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, w20
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B15;

    B14:

    B15:
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateCardLvGauge(int lvNow, int lvMax, int expNow, int expNeedNowLv, int expNeedNextLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w24, w23
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B6:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B13;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B10:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (x19 == 0) goto B13;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void UpdateDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        CallIndirect(x9);
        if (x20 == 0) goto B36;
        // cmp w0, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        CallIndirect(x9);
        if (x8 == 0) goto B36;
        if (x9 == 0) goto B18;
        if (x20 == 0) goto B26;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CardUtility.GetCardLvMax(/* … */);
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        CallIndirect(x9);
        CardUtility.GetCardLvFromExp(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        WordingManager.Get(/* … */);
        PaletteUtility.GetColorCode(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        UIPartsNumberChanger.SetUp(/* … */);
        CardUtility.GetNeedsCardLvUpExp(/* … */);
        // cmp w8, w20
        // cmp w21, w9
        CardUtility.GetNeedsCardLvUpExp(/* … */);
        ScreenLayerPracticeItemSelect.UpdateCardLvGauge(/* … */);
        PaletteUtility.GetColorCode(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B36;
        CardUtility.GetTotalPower(/* … */);
        if (x22 == 0) goto B36;
        UIPartsNumberChanger.SetUp(/* … */);
        ScreenLayerPracticeItemSelect.UpdateAutoButton(/* … */);
        goto B42;

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B36;
        UnresolvedCall();
        if (x20 == 0) goto B36;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B22:
        if (w8 == 0) goto B37;
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        goto B34;

    B26:
        UnresolvedCall();
        if (x8 == 0) goto B36;
        UnresolvedCall();
        if (x20 == 0) goto B36;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B30:
        if (w8 == 0) goto B37;
        UnresolvedCall();
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:

    B34:
        CP.LogUtility.LogError(/* … */);

    B42:
        return;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
    }

}
