// Sekai.GachaAllEmissionBonusDialog
namespace Sekai;

class GachaAllEmissionBonusDialog
{
    public GachaAllEmissionBonusDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetManager.Dispose);

    B4:
        UnresolvedCall();
    }

    public override void Open()
    {
        return;
    }

    public override void OpenFromChain()
    {
        TailCall(Sekai.DialogBase.Open);
    }

    private void Setup(UserResource[] resources, int offset, string mainTextKey, bool isForceShowInnerText = false, int[] obtainedCardIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B50;
        // cmp w9, w10
        // cmp w9, #0
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x24 == 0) goto B50;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B9:
        if (x8 == 0) goto B54;
        if ((w8 & (1UL << 0)) == 0) goto B55;

    B11:
        if (w8 == 0) goto B56;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B18:
        // cmp w26, w8
        if (ArmCondition.GE) goto B51;
        goto B24;

    B20:
        // cmp w26, w8
        if (ArmCondition.HS) goto B58;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);

    B22:
        UI.UIPartsThumbnailWithBalloon.SetSizeDelta(/* … */);

    B23:
        // cmp w26, w8
        if (ArmCondition.GE) goto B51;

    B24:
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B50;
        UI.UIPartsThumbnailWithBalloon.SetupFontAsset(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B34;
        // cmp w26, w8
        if (ArmCondition.GE) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w26, w8
        if (ArmCondition.HS) goto B58;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B32;
        // cmp w8, #4
        if (ArmCondition.NE) goto B49;

    B32:
        if (x25 == 0) goto B50;
        goto B35;

    B34:
        if (x0 == 0) goto B50;

    B35:

    B36:
        UnityEngine.Animator.Play(/* … */);
        // cmp w26, w8
        if (ArmCondition.HS) goto B58;
        if (x0 == 0) goto B50;
        _ = UserResource.ResourceType;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #4
        if (ArmCondition.NE) goto B42;
        // cmp w26, w8
        if (ArmCondition.HS) goto B58;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);
        goto B22;

    B42:
        // cmp w0, #0x3ea
        if (ArmCondition.NE) goto B47;
        // cmp w26, w8
        if (ArmCondition.HS) goto B58;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        AssetBundleNames.GetCommonMaterialThumbnailName(/* … */);
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);
        goto B23;

    B47:
        // cmp w26, w8
        if (ArmCondition.HS) goto B58;
        UI.UIPartsThumbnailWithBalloon.Setup(/* … */);
        goto B23;

    B49:
        if (x25 != 0) goto B36;

    B50:
        UnresolvedCall();

    B51:
        if ((w8 & (1UL << 0)) != 0) goto B53;
        DialogBase.Open(/* … */);

    B53:
        return;

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B55:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B58:
        UnresolvedCall();
    }

    public void Setup(UserResource[] resources, int offset, DialogBase.OpenSE se, string mainTextKey = "MSG_RECEIVED_REWARD", bool isForceShowInnerText = false, int[] obtainedCardIds)
    {
        TailCall(Sekai.GachaAllEmissionBonusDialog.Setup);
    }

    public void UpdateMessageText(string text)
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.SubWindowDialog.SetMessageBodyText);

    B2:
        UnresolvedCall();
    }

}
