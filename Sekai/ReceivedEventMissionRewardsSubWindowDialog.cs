// Sekai.ReceivedEventMissionRewardsSubWindowDialog
namespace Sekai;

class ReceivedEventMissionRewardsSubWindowDialog
{
    public ReceivedEventMissionRewardsSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public void Setup(ValueTuple<int, UserResource>[] rewards)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;

    B4:
        // cmp w23, w8
        if (ArmCondition.GE) goto B15;
        if (x8 == 0) goto B16;
        // cmp w23, w9
        if (ArmCondition.HS) goto B17;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B16;
        // cmp w23, w9
        if (ArmCondition.HS) goto B17;
        if (x22 == 0) goto B16;
        _ = UserResource.ResourceType;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x23 == 0) goto B16;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);
        if (x8 == 0) goto B16;
        // cmp w9, w8
        if (ArmCondition.LT) goto B4;

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

}
