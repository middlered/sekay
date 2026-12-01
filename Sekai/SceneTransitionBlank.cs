// Sekai.SceneTransitionBlank
namespace Sekai;

class SceneTransitionBlank
{
    public SceneTransitionBlank()
    {
        TailCall(Sekai.SceneEntryPoint..ctor);
    }

    private void CleanUpMemory()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        SoundManager.UnloadSoundBundleAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        SoundManager.ClearUnloadIgnoreSoundBundle(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        AssetManager.ClearBundleElementCacheAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B7:
        if (w8 == 0) goto B13;

    B8:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B9:
        if (x19 != 0) goto B15;
        goto B26;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B14:
        UnresolvedCall();
        if (x19 == 0) goto B26;

    B15:
        AssetManager.ForceDisposeAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        AssetBundleManager.CleanUpMemory(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        MasterDataManager.DisposeSnippetCache(/* … */);
        UnityEngine.Resources.UnloadUnusedAssets(/* … */);
        if (w8 == 0) goto B24;
        CP.ExpandableCacheBase.CleanupAll(/* … */);
        if (w8 == 0) goto B25;

    B19:
        Core.Rendering.RenderConfig.DestroySekaiRenderers(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        System.GC.Collect(/* … */);
        System.GC.WaitForPendingFinalizers(/* … */);
        System.GC.Collect(/* … */);
        TailCall(CP.SystemUtility.GCCollect);

    B24:
        UnresolvedCall();
        CP.ExpandableCacheBase.CleanupAll(/* … */);
        if (w8 != 0) goto B19;

    B25:
        UnresolvedCall();
        goto B19;

    B26:
        UnresolvedCall();
    }

    private UniTask CleanUpMemoryAsync()
    {
        // Async MoveNext: 2088 bytes, 127 blocks, 53 conditional branches.
        // Async call: CP.ExpandableCacheBase.CleanupAll x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Cysharp.Threading.Tasks.UnityAsyncExtensions.ToUniTask x1
        // Async call: Sekai.AssetBundleManager.CleanUpMemory x1
        // Async call: Sekai.AssetManager.ClearBundleElementCacheAll x1
        // Async call: Sekai.AssetManager.ForceDisposeAll x1
        // Async call: Sekai.Core.Rendering.RenderConfig.DestroySekaiRenderers x1
        // Async call: Sekai.MasterDataManager.DisposeSnippetCache x1
        // Async call: Sekai.SoundManager.ClearUnloadIgnoreSoundBundle x1
        // Async call: Sekai.SoundManager.UnloadSoundBundleAll x1
        // Async call: UnityEngine.Resources.UnloadUnusedAssets x1
        // Generated implementations: 2, 2100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ForceGC()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.GC.Collect(/* … */);
        System.GC.WaitForPendingFinalizers(/* … */);
        TailCall(System.GC.Collect);
    }

    private UniTask ForceGCAsync()
    {
        // Async MoveNext: 1080 bytes, 58 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.RunOnThreadPool x1
        // Async call: System.Action..ctor x1
        // Async call: System.GC.Collect x2
        // Generated implementations: 2, 1092 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ForceLoadAggregatablesPluginIfNeeded()
    {
        return;
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        // cmp w8, #4
        if (ArmCondition.GT) goto B36;
        // cmp w8, #1
        if (ArmCondition.GT) goto B40;
        if (w8 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        goto B50;

    B36:
        // cmp w8, #7
        if (ArmCondition.GT) goto B44;
        // cmp w8, #5
        // ccmp w8, #7, #4, ne
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        goto B50;

    B40:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #4
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        goto B50;

    B44:
        // cmp w8, #8
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #9
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        goto B50;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        goto B50;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x19 == 0) goto B21;
        TailCall(Sekai.SceneManager.RequestScene);

    B21:
        UnresolvedCall();
    }

    private IEnumerator ToInGame()
    {
        // Generated implementations: 7, 660 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private UniTask ToMusicScoreMaker()
    {
        // Async MoveNext: 1140 bytes, 66 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.SceneManager.RequestScene x1
        // Generated implementations: 2, 1152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator ToMysekai()
    {
        // Generated implementations: 6, 368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator ToOutGame()
    {
        // Generated implementations: 6, 444 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator ToTitle()
    {
        // Generated implementations: 6, 328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator ToVRMode()
    {
        // Generated implementations: 7, 608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private IEnumerator ToVirtualLiveLobby()
    {
        // Generated implementations: 6, 328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

}
