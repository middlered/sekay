// Sekai.RankUp.RankUpPlayer
namespace Sekai.RankUp;

class RankUpPlayer
{
    public RankUpPlayer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public UniTask Play(CancellationToken token)
    {
        // Async MoveNext: 1220 bytes, 73 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1232 bytes total.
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

    public void Setup(int beforeRank, int afterRank)
    {
        if (x0 == 0) goto B4;
        TailCall(Sekai.RankUp.RankUpPlayerEffect.SetUp);

    B4:
        UnresolvedCall();
    }

    public void Setup(int beforeRank, int afterRank, int beforeBonus, int afterBonus)
    {
        if (x0 == 0) goto B4;
        TailCall(Sekai.RankUp.RankUpPlayerEffect.SetUp);

    B4:
        UnresolvedCall();
    }

    public bool get_CompleteAnimation()
    {
        return Result();
    }

}
