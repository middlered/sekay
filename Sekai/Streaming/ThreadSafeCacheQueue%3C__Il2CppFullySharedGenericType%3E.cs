// Sekai.Streaming.ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>
namespace Sekai.Streaming;

class ThreadSafeCacheQueue<__Il2CppFullySharedGenericType>
{
    public ThreadSafeCacheQueue()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public T Dequeue()
    {
        UnresolvedCall();
        System.Threading.Monitor.Enter(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B2:
        System.Threading.Monitor.Exit(/* … */);

    B3:
        if (x22 != 0) goto B6;
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        return Result();

    B6:
        UnresolvedCall();
        goto B8;

    B7:
        UnresolvedCall();

    B8:

    B9:
        UnresolvedCall();
        goto B12;

    B11:
        UnresolvedCall();

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B2;
        goto B3;

    B16:
        UnresolvedCall();
        goto B11;
        if (w1 == 0) goto B11;
        UnresolvedCall();
    }

    public void Enqueue(T val)
    {
        System.Threading.Monitor.Enter(/* … */);
        // cmp w24, #0
        UnresolvedCall();
        if (x23 == 0) goto B9;
        if ((w24 & (1UL << 31)) != 0) goto B21;

    B21:
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;

    B4:
        System.Threading.Monitor.Exit(/* … */);

    B5:
        if (x19 != 0) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        return;

    B8:
        UnresolvedCall();
        goto B10;

    B9:
        UnresolvedCall();

    B10:

    B11:
        UnresolvedCall();
        goto B14;

    B13:
        UnresolvedCall();

    B14:
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        goto B5;

    B18:
        UnresolvedCall();
        goto B13;
        if (w1 == 0) goto B13;
        UnresolvedCall();
    }

    public T Peek()
    {
        UnresolvedCall();
        System.Threading.Monitor.Enter(/* … */);
        if (x0 == 0) goto B7;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Peek(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B2:
        System.Threading.Monitor.Exit(/* … */);

    B3:
        if (x22 != 0) goto B6;
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        return Result();

    B6:
        UnresolvedCall();
        goto B8;

    B7:
        UnresolvedCall();

    B8:

    B9:
        UnresolvedCall();
        goto B12;

    B11:
        UnresolvedCall();

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B2;
        goto B3;

    B16:
        UnresolvedCall();
        goto B11;
        if (w1 == 0) goto B11;
        UnresolvedCall();
    }

    public void RestoreCacheAll()
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.Threading.Monitor.Enter(/* … */);
        goto B4;

    B3:
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B13;
        // cmp w8, #0
        if (ArmCondition.LE) goto B26;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        goto B3;

    B26:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;

    B9:
        System.Threading.Monitor.Exit(/* … */);

    B10:
        if (x19 != 0) goto B14;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        return;

    B13:
        UnresolvedCall();
        goto B15;

    B14:
        UnresolvedCall();

    B15:

    B16:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        goto B10;

    B23:
        UnresolvedCall();
        goto B18;
        if (w1 == 0) goto B18;
        UnresolvedCall();
    }

    public int get_Count()
    {
        System.Threading.Monitor.Enter(/* … */);
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B2:
        System.Threading.Monitor.Exit(/* … */);

    B3:
        if (x19 != 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        goto B7;

    B7:
        // cmp w1, #1
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B2;
        goto B3;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
