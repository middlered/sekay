// Sekai.LiveResultLiveMission
namespace Sekai;

class LiveResultLiveMission
{
    public LiveResultLiveMission()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float CalcBonusProgress(float normalizeTime)
    {
        // cmp w9, w10
        // fcmp s0, s3
        // fcmp s0, #0.0
        // fcmp s0, s1
        return Result();
    }

    private float CalcNormalProgress(float normalizeTime)
    {
        // fcmp s0, s3
        // fcmp s0, #0.0
        // fcmp s0, s1
        return Result();
    }

    private void ChangeCompleteAnimation(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, w20
        if (ArmCondition.NE) goto B4;
        return;

    B4:
        if (w20 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        SoundManager.PlaySE(/* … */);
        // tst w8, #1

    B7:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        // cmp w8, #0
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);

    B8:
        UnresolvedCall();
    }

    private void ChangeRewardItemAnimation()
    {
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B36;
        if (x21 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B36;
        if (x21 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 != 0) goto B27;
        goto B36;

    B13:
        if (x8 == 0) goto B36;
        if (x20 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B36;
        if (x21 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B36;
        if (x21 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B36;

    B27:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.localPosition;
        DG.Tweening.ShortcutExtensions.DOLocalJump(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.localPosition;
        DG.Tweening.ShortcutExtensions.DOLocalJump(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Transform.localPosition;
        DG.Tweening.ShortcutExtensions.DOLocalJump(/* … */);
        return;

    B36:
        UnresolvedCall();
    }

    private LiveResultLiveMission.GaugeAnimationData GenerateBonusGaugeAnimationData(float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = MasterLiveMissionModel.Requirement;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = MasterLiveMissionModel.Requirement;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<LiveResultLiveMission.GaugeAnimationData>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    private LiveResultLiveMission.GaugeAnimationData GenerateNormalGaugeAnimationData(float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = MasterLiveMissionModel.Requirement;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = MasterLiveMissionModel.Requirement;
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<LiveResultLiveMission.GaugeAnimationData>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public void Initialize(int normal, int bonus, int remaining, bool isBoost, int rewardRate, int periodId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w22 == 0) goto B49;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterLiveMissionPeriods(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B49;
        UnresolvedCall();
        CallConstructor<LiveResultLiveMissionData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B50;
        if (x24 == 0) goto B50;
        if (x0 == 0) goto B50;
        // cmp w25, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        // cmp w25, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B50;
        if (x24 == 0) goto B50;
        if (x0 == 0) goto B50;
        // cmp w25, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B50;
        // cmp w25, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (w23 == 0) goto B15;

    B15:
        LiveResultLiveMission.SetBonusRemaining(/* … */);
        LiveResultLiveMission.SetBonusProgress(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        UserDataManager.GetLiveMission(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        MasterDataManager.GetNextLiveMission(/* … */);
        if (x0 == 0) goto B50;
        if (x21 == 0) goto B27;
        // cmp w9, w8
        if (ArmCondition.LE) goto B52;

    B22:
        // cmp w9, w12

    B52:
        // cmp w9, w8
        LiveResultLiveMission.SetComplete(/* … */);
        LiveResultLiveMission.UpdateMissionProgress(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B54;
        if (w8 == 0) goto B30;

    B25:
        System.Int32.ToString(/* … */);
        if (x21 != 0) goto B31;
        goto B50;

    B54:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B30:
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B50;

    B31:
        CallIndirect(x9);
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        LiveMissionItemThumbnail.UpdateThumbnail(/* … */);
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        LiveMissionItemThumbnail.UpdateThumbnail(/* … */);
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        _ = MasterLiveMissionModel.Exist;
        if (w8 == 0) goto B41;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        LiveMissionItemThumbnail.UpdateThumbnail(/* … */);
        goto B44;

    B41:
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.SetActive(/* … */);

    B44:
        if (x0 == 0) goto B50;
        // cmp w8, #0
        UIPartsBalloon.Fade(/* … */);
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B49;
        _ = MasterLiveMissionModel.Requirement;
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B50;
        CallIndirect(x9);
        LiveResultLiveMission.UpdateNormalGauge(/* … */);

    B49:
        return;

    B27:
        // cmp w9, w8
        if (ArmCondition.GT) goto B22;
        goto B52;

    B50:
        UnresolvedCall();
    }

    public UniTask LiveMissionPointAnimationProcess(float animationSec, CancellationToken token)
    {
        // Async MoveNext: 1584 bytes, 93 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.LiveResultLiveMission.CalcBonusProgress x1
        // Async call: Sekai.LiveResultLiveMission.CalcNormalProgress x1
        // Async call: Sekai.LiveResultLiveMission.SetEnableBalloon x1
        // Async call: Sekai.LiveResultLiveMission.UpdateMissionProgress x5
        // Async call: UnityEngine.Time.get_deltaTime x2
        // Generated implementations: 2, 1596 bytes total.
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

    private void SetBonusProgress(int progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B5:
        if (w8 == 0) goto B9;
        UnresolvedCall();
        if (x19 == 0) goto B8;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetBonusRemaining(int value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B5:
        if (w8 == 0) goto B9;
        UnresolvedCall();
        if (x19 == 0) goto B8;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetComplete(bool enable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        // cmp w19, #0
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B13;
        // cmp w19, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void SetEnableBalloon(bool enable)
    {
        if (x0 == 0) goto B5;
        // cmp w1, #0
        TailCall(Sekai.UIPartsBalloon.Fade);

    B5:
        UnresolvedCall();
    }

    public void SetFinalDisplay()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #0
        UIPartsBalloon.Fade(/* … */);
        LiveResultLiveMission.UpdateMissionProgress(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Animator.StopPlayback);

    B3:
        UnresolvedCall();
    }

    private void SetLivePointText(float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s0, s1
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    private void SetRequirementText(int value)
    {
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B2;
        CallIndirect(x9);
        return;

    B2:
        UnresolvedCall();
    }

    private void UpdateBonusGauge()
    {
        if (x0 == 0) goto B9;
        _ = LiveResultLiveMission.GaugeAnimationData.Progress;
        if (x19 == 0) goto B5;

    B8:
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B9:
        if (x19 != 0) goto B8;

    B5:
        UnresolvedCall();
    }

    public void UpdateBoostAnimation(float normalize)
    {
        // fcmp s0, s2
        // fcmp s0, #0.0
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s0, s1
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B6;
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    private void UpdateMissionProgress(float progress, bool isBonus, bool shouldExcecuteAnimation = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();

    B32:
        // fcmp s0, s8
        LiveResultLiveMission.ChangeCompleteAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        if (x0 == 0) goto B31;
        // fcmp s8, s0
        LiveResultLiveMissionData.UpdatePaidMissionMaster(/* … */);
        if (w20 == 0) goto B7;
        if (x0 == 0) goto B31;
        LiveResultLiveMissionData.UpdateBonusMissionMaster(/* … */);
        LiveResultLiveMission.GenerateBonusGaugeAnimationData(/* … */);
        goto B34;

    B7:
        if (x0 == 0) goto B31;
        LiveResultLiveMissionData.UpdateCurrentMissionMaster(/* … */);
        LiveResultLiveMission.GenerateNormalGaugeAnimationData(/* … */);

    B34:
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if (x23 == 0) goto B31;
        if (x0 == 0) goto B31;
        // cmp w24, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        // cmp w24, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B31;
        if (x23 == 0) goto B31;
        if (x0 == 0) goto B31;
        // cmp w24, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        // cmp w24, #1
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        SoundManager.PlaySE(/* … */);
        LiveResultLiveMission.ChangeRewardItemAnimation(/* … */);

    B35:
        LiveResultLiveMission.UpdateNormalGauge(/* … */);
        if (x0 == 0) goto B38;
        _ = LiveResultLiveMission.GaugeAnimationData.Progress;
        if (x21 != 0) goto B39;
        goto B31;

    B38:
        if (x21 == 0) goto B31;

    B39:
        UnityEngine.UI.Image.set_fillAmount(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B27;
        if (x8 != 0) goto B28;
        goto B31;

    B27:
        if (x8 == 0) goto B31;

    B28:
        // fcmp s0, s1
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B31;
        CallIndirect(x9);

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    private void UpdateNormalGauge()
    {
        if (x8 == 0) goto B3;
        if (x9 == 0) goto B10;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B10;

    B3:
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B10:
        _ = LiveResultLiveMission.GaugeAnimationData.Progress;
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.UI.Image.set_fillAmount);

    B7:
        UnresolvedCall();
    }

}
