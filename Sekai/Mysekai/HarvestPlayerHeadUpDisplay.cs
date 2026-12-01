// Sekai.Mysekai.HarvestPlayerHeadUpDisplay
namespace Sekai.Mysekai;

class HarvestPlayerHeadUpDisplay
{
    public HarvestPlayerHeadUpDisplay()
    {
        TailCall(Sekai.Mysekai.HeadUpDisplayBase..ctor);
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

    public void Init()
    {
        TailCall(Sekai.Mysekai.HeadUpDisplayBase.Setup);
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
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiStaminaView.Show);

    B2:
        UnresolvedCall();
    }

    public UniTask StaminaViewAnimation(StaminaData preStamina, StaminaData nextStamina, CancellationToken cancellationToken)
    {
        // Async MoveNext: 3220 bytes, 186 blocks, 78 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.HarvestUtility.GetBoostStaminaStockCount x2
        // Async call: Sekai.Mysekai.HarvestUtility.GetStaminaGageRate x2
        // Async call: Sekai.Mysekai.MysekaiStaminaView.UpdateStaminaGageRate x1
        // Async call: Sekai.Mysekai.MysekaiStaminaView.UpdateStaminaView x2
        // Async call: Sekai.Mysekai.StaminaData.get_SumStamina x2
        // Async call: UnityEngine.UI.Image.set_fillAmount x1
        // Generated implementations: 2, 3232 bytes total.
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

    public void UpdateStaminaDecreaseGage(float staminaRate)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B3:
        UnresolvedCall();
    }

    public void UpdateStaminaGage(float staminaRate)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B3:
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
