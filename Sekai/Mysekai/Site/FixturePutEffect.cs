// Sekai.Mysekai.Site.FixturePutEffect
namespace Sekai.Mysekai.Site;

class FixturePutEffect
{
    public FixturePutEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public static FixturePutEffect Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B6;
        _ = UnityEngine.GameObject.transform;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B6;
        UnityEngine.Transform.SetParent(/* … */);
        TailCall(UnityEngine.GameObject.AddComponent<object>);

    B6:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 != 0) goto B10;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B4;

    B10:
        _ = System.Threading.CancellationTokenSource.Token;
        if (w8 == 0) goto B13;
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B16;

    B13:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B14:
        if (x0 == 0) goto B18;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B16:
        if (x0 == 0) goto B18;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();
        return;

    B18:
        UnresolvedCall();
    }

    public void PlayPutSound(int putSoundId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMysekaiFixturePutSound(/* … */);
        if (x0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void SetEffect(GameObject effect, Vector3Int gridSize, Vector3 position, Quaternion rotation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B9;
        UnityEngine.Transform.set_rotation(/* … */);
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    private UniTask SetupPutEffect()
    {
        // Async MoveNext: 2244 bytes, 120 blocks, 44 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiPutFixtureEffect x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownload_Old x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 2364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowFieldPutEffect(Vector3Int gridSize, Vector3 position, int putSoundId, bool clone = false)
    {
        // Async MoveNext: 1504 bytes, 85 blocks, 34 conditional branches.
        // Async call: Sekai.Mysekai.Site.FixturePutEffect.PlayPutSound x1
        // Async call: Sekai.Mysekai.Site.FixturePutEffect.SetEffect x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.Destroy x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Generated implementations: 2, 1516 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowWallPutEffect(Vector3Int gridSize, Vector3 position, Direction direction, int putSoundId)
    {
        // Async MoveNext: 1500 bytes, 85 blocks, 33 conditional branches.
        // Async call: Sekai.Mysekai.Site.FixturePutEffect.PlayPutSound x1
        // Async call: Sekai.Mysekai.Site.FixturePutEffect.SetEffect x1
        // Async call: UnityEngine.Quaternion.Internal_FromEulerRad x4
        // Generated implementations: 2, 1512 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
