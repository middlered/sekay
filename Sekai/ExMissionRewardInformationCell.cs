// Sekai.ExMissionRewardInformationCell
namespace Sekai;

class ExMissionRewardInformationCell
{
    public ExMissionRewardInformationCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(string description, UserResource resource, string title, bool showGetIcon)
    {
        if (x2 == 0) goto B8;
        _ = UserResource.ResourceType;
        // cmp w8, #0x3e5
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B8;
        goto B6;

    B4:
        if (x0 == 0) goto B8;

    B6:
        UIPartsRewardListCell.CreateCell(/* … */);
        if (x0 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

}
