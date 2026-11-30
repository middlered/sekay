// Sekai.Core.VirtualLive.LoadingTimeStack
namespace Sekai.Core.VirtualLive;

class LoadingTimeStack
{
    public LoadingTimeStack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public void Add(long startAt, long endAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LoadingTime>(/* … */);
        if (x22 == 0) goto B5;
        if (x21 == 0) goto B5;
        TailCall(System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue);

    B5:
        UnresolvedCall();
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear);

    B4:
        UnresolvedCall();
    }

    public LoadingTime Get()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public LoadingTime[] ToArray()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        TailCall(System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.ToArray);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public Queue<LoadingTime> get_LoadingTimeHistoryQueue()
    {
        return Result();
    }

    private void set_LoadingTimeHistoryQueue(Queue<LoadingTime> value)
    {
        TailCall(Unresolved);
    }

}
