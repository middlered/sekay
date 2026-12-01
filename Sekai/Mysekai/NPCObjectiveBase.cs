// Sekai.Mysekai.NPCObjectiveBase
namespace Sekai.Mysekai;

class NPCObjectiveBase
{
    protected NPCObjectiveBase(NPCBehaviourReferences reference, NPCObjectiveType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        _ = System.Threading.CancellationTokenSource.Token;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B2:
        CallIndirect(x9);
        return;
    }

    public void TryCancel(out bool isCanceled)
    {
        CallIndirect(x9);
        if (w0 == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        return;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        return;
    }

    public NPCObjectiveType get_NpcObjectiveType()
    {
        return Result();
    }

    protected NPCBehaviourReferences get__reference()
    {
        return Result();
    }

    private void set_NpcObjectiveType(NPCObjectiveType value)
    {
        return;
    }

    private void set__reference(NPCBehaviourReferences value)
    {
        TailCall(Unresolved);
    }

}
