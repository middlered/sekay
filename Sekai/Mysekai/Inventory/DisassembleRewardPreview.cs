// Sekai.Mysekai.Inventory.DisassembleRewardPreview
namespace Sekai.Mysekai.Inventory;

class DisassembleRewardPreview
{
    public DisassembleRewardPreview()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public int Setup(UIPartsFixtureThumbnail.FixtureThumbnailData data, int selectedNum)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Inventory.DisassembleUtility.CalcDisassembleReward(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B40;
        goto B43;

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B40;

    B43:
        // cmp x27, x9
        if (ArmCondition.GE) goto B39;
        if (x9 == 0) goto B40;
        // cmp x27, x9
        if (ArmCondition.GE) goto B17;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B40;
        // cmp x27, x9
        if (ArmCondition.HS) goto B41;
        if (x24 == 0) goto B40;
        // cmp x27, x9
        if (ArmCondition.HS) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B46;

    B17:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B43;
        goto B40;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B23:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B40;
        // cmp x27, x8
        if (ArmCondition.HS) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B48;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B48;

    B30:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x22 == 0) goto B40;
        Mysekai.Inventory.DisassembleRewardPreviewItem.Setup(/* … */);
        if (x23 == 0) goto B40;
        // cmp x27, x8
        if (ArmCondition.HS) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B42;
        goto B38;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B38:
        UnresolvedCall();
        goto B42;

    B39:
        return Result();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

}
