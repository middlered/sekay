// Sekai.FriendInviteRewardDialog
namespace Sekai;

class FriendInviteRewardDialog
{
    public FriendInviteRewardDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private UIPartsThumbnailWithBalloon CreateThumbnail(UserResource resource)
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
        goto B10;

    B7:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x20 == 0) goto B18;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);

    B10:
        UI.UIPartsThumbnailWithBalloon.SetSizeDelta(/* … */);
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
        // Generated implementations: 2, 52 bytes total.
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
        // cmp w8, #0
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

    B2:
        if (x8 == 0) goto B8;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        FriendInviteRewardDialog.CreateThumbnail(/* … */);
        if (x0 == 0) goto B8;
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B8;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        return;

    B8:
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
