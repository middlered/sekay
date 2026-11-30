// Sekai.Mysekai.MysekaiStaminaView
namespace Sekai.Mysekai;

class MysekaiStaminaView
{
    public MysekaiStaminaView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask DecreaseStaminaView(float preStaminaRate, float currentStaminaRate, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1056 bytes, 65 blocks, 28 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFillAmount x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: UnityEngine.UI.Image.set_fillAmount x1
        // Generated implementations: 2, 1068 bytes total.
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

    public void Hide(Action onComplete)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public UniTask RefreshStaminaViewAsync(float prevNormal, float toNormal, CancellationToken cancellationToken)
    {
        // Async MoveNext: 2532 bytes, 160 blocks, 70 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: DG.Tweening.ShortcutExtensions46.DOFillAmount x1
        // Async call: Sekai.Mysekai.HarvestUtility.GetStaminaData x1
        // Async call: Sekai.Mysekai.MysekaiStaminaView.UpdateStaminaView x1
        // Async call: Sekai.Mysekai.MysekaiStaminaView.UpdateStaminaViewAll x1
        // Async call: Sekai.Mysekai.StaminaData..ctor x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Async call: UnityEngine.UI.Image.set_fillAmount x2
        // Generated implementations: 2, 2544 bytes total.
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

    private void SetStaminaGaugeColor(StaminaData staminaData, bool isForceBoostView = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #0
        // ccmp w22, #0, #0, le
        if ((w22 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:
        PaletteUtility.GetColor(/* … */);

    B5:
        if (x23 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B14;
        // cmp w21, #0
        // cmp w10, #0
        AtlasImage.set_SpriteName(/* … */);
        _ = Mysekai.StaminaData.IsEmptyStamina;
        if (w0 == 0) goto B11;
        if ((w20 & (1UL << 0)) != 0) goto B11;
        PaletteUtility.GetColor(/* … */);

    B11:
        if (x21 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        return;

    B14:
        UnresolvedCall();
    }

    public void Show(Action onComplete)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public UniTask StaminaGageChangeAnimation(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1148 bytes, 69 blocks, 29 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOPunchScale x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: UnityEngine.Component.get_transform x1
        // Generated implementations: 2, 1160 bytes total.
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

    public void UpdateStaminaDecreaseGage(float staminaRate)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B2:
        UnresolvedCall();
    }

    public void UpdateStaminaGage(float staminaRate)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B2:
        UnresolvedCall();
    }

    public void UpdateStaminaGageRate(StaminaData staminaData, float normalStaminaRate, float enhanceStaminaRate, float boostStaminaRate, bool isBoostMode = false)
    {
        Mysekai.HarvestUtility.GetBoostStaminaStockCount(/* … */);
        // cmp w0, #9
        if (ArmCondition.LE) goto B3;
        if (x0 == 0) goto B9;
        goto B8;

    B3:
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        if (x0 == 0) goto B9;
        // cmp w20, #0
        // cmp w8, #0
        goto B8;

    B6:
        if (x0 == 0) goto B9;
        // cmp w20, #0
        // cmp w8, #0

    B8:
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B9:
        UnresolvedCall();
    }

    public UniTask UpdateStaminaView(float preStaminaRate, float currentStaminaRate, CancellationToken cancellationToken, float duration = 0.5)
    {
        // Async MoveNext: 1052 bytes, 65 blocks, 28 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFillAmount x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: UnityEngine.UI.Image.set_fillAmount x1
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

    public void UpdateStaminaView(StaminaData staminaData, int boostStaminaStockCount, bool isForceBoostView = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.MysekaiStaminaView.SetStaminaGaugeColor(/* … */);
        // cmp w20, #1
        if (ArmCondition.LT) goto B8;
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmn w8, #9
        if (ArmCondition.HS) goto B12;
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        goto B14;

    B8:
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B12:
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B14:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B16;
        AtlasImage.set_SpriteName(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void UpdateStaminaViewAll(StaminaData currentStaminaData, int boostStaminaStockCount)
    {
        Mysekai.MysekaiStaminaView.UpdateStaminaView(/* … */);
        Mysekai.HarvestUtility.GetStaminaGageRate(/* … */);
        Mysekai.MysekaiStaminaView.UpdateStaminaGageRate(/* … */);
        // cmp w23, #1
        if (ArmCondition.LT) goto B3;
        if (x0 == 0) goto B4;

    B2:
        // cmp w19, #0
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B3:
        if (x0 != 0) goto B2;

    B4:
        UnresolvedCall();
    }

    public float get_CurrentGaugeRate()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
