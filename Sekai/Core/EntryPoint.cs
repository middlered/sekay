// Sekai.Core.EntryPoint
namespace Sekai.Core;

class EntryPoint
{
    public EntryPoint()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.EntryPoint.CreateController(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private UniTask<BaseController> CreateController()
    {
        // Async MoveNext: 2324 bytes, 158 blocks, 55 conditional branches.
        // Async call: CP.GameObjectUtility.Destroy x1
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x10
        // Async call: UnityEngine.GameObject.AddComponent<object> x9
        // Async call: UnityEngine.Object.FindObjectOfType<object> x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 3, 2504 bytes total.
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
        return Result();
    }

    public static PlayMode get_PlayMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static void set_PlayMode(PlayMode value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

}
