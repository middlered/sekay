// Sekai.PlayListGroupAreaView
namespace Sekai;

class PlayListGroupAreaView
{
    public PlayListGroupAreaView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask PlayReleaseAnimationIfNeeded()
    {
        // Async MoveNext: 1520 bytes, 101 blocks, 42 conditional branches.
        // Async call: Sekai.GroupAreaButton.PlayReleaseAnimationIfNeeded x2
        // Generated implementations: 2, 1532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetActiveAreaGroup(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void Setup(int leftAreaId, int rightAreaId, AreaTimeType areaTimeType, int currentAreaId, Action<int> onClickGroupArea)
    {
        if (x0 == 0) goto B3;
        GroupAreaButton.Setup(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.GroupAreaButton.Setup);

    B3:
        UnresolvedCall();
    }

    public bool get_IsPlayingReleaseAnimation()
    {
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return Result();

    B3:
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public GroupAreaButton get_LeftButton()
    {
        return Result();
    }

    public GroupAreaButton get_RightButton()
    {
        return Result();
    }

}
