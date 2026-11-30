// Sekai.ScreenMultiLiveResultMemberScoreSummaryPlayerCell
namespace Sekai;

class ScreenMultiLiveResultMemberScoreSummaryPlayerCell
{
    public ScreenMultiLiveResultMemberScoreSummaryPlayerCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MultiLivePartyMember member, bool disconnected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w22 & (1UL << 0)) != 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        ColorUtility.GetMultiLivePlayerColor(/* … */);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x0 == 0) goto B22;
        CallIndirect(x9);

    B12:
        if (x0 == 0) goto B22;

    B13:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B22;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B18:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        if (x0 != 0) goto B13;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

}
