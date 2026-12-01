// Sekai.RankLive.RankIconView
namespace Sekai.RankLive;

class RankIconView
{
    static RankIconView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Animator.StringToHash(/* … */);
        UnityEngine.Animator.StringToHash(/* … */);
        return Result();
    }

    public RankIconView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void DeactiveAllClassView()
    {
        if (x8 == 0) goto B9;

    B2:
        // cmp w21, w9
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B9;
        // cmp w21, w9
        if (ArmCondition.HS) goto B11;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B2;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void LoadAndApplyBackgroundAsync(string assetBundleName)
    {
        // Generated implementations: 1, 252 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetRankLiveGradeBackgroundName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        TailCall(Sekai.AssetManager.LoadAssetBundleAsync);

    B6:
        UnresolvedCall();
    }

    private void LoadAndApplyRankIconAsync(string assetBundleName)
    {
        // Generated implementations: 1, 356 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetRankLiveGradeIconName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.AssetManager.LoadAssetBundleAsync);

    B6:
        UnresolvedCall();
    }

    public UniTask PlayAdditiveClassAnimationAsync(MasterRankMatchTier nextTier, CancellationToken ctx)
    {
        // Async MoveNext: 3428 bytes, 279 blocks, 106 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.RankMatchUtility.GetClassCountOf x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchGrade x1
        // Async call: Sekai.RankMatchUtility.IsBestGrade x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: UnityEngine.Animator.Play x1
        // Async call: UnityEngine.Behaviour.set_enabled x3
        // Async call: UnityEngine.Component.get_gameObject x6
        // Async call: UnityEngine.GameObject.SetActive x3
        // Async call: UnityEngine.GameObject.get_activeSelf x3
        // Generated implementations: 3, 3672 bytes total.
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

    public UniTask PlayRankDownAnimation(MasterRankMatchTier nextTier, CancellationToken ctx)
    {
        // Async MoveNext: 2844 bytes, 156 blocks, 49 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x3
        // Async call: Sekai.AssetBundleNames.GetRankLiveGradeIconName x2
        // Async call: Sekai.AssetManager.Dispose x1
        // Async call: Sekai.AssetManager.LoadAssetBundle<object> x1
        // Async call: Sekai.RankLive.RankIconView.ResetClassView x2
        // Async call: Sekai.RankMatchUtility.GetClassCountOf x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchGrade x2
        // Async call: Sekai.RankMatchUtility.GetRankMatchClassesOf x1
        // Async call: Sekai.RankMatchUtility.IsBestGrade x2
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Animator.Play x1
        // Async call: UnityEngine.Animator.SetBool x2
        // Async call: UnityEngine.UI.RawImage.set_texture x2
        // Generated implementations: 5, 3480 bytes total.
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

    public UniTask PlayRankUpAnimation(MasterRankMatchTier nextTier, CancellationToken ctx)
    {
        // Async MoveNext: 2624 bytes, 148 blocks, 46 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x3
        // Async call: Sekai.AssetBundleNames.GetRankLiveGradeIconName x2
        // Async call: Sekai.AssetManager.Dispose x1
        // Async call: Sekai.AssetManager.LoadAssetBundle<object> x1
        // Async call: Sekai.RankLive.RankIconView.ResetClassView x1
        // Async call: Sekai.RankLive.RankIconView.<>c__DisplayClass24_0..ctor x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchGrade x1
        // Async call: Sekai.RankMatchUtility.IsBestGrade x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: UnityEngine.Animator.Play x1
        // Async call: UnityEngine.Animator.SetBool x2
        // Async call: UnityEngine.UI.RawImage.set_texture x2
        // Generated implementations: 5, 3260 bytes total.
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

    public UniTask PlaySubtractionClassAnimation(MasterRankMatchTier nextTier, CancellationToken ctx)
    {
        // Async MoveNext: 3588 bytes, 304 blocks, 115 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.RankLive.RankIconView.<>c__DisplayClass21_0..ctor x1
        // Async call: Sekai.RankMatchUtility.GetClassCountOf x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchGrade x1
        // Async call: Sekai.RankMatchUtility.IsBestGrade x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x3
        // Async call: UnityEngine.Animator.Play x2
        // Async call: UnityEngine.Behaviour.set_enabled x3
        // Async call: UnityEngine.Component.get_gameObject x5
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.GameObject.get_activeSelf x3
        // Generated implementations: 3, 3832 bytes total.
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

    public void Refresh(MasterRankMatchSeason masterSeason, MasterRankMatchTier masterTier, bool showBackground)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        RankLive.RankIconView.LoadAndApplyRankIconAsync(/* … */);
        if (x22 == 0) goto B9;
        RankLive.RankIconView.LoadAndApplyBackgroundAsync(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        RankMatchUtility.GetClassCountOf(/* … */);
        RankMatchUtility.GetMasterRankMatchGrade(/* … */);
        RankMatchUtility.IsBestGrade(/* … */);
        RankLive.RankIconView.ResetClassView(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B9:
        UnresolvedCall();
    }

    private void RefreshClassView(MasterRankMatchTier masterTier)
    {
        RankMatchUtility.GetClassCountOf(/* … */);
        if (x21 == 0) goto B2;
        RankMatchUtility.GetMasterRankMatchGrade(/* … */);
        RankMatchUtility.IsBestGrade(/* … */);
        TailCall(Sekai.RankLive.RankIconView.ResetClassView);

    B2:
        UnresolvedCall();
    }

    public void RefreshNotFixed(MasterRankMatchSeason masterSeason)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        RankLive.RankIconView.LoadAndApplyRankIconAsync(/* … */);
        if (x20 == 0) goto B4;
        RankLive.RankIconView.LoadAndApplyBackgroundAsync(/* … */);

    B4:
        if (x8 == 0) goto B13;

    B6:
        // cmp w21, w9
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B13;
        // cmp w21, w9
        if (ArmCondition.HS) goto B16;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B6;

    B13:
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

    private void ResetClassView(int classCount, bool bestGrade)
    {
        if (x8 == 0) goto B9;

    B2:
        // cmp w23, w9
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B9;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B9;
        // cmp w23, w9
        if (ArmCondition.HS) goto B11;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        // cmp w23, w19
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B2;

    B9:
        UnresolvedCall();

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void SetLoopEffect(bool active)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetShowBackground(bool show)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public bool get_IsLoading()
    {
        // cmp w8, #0
        return Result();
    }

}
