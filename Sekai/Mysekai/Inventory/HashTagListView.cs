// Sekai.Mysekai.Inventory.HashTagListView
namespace Sekai.Mysekai.Inventory;

class HashTagListView
{
    public HashTagListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return;

    B3:
        if (x0 == 0) goto B5;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B5:
        UnresolvedCall();
    }

    public void SetSEType(SeType seType)
    {
        return;
    }

    public UniTask Setup(UIPartsHashTagViewModel[] viewModels)
    {
        // Async MoveNext: 2152 bytes, 140 blocks, 52 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.FlowLayoutGroup.ForceUpdateLayoutImmediately x1
        // Async call: Sekai.UI.UIPartsHashTag.Hide x1
        // Async call: Sekai.UI.UIPartsHashTag.SetSE x1
        // Async call: Sekai.UI.UIPartsHashTag.Setup x1
        // Async call: Sekai.UI.UIPartsHashTag.Show x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Generated implementations: 2, 2164 bytes total.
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

}
