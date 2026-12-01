// Sekai.Mysekai.FixturePutMarkerEffect
namespace Sekai.Mysekai;

class FixturePutMarkerEffect
{
    public FixturePutMarkerEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public static FixturePutMarkerEffect Create()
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

    public void HideEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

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

    private void SetEffect(Vector3Int gridSize, Vector3 position, Quaternion rotation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B13;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    private UniTask SetupEffect(string effectName)
    {
        // Async MoveNext: 1572 bytes, 83 blocks, 28 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetMysekaiPutMarkerFixtureEffect x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownload_Old x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1584 bytes total.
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

    public UniTask ShowEffect(Vector3Int gridSize, Vector3 position, string effectName)
    {
        // Async MoveNext: 1196 bytes, 65 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.FixturePutMarkerEffect.SetEffect x1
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

    public void ShowEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 2.
}
