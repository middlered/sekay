// Sekai.ChallengeLiveStageBadge
namespace Sekai;

class ChallengeLiveStageBadge
{
    public ChallengeLiveStageBadge()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(int stageNo, bool isEx = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B11;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        ColorUtility.GetChallengeStageColor(/* … */);
        if (x20 == 0) goto B11;
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

}
