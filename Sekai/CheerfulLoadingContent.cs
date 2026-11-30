// Sekai.CheerfulLoadingContent
namespace Sekai;

class CheerfulLoadingContent
{
    public CheerfulLoadingContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(List<PlayerInfo> partyInfo, int eventId, int teamId, string teamName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x26 == 0) goto B18;
        // cmp w8, #1
        if (x23 == 0) goto B14;
        if (ArmCondition.LT) goto B15;
        goto B7;

    B6:
        // cmp x24, x8
        if (ArmCondition.GE) goto B15;

    B7:
        // cmp w8, w24
        if (ArmCondition.LE) goto B11;
        if (x25 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        MultiLiveLoadingPlayerCell.Setup(/* … */);
        goto B6;

    B11:
        if (x25 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B6;

    B14:
        if (ArmCondition.GE) goto B18;

    B15:
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        EventUtility.GetTeamFlagTexture(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public void UpdateProgress(int index, int progress)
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
