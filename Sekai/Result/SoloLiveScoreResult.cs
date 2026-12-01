// Sekai.Result.SoloLiveScoreResult
namespace Sekai.Result;

class SoloLiveScoreResult
{
    public SoloLiveScoreResult()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public override float GetStartAnimationTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.AnimatorExtensions.GetAnimationClip(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.AnimationClip.length;
        _ = UnityEngine.Motion.apparentSpeed;
        return Result();

    B4:
        UnresolvedCall();
    }

    public UniTask PlayEndAnimation(CancellationToken token)
    {
        // Async MoveNext: 804 bytes, 39 blocks, 12 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOLocalMoveX x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.Transform.get_localPosition x1
        // Generated implementations: 3, 856 bytes total.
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

    public UniTask PlayStartAnimation(CancellationToken token)
    {
        // Async MoveNext: 1112 bytes, 65 blocks, 28 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 1124 bytes total.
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

    public void SetData(SoloLiveScoreResult.Data data)
    {
        if (x1 == 0) goto B36;
        if (x0 == 0) goto B36;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B36;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B36;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B36;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B36;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B36;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B36;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B36;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B38;
        if (x0 != 0) goto B17;
        goto B36;

    B38:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B36;

    B17:
        UnityEngine.GameObject.SetActive(/* … */);

    B18:
        // cmp w8, w9
        if (ArmCondition.GE) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        if (x0 == 0) goto B36;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);

    B22:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if ((w8 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B42:
        // cmp w8, #0

    B43:
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B36;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B36;
        TailCall(UnityEngine.GameObject.SetActive);

    B36:
        UnresolvedCall();
    }

    public void SetupAutoLiveView()
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void SetupNormalView()
    {
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void ShowFastRateFlick(int fastCount, int lateCount, int flick)
    {
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        if (w9 == 0) goto B8;
        if (w8 == 0) goto B11;
        if (x0 == 0) goto B14;
        UI.ImageFilled.set_FillAmount(/* … */);
        return;

    B8:
        if (w8 == 0) goto B13;
        if (x0 != 0) goto B12;

    B14:
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B14;

    B12:
        UI.ImageFilled.set_FillAmount(/* … */);
        return;

    B13:
        if (x0 != 0) goto B12;
        goto B14;
    }

    public void ShowScoreRank(ScoreRank scoreRank)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B6;
        System.String.ToLower(/* … */);
        System.String.Concat(/* … */);
        if (x19 == 0) goto B6;
        AtlasImage.set_SpriteName(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

}
