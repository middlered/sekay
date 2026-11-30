// Sekai.Mysekai.MysekaiGateUnitDetailPreview
namespace Sekai.Mysekai;

class MysekaiGateUnitDetailPreview
{
    public MysekaiGateUnitDetailPreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask<FixtureController> CreateFixtureGateAsync(MysekaiGateModel mysekaiGateModel, CancellationToken ct)
    {
        // Async MoveNext: 920 bytes, 40 blocks, 13 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Sekai.Mysekai.FixtureController.SetupDummy x1
        // Async call: Sekai.Mysekai.FixtureFactory.CreateFixtureGateAsync x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.GetMysekaiGateFixtureId x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 1012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        Mysekai.Object3DPreview.Release(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        TailCall(Sekai.Extensions.TransformExtensions.DestroyAllChildren);

    B2:
        UnresolvedCall();
    }

    public UniTask PlayLevelUpEffectAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 2980 bytes, 161 blocks, 55 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.AssetManager.DisposeImmediate x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.Extensions.TransformExtensions.DestroyAllChildren x2
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.ArgumentNullException..ctor x4
        // Async call: System.String.Concat x2
        // Async call: System.String.Format x2
        // Async call: System.Type.GetTypeFromHandle x2
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x2
        // Async call: UnityEngine.Object.Instantiate<object> x2
        // Async call: UnityEngine.Object.op_Equality x4
        // Generated implementations: 2, 2992 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetupAsync(MysekaiGateModel mysekaiGateModel)
    {
        // Async MoveNext: 1108 bytes, 54 blocks, 20 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.MysekaiGateUnitDetailPreview.CreateFixtureGateAsync x1
        // Async call: Sekai.Mysekai.Object3DPreview.Setup x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.RectTransform.set_anchoredPosition x1
        // Generated implementations: 2, 1120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupPosition(bool isMaxLevel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B5;

    B4:
        return;

    B5:
        // cmp w20, #0
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);
    }

}
