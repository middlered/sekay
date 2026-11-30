// Sekai.UI.ResourceBoxReceiveCell
namespace Sekai.UI;

class ResourceBoxReceiveCell
{
    public ResourceBoxReceiveCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(MasterResourceBox resourceBox)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x22 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B7:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x21 == 0) goto B17;
        CallIndirect(x9);
        // cmp x23, x8
        if (ArmCondition.LT) goto B7;
        goto B16;

    B11:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B13:
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B17;
        TailJumpIndirect(x3);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

}
