// Sekai.UI.UIPartsGetStamp
namespace Sekai.UI;

class UIPartsGetStamp
{
    public UIPartsGetStamp()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B4;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public UniTask Play()
    {
        // Async MoveNext: 2048 bytes, 131 blocks, 55 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.UI.CustomImage.SetActive x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 3, 2148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Skip()
    {
        if (x0 == 0) goto B2;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B2:
        return;
    }

}
