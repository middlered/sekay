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
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B20;
        goto B40;

    B6:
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
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B17:
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B40;

    B20:
        // cmp x27, x9
        if (ArmCondition.LT) goto B6;
        goto B39;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B40;
        // cmp x27, x8
        if (ArmCondition.HS) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x22 == 0) goto B40;
        Mysekai.Inventory.DisassembleRewardPreviewItem.Setup(/* … */);
        if (x23 == 0) goto B40;
        // cmp x27, x8
        if (ArmCondition.HS) goto B41;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B4;
        goto B38;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B4;

    B38:
        UnresolvedCall();
        goto B4;

    B39:
        return Result();

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

}
