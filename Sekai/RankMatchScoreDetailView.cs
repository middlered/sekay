// Sekai.RankMatchScoreDetailView
namespace Sekai;

class RankMatchScoreDetailView
{
    public RankMatchScoreDetailView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(RankLiveResultResponse responseData)
    {
        if (x1 == 0) goto B30;
        if (x21 == 0) goto B30;
        if (x22 == 0) goto B30;
        if (x0 == 0) goto B30;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B30;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B30;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B30;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B30;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B30;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if (x0 != 0) goto B16;
        goto B30;

    B33:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B30;

    B16:
        UnityEngine.GameObject.SetActive(/* … */);

    B17:
        if (x0 == 0) goto B30;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B30;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B30;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B30;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B30;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B30;
        FillNumber.SetNumber(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        if (x0 == 0) goto B30;

    B27:
        TailCall(UnityEngine.GameObject.SetActive);

    B35:
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        if (x0 != 0) goto B27;

    B30:
        UnresolvedCall();

    B31:
        return;
    }

    public void SetupProfileButton(Action<long> onClick)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B7:
        UnresolvedCall();
    }

}
