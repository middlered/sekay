// Sekai.ChallengeLivePlayDayRewardCell
namespace Sekai;

class ChallengeLivePlayDayRewardCell
{
    public ChallengeLivePlayDayRewardCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterChallengeLivePlayDayReward[] rewards, bool isGet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x19 == 0) goto B30;
        if (w8 == 0) goto B31;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x23 == 0) goto B30;
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B30;
        CallIndirect(x9);
        if (w21 == 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 == 0) goto B30;
        goto B22;

    B14:
        // cmp w9, #2
        if (ArmCondition.GE) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B21;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:

    B21:
        ColorUtility.Create(/* … */);
        if (x21 == 0) goto B30;

    B22:
        CallIndirect(x9);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.transform;
        // cmp w8, #2
        if (ArmCondition.LT) goto B26;
        if (x0 == 0) goto B30;
        goto B28;

    B26:
        if (x0 == 0) goto B30;

    B28:
        // cmp x9, x8
        if (ArmCondition.NE) goto B30;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

}
