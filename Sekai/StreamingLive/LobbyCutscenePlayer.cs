// Sekai.StreamingLive.LobbyCutscenePlayer
namespace Sekai.StreamingLive;

class LobbyCutscenePlayer
{
    public LobbyCutscenePlayer()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);

    B5:
        UnresolvedCall();
    }

    private void Bind(Animator animator, string key)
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
        if (x0 == 0) goto B19;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x21 == 0) goto B18;
        StreamingLive.LobbyCutscene.BindTimeline<object>(/* … */);
        goto B5;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B5:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if (w0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.SoundManager.UnloadSoundBundle);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private Animator GetAnimator(GameObject obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B5;
        return Result();

    B5:
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public UniTask PlayAsync(LobbyCutscenePlayer.CutsceneType cutsceneType)
    {
        // Async MoveNext: 1396 bytes, 90 blocks, 36 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.SoundManager.PlaySEOneShot x2
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Playables.PlayableDirector.get_state x1
        // Generated implementations: 2, 1408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlayLoop(LobbyCutscenePlayer.CutsceneType cutsceneType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B18:
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B6;
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Playables.PlayableDirector.set_extrapolationMode(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void SetActiveCutscene(LobbyCutscenePlayer.CutsceneType cutsceneType, bool isActiveCutscene, bool isActiveCloneAvatar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public void Setup(Transform root, GameObject lobby, AudienceAvatar audienceAvatar, GameObject camera)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x8 == 0) goto B47;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetStreamingLiveLobbyCutsceneBundleName(/* … */);
        StreamingLive.LobbyCutscenePlayer.TryLoadGameObject(/* … */);
        if (w0 == 0) goto B46;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x22 == 0) goto B47;
        _ = UnityEngine.GameObject.transform;
        if (x24 == 0) goto B47;
        StreamingLive.LobbyCutscene.Setup(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleNames.GetStreamingLiveLobbyCutsceneBundleName(/* … */);
        StreamingLive.LobbyCutscenePlayer.TryLoadGameObject(/* … */);
        if (w0 == 0) goto B46;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x25 == 0) goto B47;
        StreamingLive.LobbyCutscene.Setup(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetStreamingLiveLobbyCutsceneBundleName(/* … */);
        StreamingLive.LobbyCutscenePlayer.TryLoadGameObject(/* … */);
        if (w0 == 0) goto B19;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x26 == 0) goto B47;
        StreamingLive.LobbyCutscene.Setup(/* … */);

    B19:
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (x23 == 0) goto B47;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B27;
        goto B28;

    B27:
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B28:
        StreamingLive.LobbyCutscenePlayer.Bind(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B32;
        goto B61;

    B32:
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B61:
        StreamingLive.LobbyCutscenePlayer.Bind(/* … */);
        StreamingLive.LobbyCutscenePlayer.SetupCloneAvatar(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();

    B63:
        StreamingLive.LobbyCutscene.BindTimeline<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();

    B65:
        StreamingLive.LobbyCutscene.BindTimeline<object>(/* … */);
        if (w8 == 0) goto B40;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B66;
        goto B45;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B45;

    B66:
        if (x26 == 0) goto B47;
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();

    B69:
        StreamingLive.LobbyCutscene.BindTimeline<object>(/* … */);

    B45:
        StreamingLive.LobbyCutscenePlayer.SetupSe(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();

    B46:
        return;

    B47:
        UnresolvedCall();
    }

    public void SetupCloneAvatar(AudienceAvatar audienceAvatar)
    {
        if ((w8 & (1UL << 0)) == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B18:
        if (x20 != 0) goto B7;
        goto B15;

    B20:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;

    B3:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B15;

    B7:
        Avatar.AudienceAvatar.GetCloneAvatar(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B15;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        goto B14;

    B13:
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B14:
        StreamingLive.LobbyCutscenePlayer.Bind(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void SetupSe(string streamingLiveDataName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetStreamingLiveLobbySeName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.LoadSoundBundle(/* … */);

    B8:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        return;

    B14:
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    public void Skip(LobbyCutscenePlayer.CutsceneType cutsceneType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B17:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B13;
        return;

    B13:
        UnresolvedCall();
    }

    public void Stop(LobbyCutscenePlayer.CutsceneType cutsceneType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B17:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnityEngine.Playables.PlayableDirector.Stop(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private bool TryLoadGameObject(string bundleName, string resourceName, out GameObject prefab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleUtility.LoadGameObject(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(UnityEngine.Object.op_Inequality);

    B9:
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    public bool get_HasCutsceneAssets()
    {
        return Result();
    }

    private void set_HasCutsceneAssets(bool value)
    {
        return;
    }

}
