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
        // Async MoveNext: 2900 bytes, 233 blocks, 84 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x8
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Sekai.Core.Live.CutinView.CutinEffect.Execute x4
        // Async call: Sekai.Core.Live.CutinView.CutinEffect.SetSprite x4
        // Async call: Sekai.Live.LiveBundleBuildData.get_CutinDelayTime x2
        // Async call: Sekai.SoundManager.PlayIngameSEOneShot x4
        // Async call: Sekai.SoundManager.PlayIngameVoiceOneShot x4
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x4
        // Async call: System.String.Concat x4
        // Generated implementations: 2, 2912 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if (w8 == 0) goto B13;
        if (x24 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x24 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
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
        if (ArmCondition.LT) goto B16;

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

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x19 == 0) goto B20;
        TailCall(Sekai.AssetManager.Dispose);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x20 == 0) goto B6;
        if (w8 == 0) goto B6;
        if (w8 != 0) goto B6;
        if (x0 == 0) goto B25;
        _ = ParticleSystemController.IsPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B6:
        if (x20 == 0) goto B12;
        if (w8 == 0) goto B12;
        if (w8 != 0) goto B12;
        if (x0 == 0) goto B25;
        _ = ParticleSystemController.IsPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B12:
        if (x20 == 0) goto B18;
        if (w8 == 0) goto B18;
        if (w8 != 0) goto B18;
        if (x0 == 0) goto B25;
        _ = ParticleSystemController.IsPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B18;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B18:
        if (x19 == 0) goto B23;
        if (w8 == 0) goto B23;
        if (w8 != 0) goto B23;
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
        if (x8 == 0) goto B3;
        if (w8 == 0) goto B3;
        return Result();

    B3:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B6;
        return Result();

    B6:
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B9;
        return Result();

    B9:
        if (x8 == 0) goto B11;
        // cmp w8, #0
        return Result();

    B11:
        return Result();
    }

}
