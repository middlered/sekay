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
        // Async MoveNext: 1820 bytes, 111 blocks, 50 conditional branches.
        // Generated implementations: 2, 1832 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if (w8 == 0) goto B3;
        return Result();

    B3:
        if (x8 == 0) goto B5;
        // cmp w8, #0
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
