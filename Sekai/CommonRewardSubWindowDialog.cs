// Sekai.CommonRewardSubWindowDialog
namespace Sekai;

class CommonRewardSubWindowDialog
{
    public CommonRewardSubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Open()
    {
        return;
    }

    public override void OpenFromChain()
    {
        TailCall(Sekai.DialogBase.Open);
    }

    private void Setup(UserResource[] resources, int offset, string mainTextKey, bool isForceShowInnerText = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B32;
        // cmp w9, w10
        // cmp w9, #0
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x23 == 0) goto B32;
        CallIndirect(x9);
        // cmp w24, w8
        if (ArmCondition.GE) goto B37;
        goto B10;

    B34:
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);

    B8:
        UI.UIPartsThumbnailWithBalloon.SetSizeDelta(/* … */);

    B9:
        // cmp w24, w8
        if (ArmCondition.GE) goto B37;

    B10:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        // cmp w24, w8
        if (ArmCondition.HS) goto B33;
        if (x0 == 0) goto B32;
        _ = UserResource.ResourceType;
        // cmp w0, #3
        if (ArmCondition.NE) goto B16;
        // cmp w24, w8
        if (ArmCondition.HS) goto B33;
        if (x22 != 0) goto B34;
        goto B32;

    B16:
        // cmp w8, #4
        if (ArmCondition.NE) goto B20;
        // cmp w24, w8
        if (ArmCondition.HS) goto B33;
        if (x22 == 0) goto B32;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);
        goto B8;

    B20:
        // cmp w0, #0x3ea
        if (ArmCondition.NE) goto B26;
        // cmp w24, w8
        if (ArmCondition.HS) goto B33;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        if (x22 == 0) goto B32;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);
        goto B9;

    B26:
        // cmp w24, w8
        if (ArmCondition.HS) goto B33;
        if (x22 == 0) goto B32;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);
        goto B9;

    B37:
        if ((w8 & (1UL << 0)) == 0) goto B39;
        return;

    B39:
        TailCall(Sekai.DialogBase.Open);

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public void Setup(UserResource[] resources, int offset, DialogBase.OpenSE se, string mainTextKey = "MSG_RECEIVED_REWARD", bool isForceShowInnerText = false)
    {
        TailCall(Sekai.CommonRewardSubWindowDialog.Setup);
    }

    public void UpdateMessageText(string text)
    {
        if (x8 == 0) goto B3;
        SubWindowDialog.SetMessageBodyText(/* … */);
        _ = SubWindowDialog.IsMessageEmpty;
        if (x19 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

}
