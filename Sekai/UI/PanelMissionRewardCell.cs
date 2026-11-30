// Sekai.UI.PanelMissionRewardCell
namespace Sekai.UI;

class PanelMissionRewardCell
{
    public PanelMissionRewardCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public virtual void Initialize()
    {
        return;
    }

    public void Setup(PanelMissionRewardData rewardData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B11;
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B11;
        UIPartsThumbnail.SetQuantity(/* … */);
        _ = UserResource.ResourceType;
        // cmp w0, #0x28
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B12;
        CharacterUtility.GetMasterGameCharacter(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B11;
        System.String.Format(/* … */);
        if (x19 != 0) goto B13;

    B11:
        UnresolvedCall();

    B12:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x19 == 0) goto B11;

    B13:
        TailJumpIndirect(x3);
    }

}
