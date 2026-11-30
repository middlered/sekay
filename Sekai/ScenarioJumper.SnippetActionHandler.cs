// Sekai.ScenarioJumper.SnippetActionHandler
namespace Sekai;

class ScenarioJumper.SnippetActionHandler
{
    public SnippetActionHandler(object object, IntPtr method)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        // cmp w22, #2
        if (ArmCondition.NE) goto B9;
        goto B10;

    B3:
        // cmp w22, #1
        if (ArmCondition.NE) goto B8;
        if (w8 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w21 == 0) goto B12;
        if (w0 == 0) goto B14;
        goto B10;

    B8:
        if (x21 == 0) goto B16;

    B9:

    B10:
        return Result();

    B11:
        goto B10;

    B12:
        if (w0 == 0) goto B15;
        goto B10;

    B14:
        goto B10;

    B15:
        goto B10;

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual IAsyncResult BeginInvoke(ScenarioSnippet snippet, int sequenceId, AsyncCallback callback, object object)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public virtual void EndInvoke(IAsyncResult result)
    {
        TailCall(Unresolved);
    }

    public virtual void Invoke(ScenarioSnippet snippet, int sequenceId)
    {
        TailJumpIndirect(x4);
    }

}
