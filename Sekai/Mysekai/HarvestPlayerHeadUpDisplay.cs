// Sekai.Mysekai.HarvestPlayerHeadUpDisplay
namespace Sekai.Mysekai;

class HarvestPlayerHeadUpDisplay
{
    public HarvestPlayerHeadUpDisplay()
    {
        TailCall(Sekai.Mysekai.HeadUpDisplayBase..ctor);
    }

    private static List<ValueTuple<StaminaData, float, float>> CreateStaminaDecreaseSteps(StaminaData beforeStamina, StaminaData afterStamina)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w25, #1
        if (ArmCondition.LT) goto B20;
        Mysekai.HarvestUtility.GetBoostStaminaPerGauge(/* … */);
        Mysekai.HarvestUtility.GetCurrentStaminaGageRate(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        // fcmp s11, #0.0
        if (ArmCondition.GE) goto B10;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B13;
        goto B12;

    B10:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B14;

    B12:
        // tst x8, #1
        goto B15;

    B13:
        goto B15;

    B14:

    B15:
        // fcmp d0, d1
        // cmp w20, w19
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        // cmp w19, w20
        if (ArmCondition.LE) goto B19;

    B18:
        // cmp w26, w24
        CallConstructor<Mysekai.StaminaData>(/* … */);
        // cmp w24, w8
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w21, w24
        if (ArmCondition.GT) goto B18;

    B19:
        // cmp w24, #0
        if (ArmCondition.GT) goto B28;

    B20:
        CallConstructor<Mysekai.StaminaData>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        // cmp w19, #1
        if (ArmCondition.LT) goto B23;
        Mysekai.HarvestUtility.GetCurrentStaminaGageRate(/* … */);
        goto B24;

    B23:

    B24:
        Mysekai.HarvestUtility.GetCurrentStaminaGageRate(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();
        // cmp w19, #0
        if (ArmCondition.GT) goto B28;

    B26:
        CallConstructor<Mysekai.StaminaData>(/* … */);
        Mysekai.HarvestUtility.GetCurrentStaminaGageRate(/* … */);
        Mysekai.HarvestUtility.GetCurrentStaminaGageRate(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B29;
        UnresolvedCall();

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

    public UniTask DecreaseStaminaAnimation(StaminaData currentData, StaminaData prevData, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1232 bytes, 66 blocks, 28 conditional branches.
        // Async call: Sekai.Mysekai.HarvestUtility.GetStaminaGageRate x2
        // Generated implementations: 2, 1244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask DecreaseStaminaAnimationOverGages(StaminaData beforeStamina, StaminaData afterStamina, float decreaseGageAwaitTime, CancellationToken cancellationToken)
    {
        // Async MoveNext: 3612 bytes, 204 blocks, 83 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.CreateStaminaDecreaseSteps x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.SetupStaminaGage x1
        // Async call: Sekai.Mysekai.HarvestUtility.GetBoostStaminaStockCount x1
        // Async call: Sekai.Mysekai.MysekaiStaminaView.UpdateStaminaView x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.UI.Image.set_fillAmount x2
        // Generated implementations: 2, 3624 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void Hide()
    {
        // Generated implementations: 1, 8 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiStaminaView.Hide);

    B4:
        UnresolvedCall();
    }

    public void HideBulkHarvestChargeGauge()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.BulkHarvestChargeGaugeView.Hide);

    B8:
        UnresolvedCall();
    }

    public void Init()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        Mysekai.HeadUpDisplayBase.Setup(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x19 == 0) goto B9;
        Mysekai.BulkHarvestChargeGaugeView.LoadMaxEffect(/* … */);
        TailCall(Sekai.Mysekai.BulkHarvestChargeGaugeView.HideImmediate);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void LackOfStamina()
    {
        CallIndirect(x9);
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOShakePosition(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void RefreshStamina(StaminaData staminaData, int boostStaminaStockCount)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiStaminaView.UpdateStaminaView);

    B5:
        UnresolvedCall();
    }

    public UniTask RefreshStaminaViewAsync(float prevNormal, float toNormal, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1092 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetupStaminaGage(StaminaData staminaData)
    {
        Mysekai.HarvestUtility.GetBoostStaminaStockCount(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.MysekaiStaminaView.UpdateStaminaView(/* … */);
        Mysekai.HarvestUtility.GetStaminaGageRate(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiStaminaView.UpdateStaminaGageRate);

    B3:
        UnresolvedCall();
    }

    public override void Show()
    {
        Mysekai.HeadUpDisplayBase.Show(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiStaminaView.Show);

    B2:
        UnresolvedCall();
    }

    public void ShowBulkHarvestChargeGauge()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        Mysekai.HeadUpDisplayBase.Show(/* … */);
        if (x0 == 0) goto B13;
        _ = Mysekai.MysekaiStaminaView.IsShowing;
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B13;
        Mysekai.MysekaiStaminaView.Hide(/* … */);

    B10:
        if (x0 == 0) goto B13;
        Mysekai.BulkHarvestChargeGaugeView.SetRate(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.BulkHarvestChargeGaugeView.Show);

    B13:
        UnresolvedCall();
    }

    public UniTask StaminaViewAnimation(StaminaData preStamina, StaminaData nextStamina, CancellationToken cancellationToken)
    {
        // Async MoveNext: 3200 bytes, 183 blocks, 76 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.UpdateStaminaDecreaseGage x1
        // Async call: Sekai.Mysekai.HarvestUtility.GetBoostStaminaStockCount x2
        // Async call: Sekai.Mysekai.HarvestUtility.GetStaminaGageRate x2
        // Async call: Sekai.Mysekai.MysekaiStaminaView.UpdateStaminaGageRate x1
        // Async call: Sekai.Mysekai.MysekaiStaminaView.UpdateStaminaView x2
        // Async call: Sekai.Mysekai.StaminaData.get_SumStamina x2
        // Generated implementations: 2, 3212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateBulkHarvestChargeGauge(float rate)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.BulkHarvestChargeGaugeView.SetRate);

    B8:
        UnresolvedCall();
    }

    public void UpdateStaminaDecreaseGage(float staminaRate)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiStaminaView.UpdateStaminaDecreaseGage);

    B5:
        UnresolvedCall();
    }

    public void UpdateStaminaGage(float staminaRate)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiStaminaView.UpdateStaminaGage);

    B5:
        UnresolvedCall();
    }

    public void UpdateStaminaGateRate(StaminaData staminaData, float normalStaminaRate, float enhanceStaminaRate, float boostStaminaRate)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiStaminaView.UpdateStaminaGageRate);

    B5:
        UnresolvedCall();
    }

}
