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

    B2:
        // cmp w8, #6
        if (ArmCondition.HI) goto B7;
        TailJumpIndirect(x10);
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        goto B34;

    B7:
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
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        goto B34;
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        goto B34;
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        goto B34;
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        goto B34;
        if (x0 == 0) goto B35;
        CallIndirect(x9);
        if (x0 == 0) goto B35;
        goto B34;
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
