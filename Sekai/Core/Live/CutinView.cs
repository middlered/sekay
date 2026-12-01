// Sekai.Core.Live.CutinView
namespace Sekai.Core.Live;

class CutinView
{
    public CutinView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        if (x0 == 0) goto B2;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B2:
        if (x0 == 0) goto B4;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B4:
        if (x0 == 0) goto B6;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.Live.CutinView.CutinEffect.Clear);

    B8:
        return;
    }

    public void Execute(CutinData cutin)
    {
        // Async MoveNext: 2876 bytes, 231 blocks, 82 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x8
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Sekai.Core.Live.CutinView.CutinEffect.Execute x4
        // Async call: Sekai.Core.Live.CutinView.CutinEffect.SetSprite x4
        // Async call: Sekai.Live.LiveBundleBuildData.get_CutinDelayTime x2
        // Async call: Sekai.SoundManager.PlayIngameSEOneShot x4
        // Async call: Sekai.SoundManager.PlayIngameVoiceOneShot x4
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x4
        // Async call: System.String.Concat x4
        // Generated implementations: 2, 2888 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Live.CutinView.LoadCutinObject(/* … */);
        UnresolvedCall();
        Core.Live.CutinView.LoadCutinObject(/* … */);
        UnresolvedCall();
        Core.Live.CutinView.LoadCutinObject(/* … */);
        UnresolvedCall();
        Core.Live.CutinView.LoadCutinObject(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        TailCall(Sekai.Core.Live.CutinView.LoadCutinData);

    B5:
        UnresolvedCall();
    }

    private void LoadCardData(CutinCardData cardData)
    {
        // Generated implementations: 2, 172 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        System.String.Concat(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        AssetBundleManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.AssetBundle.LoadAllAssets<object>(/* … */);
        if (w9 == 0) goto B23;
        if (x1 != 0) goto B27;
        goto B24;

    B23:
        UnresolvedCall();
        if (x1 != 0) goto B27;

    B24:
        if (w10 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        AssetBundleResource.Unload(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void LoadCutinData(CutinData[] cutins)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B3:
        if (x8 == 0) goto B8;
        Core.Live.CutinView.LoadCardData(/* … */);
        // cmp w21, w8
        if (ArmCondition.HS) goto B9;
        if (x8 == 0) goto B8;
        Core.Live.CutinView.LoadCardData(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private CutinView.CutinEffect LoadCutinObject(string name)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleUtility.LoadGameObject(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Live.CutinView.CutinEffect>(/* … */);
        return Result();
    }

    public void Setup(LiveBootDataBase data)
    {
        TailCall(Unresolved);
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x19 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w21, w8
        if (ArmCondition.HS) goto B21;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w21, w8
        if (ArmCondition.HS) goto B21;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        AssetManager.Dispose(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B7;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B20;
        TailCall(Sekai.AssetManager.Dispose);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B25;
        _ = ParticleSystemController.IsPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B6:
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B25;
        _ = ParticleSystemController.IsPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B12:
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        if (x0 == 0) goto B25;
        _ = ParticleSystemController.IsPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B18;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B18:
        if (x19 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        if (x0 == 0) goto B25;
        _ = ParticleSystemController.IsPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B23:
        return;

    B24:
        TailCall(Sekai.Core.Live.CutinView.CutinEffect.Clear);

    B25:
        UnresolvedCall();
    }

    public bool get_IsAlreadyPlaying()
    {
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        return Result();

    B14:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        return Result();

    B17:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B20;
        return Result();

    B20:
        if (x8 == 0) goto B2;

    B2:
        return Result();
    }

}
