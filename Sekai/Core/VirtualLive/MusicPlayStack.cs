// Sekai.Core.VirtualLive.MusicPlayStack
namespace Sekai.Core.VirtualLive;

class MusicPlayStack
{
    public MusicPlayStack()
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

    public void Add(long startAt, string musicTrackType, int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicPlay>(/* … */);
        if (x23 == 0) goto B5;
        UnresolvedCall();
        if (x22 == 0) goto B5;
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

    public MusicPlay Get()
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

    public MusicPlay[] ToArray()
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

    public Queue<MusicPlay> get_MusicHistoryQueue()
    {
        return Result();
    }

    private void set_MusicHistoryQueue(Queue<MusicPlay> value)
    {
        TailCall(Unresolved);
    }

}
