// Sekai.ReconnectSubWindowDialog
namespace Sekai;

class ReconnectSubWindowDialog
{
    public ReconnectSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public UniTask Setup(bool enableCancel = true, Action onClose)
    {
        // Async MoveNext: 1368 bytes, 97 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.SetActive x3
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Transform.get_parent x1
        // Generated implementations: 2, 1380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
