// Sekai.FriendInviteRewardDialog
namespace Sekai;

class FriendInviteRewardDialog
{
    public FriendInviteRewardDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private UIPartsThumbnailWithBalloon CreateThumbnail(UserResource resource, bool canEnlarge)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x19 == 0) goto B18;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (x20 == 0) goto B18;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);
        if (w21 == 0) goto B25;
        goto B24;

    B7:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x20 == 0) goto B18;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);
        if (w21 == 0) goto B25;

    B24:
        UI.UIPartsThumbnailWithBalloon.SetSizeDelta(/* … */);

    B25:
        return Result();

    B11:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        if (x20 == 0) goto B18;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);
        return Result();

    B16:
        if (x20 == 0) goto B18;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    private void Initialize()
    {
        // Generated implementations: 2, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B11;
        goto B8;

    B7:

    B8:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void Setup(UserReceivedFriendInvitationCampaignMissionReward data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B6;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        FriendInviteRewardDialog.Initialize(/* … */);
        FriendInviteRewardDialog.UpdateRewardItemContent(/* … */);
        TailCall(Sekai.FriendInviteRewardDialog.UpdateBodyText);

    B6:
        UnresolvedCall();
    }

    private void UpdateBodyText()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x8 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B8;

    B6:
        System.String.Format(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B8:
        UnresolvedCall();
    }

    private void UpdateRewardItemContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w23, #7
        if (ArmCondition.LT) goto B21;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B69;
        if ((w8 & (1UL << 0)) == 0) goto B70;

    B15:
        if (w8 == 0) goto B71;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        goto B22;

    B21:
        // cmp w23, #1
        if (ArmCondition.LT) goto B68;

    B22:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w9 == 0) goto B73;
        FriendInviteRewardDialog.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        if (x22 == 0) goto B8;
        if (x0 == 0) goto B8;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B8;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        // cmp w23, #2
        if (ArmCondition.LT) goto B68;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B73;
        FriendInviteRewardDialog.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        if (x22 == 0) goto B8;
        if (x0 == 0) goto B8;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B8;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        // cmp w23, #2
        if (ArmCondition.EQ) goto B68;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w9, #3
        if (ArmCondition.LO) goto B73;
        FriendInviteRewardDialog.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        if (x22 == 0) goto B8;
        if (x0 == 0) goto B8;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B8;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        // cmp w23, #3
        if (ArmCondition.EQ) goto B68;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B73;
        FriendInviteRewardDialog.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        if (x22 == 0) goto B8;
        if (x0 == 0) goto B8;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B8;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        // cmp w23, #4
        if (ArmCondition.EQ) goto B68;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w9, #5
        if (ArmCondition.LO) goto B73;
        FriendInviteRewardDialog.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        if (x22 == 0) goto B8;
        if (x0 == 0) goto B8;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B8;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        // cmp w23, #5
        if (ArmCondition.EQ) goto B68;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w9, #6
        if (ArmCondition.LO) goto B73;
        FriendInviteRewardDialog.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        if (x21 == 0) goto B8;
        if (x0 == 0) goto B8;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B8;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);

    B68:
        return;

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B70:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B8:
        UnresolvedCall();

    B73:
        UnresolvedCall();
    }

    public bool get_IsFinished()
    {
        return Result();
    }

    private void set_IsFinished(bool value)
    {
        return;
    }

}
