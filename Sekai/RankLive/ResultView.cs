// Sekai.RankLive.ResultView
namespace Sekai.RankLive;

class ResultView
{
    public ResultView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(ResultType resultType)
    {
        if (x0 == 0) goto B4;
        // cmp w1, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        // cmp w19, #2
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        // cmp w19, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

}
