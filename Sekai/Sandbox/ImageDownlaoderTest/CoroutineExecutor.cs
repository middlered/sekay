// Sekai.Sandbox.ImageDownlaoderTest.CoroutineExecutor
namespace Sekai.Sandbox.ImageDownlaoderTest;

class CoroutineExecutor
{
    public CoroutineExecutor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    public void ExecuteCoroutineInExternal(IEnumerator coroutine)
    {
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

}
