// Sekai.BinaryTreeNode<__Il2CppFullySharedGenericType>
namespace Sekai;

class BinaryTreeNode<__Il2CppFullySharedGenericType>
{
    public BinaryTreeNode(T value)
    {
        CallConstructor<System.Object>(/* … */);
        // cmp w26, #0
        UnresolvedCall();
        if ((w26 & (1UL << 31)) != 0) goto B2;
        goto B3;

    B2:
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void SetLeft(BinaryTreeNode<T> node)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void SetRight(BinaryTreeNode<T> node)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void SetValue(T value)
    {
        // cmp w25, #0
        UnresolvedCall();
        if ((w25 & (1UL << 31)) != 0) goto B2;
        goto B3;

    B2:
        UnresolvedCall();

    B3:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public BinaryTreeNode<T> get_LeftNode()
    {
        UnresolvedCall();
        return Result();
    }

    public BinaryTreeNode<T> get_RightNode()
    {
        UnresolvedCall();
        return Result();
    }

    public T get_Value()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void set_LeftNode(BinaryTreeNode<T> value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void set_RightNode(BinaryTreeNode<T> value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void set_Value(T value)
    {
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

}
