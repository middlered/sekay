// Sekai.RankLive.Matching.TopView
namespace Sekai.RankLive.Matching;

class TopView
{
    public TopView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ClearAllButtonCallback()
    {
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B9:
        UnresolvedCall();
    }

    public UniTask HideAsync(float animationTimeSec, CancellationToken ctx)
    {
        // Async MoveNext: 2136 bytes, 122 blocks, 40 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: DG.Tweening.DOTween.Sequence x1
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x2
        // Async call: DG.Tweening.ShortcutExtensions46.DOAnchorPosX x1
        // Async call: DG.Tweening.TweenCallback..ctor x2
        // Async call: DG.Tweening.TweenExtensions.Complete x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenExtensions.Play<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Append x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Join x2
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnStart<object> x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_transform x4
        // Async call: UnityEngine.RectTransform.get_rect x2
        // Async call: UnityEngine.Transform.get_parent x2
        // Generated implementations: 5, 2352 bytes total.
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

    public void SetNextPeriodText(string text)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B5:
        UnresolvedCall();
    }

    public UniTask ShowAsync(float animationTimeSec, CancellationToken ctx, TopView.ViewType viewType, MasterRankMatchSeason masterSeason)
    {
        // Async MoveNext: 4064 bytes, 277 blocks, 92 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: DG.Tweening.DOTween.Sequence x1
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x2
        // Async call: DG.Tweening.ShortcutExtensions46.DOAnchorPosX x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenExtensions.Complete x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: DG.Tweening.TweenExtensions.Play<object> x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Append x1
        // Async call: DG.Tweening.TweenSettingsExtensions.Join x2
        // Async call: DG.Tweening.TweenSettingsExtensions.OnStart<object> x1
        // Async call: Sekai.AssetBundleNames.GetRankLiveGradeIconName x1
        // Async call: Sekai.AssetBundleNames.GetRankLiveSeasonLogoName x1
        // Async call: Sekai.AssetManager.Dispose x1
        // Async call: Sekai.AssetManager.LoadAssetBundle<object> x1
        // Async call: Sekai.RankMatchUtility.GetPlayableEndTimeOf x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.DateTime.get_Day x1
        // Async call: System.DateTime.get_Hour x1
        // Async call: System.DateTime.get_Minute x1
        // Async call: System.DateTime.get_Month x1
        // Async call: System.DateTime.get_Year x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Async call: TMPro.TMP_Text.get_transform x2
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.get_gameObject x5
        // Async call: UnityEngine.Component.get_transform x4
        // Async call: UnityEngine.GameObject.SetActive x7
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.RectTransform.get_rect x2
        // Async call: UnityEngine.RectTransform.set_sizeDelta x1
        // Async call: UnityEngine.Sprite.get_rect x2
        // Async call: UnityEngine.Transform.get_parent x3
        // Async call: UnityEngine.UI.Graphic.get_rectTransform x1
        // Async call: UnityEngine.UI.Image.set_overrideSprite x1
        // Generated implementations: 4, 4432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public CustomButton get_BattleHistoryButton()
    {
        return Result();
    }

    public bool get_BlockRaycasts()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

    public Button.ButtonClickedEvent get_OnClickkInfo()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CustomButton get_RankingButton()
    {
        return Result();
    }

    public CustomButton get_StartMatchingButton()
    {
        return Result();
    }

    public void set_BlockRaycasts(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

}
