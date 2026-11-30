// Sekai.MultiLoadingContent
namespace Sekai;

class MultiLoadingContent
{
    public MultiLoadingContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(List<PlayerInfo> partyInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B16;
        // cmp w8, #1
        if (x19 == 0) goto B14;
        if (ArmCondition.LT) goto B15;
        goto B7;

    B6:
        // cmp x20, x8
        if (ArmCondition.GE) goto B15;

    B7:
        // cmp w8, w20
        if (ArmCondition.LE) goto B11;
        if (x21 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MultiLiveLoadingPlayerCell.Setup(/* … */);
        goto B6;

    B11:
        if (x21 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B6;

    B14:
        if (ArmCondition.GE) goto B16;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void UpdateProgress(int index, float progress)
    {
        if (x8 == 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LS) goto B5;
        if (x0 == 0) goto B4;
        TailCall(Sekai.MultiLiveLoadingPlayerCell.UpdateProgress);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

}
