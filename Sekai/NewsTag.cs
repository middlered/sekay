// Sekai.NewsTag
namespace Sekai;

class NewsTag
{
    public NewsTag()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(NewsTag.TagType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B38;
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

    B38:
        // cmp w20, #3
        if (ArmCondition.LE) goto B45;
        // cmp w20, #5
        if (ArmCondition.GT) goto B51;
        // cmp w20, #4
        if (ArmCondition.EQ) goto B58;
        // cmp w20, #5
        if (ArmCondition.NE) goto B57;
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        goto B34;

    B45:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B54;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B60;
        // cmp w20, #3
        if (ArmCondition.NE) goto B57;
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        goto B34;

    B51:
        // cmp w20, #6
        if (ArmCondition.EQ) goto B59;
        // cmp w20, #7
        if (ArmCondition.NE) goto B57;
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        goto B34;

    B54:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        goto B34;

    B57:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B35;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B12:
        if (w8 == 0) goto B36;
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);
        return;

    B58:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        goto B34;

    B59:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        goto B34;

    B60:
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;

    B34:
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
    }

}
