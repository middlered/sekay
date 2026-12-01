// Sekai.ResourcePool<__Il2CppFullySharedGenericType>
namespace Sekai;

class ResourcePool<__Il2CppFullySharedGenericType>
{
    void Sekai_ResourcePool___Il2CppFullySharedGenericType____ctor (Sekai_ResourcePool_T__o* __this, const MethodInfo_4989DEC* method) // Native signature
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    void Sekai_ResourcePool___Il2CppFullySharedGenericType____ctor (Sekai_ResourcePool_T__o* __this, int32_t capacity, const MethodInfo_4989E5C* method) // Native signature
    {
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public virtual void Add(T resource)
    {
        // cmp w22, #0
        UnresolvedCall();
        if (x20 == 0) goto B5;
        if ((w22 & (1UL << 31)) != 0) goto B3;

    B3:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        return;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public virtual void Clear()
    {
        if (x19 == 0) goto B6;
        UnresolvedCall();
        if (w0 == 0) goto B4;
        // cmp w2, #1
        if (ArmCondition.LT) goto B5;
        TailCall(System.Array.Clear);

    B4:

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public IEnumerator<T> GetEnumerator()
    {
        if (x0 == 0) goto B3;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public virtual T GetResource()
    {
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B4;
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        return Result();

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    private IEnumerator System.Collections.IEnumerable.GetEnumerator()
    {
        TailCall(Sekai.ResourcePool<__Il2CppFullySharedGenericType>.GetEnumerator);
    }

    public int get_Count()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public T get_Item(int index)
    {
        if (x0 == 0) goto B3;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

}
