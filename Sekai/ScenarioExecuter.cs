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
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.DontDestroyOnLoad);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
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
