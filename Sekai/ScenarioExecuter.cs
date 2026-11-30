// Sekai.ScenarioExecuter
namespace Sekai;

class ScenarioExecuter
{
    public ScenarioExecuter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B4;
        TailCall(UnityEngine.Object.DontDestroyOnLoad);

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DontDestroyOnLoad);
    }

    public void Execute(IEnumerator func)
    {
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public IEnumerator InternalProcess(IEnumerator func)
    {
        // Generated implementations: 6, 220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void OnDestroy()
    {
        TailCall(UnityEngine.MonoBehaviour.StopAllCoroutines);
    }

}
