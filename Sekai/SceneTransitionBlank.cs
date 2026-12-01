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

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        // cmp w8, #3
        if (ArmCondition.LE) goto B27;
        // cmp w8, #6
        if (ArmCondition.GT) goto B30;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B16;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B9;
        goto B13;

    B27:
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B18;
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        goto B20;

    B30:
        // cmp w8, #7
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #8
        if (ArmCondition.NE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        goto B20;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        goto B20;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        goto B20;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x19 == 0) goto B21;
        TailCall(Sekai.SceneManager.RequestScene);

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        goto B20;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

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
