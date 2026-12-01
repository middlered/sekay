// Sekai.BinaryTree<__Il2CppFullySharedGenericType>
namespace Sekai;

class BinaryTree<__Il2CppFullySharedGenericType>
{
    public BinaryTree()
    {
        TailCall(System.Object..ctor);
    }

    public bool Add(T value)
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B3;

    B2:

    B3:
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B15;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w10 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        // cmp w9, #0
        if ((w9 & (1UL << 31)) != 0) goto B12;

    B12:
        UnresolvedCall();
        if (w8 == 0) goto B23;
        // cmp w8, #0
        UnresolvedCall();
        if (x8 != 0) goto B7;
        goto B16;

    B15:

    B16:
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B24;
        CallConstructor<BinaryTreeNode<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B25;

    B20:
        if (x20 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        if ((w10 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        goto B27;

    B23:
        goto B34;

    B24:
        UnresolvedCall();
        CallConstructor<BinaryTreeNode<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 != 0) goto B20;

    B25:
        UnresolvedCall();
        goto B33;

    B26:

    B27:
        // cmp w8, #0
        if ((w8 & (1UL << 31)) != 0) goto B29;

    B29:
        UnresolvedCall();
        if ((w9 & (1UL << 31)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        goto B32;

    B39:
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:

    B34:
        // cmp x9, x8
        if (ArmCondition.NE) goto B36;
        return Result();

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
    }

    Sekai_BinaryTreeNode_T__o* Sekai_BinaryTree___Il2CppFullySharedGenericType___Find (Sekai_BinaryTree_T__o* __this, Sekai_BinaryTreeNode_T__o* parent, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value, const MethodInfo_47951A8* method) // Native signature
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B18;
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if ((w10 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        goto B8;

    B6:
        goto B18;

    B7:

    B8:
        // cmp w9, #0
        if ((w9 & (1UL << 31)) != 0) goto B10;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B13;
        if (w8 == 0) goto B18;
        goto B14;

    B13:

    B14:
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        if ((w9 & (1UL << 31)) != 0) goto B16;
        goto B17;

    B16:
        UnresolvedCall();

    B17:
        BinaryTree<__Il2CppFullySharedGenericType>.Find(/* … */);

    B18:
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        return Result();

    B20:
        UnresolvedCall();
    }

    Sekai_BinaryTreeNode_T__o* Sekai_BinaryTree___Il2CppFullySharedGenericType___Find (Sekai_BinaryTree_T__o* __this, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value, const MethodInfo_479498C* method) // Native signature
    {
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B3;
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B4;
        goto B5;

    B3:
        goto B6;

    B4:
        UnresolvedCall();

    B5:
        BinaryTree<__Il2CppFullySharedGenericType>.Find(/* … */);

    B6:
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o Sekai_BinaryTree___Il2CppFullySharedGenericType___GetMinValue (Sekai_BinaryTree_T__o* __this, Sekai_BinaryTreeNode_T__o* node, const MethodInfo_4795440* method) // Native signature
    {
        if (x1 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        return Result();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.NullReferenceException>(/* … */);
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o Sekai_BinaryTree___Il2CppFullySharedGenericType___GetMinValue (Sekai_BinaryTree_T__o* __this, const MethodInfo_4794ACC* method) // Native signature
    {
        BinaryTree<__Il2CppFullySharedGenericType>.GetMinValue(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    System_Collections_Generic_List_BinaryTreeNode_T___o* Sekai_BinaryTree___Il2CppFullySharedGenericType___GetTraversalNodes (Sekai_BinaryTree_T__o* __this, const MethodInfo_4794B68* method) // Native signature
    {
        if (x8 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        BinaryTree<__Il2CppFullySharedGenericType>.GetTraversalNodes(/* … */);
        return Result();

    B4:
        return Result();
    }

    void Sekai_BinaryTree___Il2CppFullySharedGenericType___GetTraversalNodes (Sekai_BinaryTree_T__o* __this, Sekai_BinaryTreeNode_T__o* node, System_Collections_Generic_List_BinaryTreeNode_T___o** list, const MethodInfo_4795648* method) // Native signature
    {
        if (x1 == 0) goto B5;

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        BinaryTree<__Il2CppFullySharedGenericType>.GetTraversalNodes(/* … */);
        if (x0 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B2;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    Sekai_BinaryTreeNode_T__o* Sekai_BinaryTree___Il2CppFullySharedGenericType___Remove (Sekai_BinaryTree_T__o* __this, Sekai_BinaryTreeNode_T__o* parent, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value, const MethodInfo_4794C14* method) // Native signature
    {
        if ((w9 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        goto B3;

    B2:

    B3:
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x19 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        if ((w10 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        goto B8;

    B7:

    B8:
        // cmp w9, #0
        if ((w9 & (1UL << 31)) != 0) goto B10;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B14;
        if (w8 == 0) goto B16;
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        if ((w9 & (1UL << 31)) != 0) goto B22;
        goto B23;

    B14:
        UnresolvedCall();
        // cmp w8, #0
        UnresolvedCall();
        if ((w9 & (1UL << 31)) != 0) goto B25;
        goto B26;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B30;
        if (x8 == 0) goto B31;
        UnresolvedCall();
        BinaryTree<__Il2CppFullySharedGenericType>.GetMinValue(/* … */);
        if ((w9 & (1UL << 31)) != 0) goto B20;

    B20:
        BinaryTreeNode<__Il2CppFullySharedGenericType>.SetValue(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B32;
        goto B33;

    B22:
        UnresolvedCall();

    B23:

    B24:
        BinaryTree<__Il2CppFullySharedGenericType>.Remove(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B27;

    B25:
        UnresolvedCall();

    B26:
        BinaryTree<__Il2CppFullySharedGenericType>.Remove(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        // cmp x9, x8
        if (ArmCondition.NE) goto B35;
        return Result();

    B30:
        goto B28;

    B31:
        UnresolvedCall();
        goto B28;

    B32:
        UnresolvedCall();

    B33:
        goto B24;

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.NullReferenceException>(/* … */);
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    bool Sekai_BinaryTree___Il2CppFullySharedGenericType___Remove (Sekai_BinaryTree_T__o* __this, Unity_IL2CPP_Metadata___Il2CppFullySharedGenericType_o value, const MethodInfo_4794798* method) // Native signature
    {
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B5;
        // cmp w8, #0
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B3;
        goto B4;

    B3:
        UnresolvedCall();

    B4:
        BinaryTree<__Il2CppFullySharedGenericType>.Remove(/* … */);
        UnresolvedCall();

    B5:
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;

    B6:
        return Result();
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B11;
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B14;
        if (w1 == 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

}
