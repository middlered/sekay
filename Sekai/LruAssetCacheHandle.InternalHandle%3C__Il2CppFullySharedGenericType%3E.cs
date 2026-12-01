// Sekai.LruAssetCacheHandle.InternalHandle<__Il2CppFullySharedGenericType>
namespace Sekai;

class LruAssetCacheHandle.InternalHandle<__Il2CppFullySharedGenericType>
{
    static InternalHandle()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public InternalHandle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private void AssertUniTaskToken(short token)
    {
        UnresolvedCall();
        // cmp w8, w20, uxth
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();
    }

    private void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token)
    {
        UnresolvedCall();
        // cmp w8, w21, uxth
        if (ArmCondition.NE) goto B12;
        if (x19 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        return;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    Sekai_LruAssetCacheHandle_Result_TAsset__o Sekai_LruAssetCacheHandle_InternalHandle___Il2CppFullySharedGenericType___Cysharp_Threading_Tasks_IUniTaskSource_Sekai_LruAssetCacheHandle_TAsset__Result__GetResult (Sekai_LruAssetCacheHandle_InternalHandle_TAsset__o* __this, int16_t token, const MethodInfo_45F93AC* method) // Native signature
    {
        UnresolvedCall();
        // cmp w8, w28, uxth
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B5;
        goto B6;

    B4:
        UnresolvedCall();
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B7;

    B5:
        UnresolvedCall();

    B6:
        CallConstructor<LruAssetCacheHandle.Result<__Il2CppFullySharedGenericType>>(/* … */);

    B7:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B10;
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        LruAssetCacheHandle.InternalHandle<__Il2CppFullySharedGenericType>.InvokeContinuation(/* … */);

    B6:
        UnresolvedCall();
        if (x22 == 0) goto B47;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);

    B47:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B48;

    B25:

    B48:
        CallIndirect(x8);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B49:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B42;
        UnresolvedCall();
        if (w0 == 0) goto B31;
        // cmp w2, #1
        if (ArmCondition.LT) goto B50;
        System.Array.Clear(/* … */);
        goto B50;

    B31:

    B50:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.NE) goto B34;
        return;

    B34:
        if ((w8 & (1UL << 0)) == 0) goto B39;
        if (w8 == 0) goto B40;

    B36:
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B37:
        if (x0 == 0) goto B42;

    B38:
        TailCall(System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push);

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B41:
        UnresolvedCall();
        if (x0 != 0) goto B38;

    B42:
        UnresolvedCall();
    }

    public static LruAssetCacheHandle<TAsset>.InternalHandle GetNewInternalHandle(ILruAssetCacheElement<TAsset> element)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B4:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B5:
        if (x21 != 0) goto B12;
        goto B42;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B11:
        UnresolvedCall();
        if (x21 == 0) goto B42;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w9 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B17:
        if (w8 == 0) goto B29;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B20:
        if (x21 != 0) goto B32;
        goto B42;

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        CallConstructor<LruAssetCacheHandle.InternalHandle<__Il2CppFullySharedGenericType>>(/* … */);
        goto B35;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B31:
        UnresolvedCall();
        if (x21 == 0) goto B42;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Pop(/* … */);

    B35:
        if (x21 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B40:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B42:
        UnresolvedCall();
    }

    public UniTask<LruAssetCacheHandle<TAsset>.Result> GetResultAsync()
    {
        UnresolvedCall();
        if (x20 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        UnresolvedCall();
        // cmp w28, #2
        if (ArmCondition.NE) goto B18;
        if (x20 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B29;

    B18:
        if (x20 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.NE) goto B61;

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 31)) != 0) goto B31;
        goto B48;

    B28:

    B29:
        CallIndirect(x8);
        UnresolvedCall();
        if ((w9 & (1UL << 31)) != 0) goto B60;
        goto B32;

    B60:
        UnresolvedCall();

    B32:
        goto B64;

    B33:
        CallIndirect(x8);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B26;

    B61:
        UnresolvedCall();
        if (x8 != 0) goto B63;
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B63:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B65;

    B31:
        UnresolvedCall();

    B48:

    B64:
        CallConstructor<LruAssetCacheHandle.Result<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B53;

    B50:

    B65:
        CallIndirect(x8);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B53:
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B56;
        return Result();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
    }

    public UniTaskStatus GetStatus(short token)
    {
        UnresolvedCall();
        // cmp w8, w22, uxth
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();
    }

    private void InvokeContinuation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B6;
        CallIndirect(x9);
        goto B6;

    B14:

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B30;
        if ((w21 & (1UL << 0)) == 0) goto B49;

    B17:

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B28;
        // cmp w20, #5
        if (ArmCondition.EQ) goto B21;
        if (w20 != 0) goto B54;

    B21:
        UnresolvedCall();
        if (x19 == 0) goto B52;
        UnresolvedCall();
        if (w0 == 0) goto B25;
        // cmp w2, #1
        if (ArmCondition.LT) goto B52;
        System.Array.Clear(/* … */);
        goto B52;

    B25:

    B52:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B54;
        LruAssetCacheHandle.InternalHandle<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B54:
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:
        goto B33;
        goto B33;

    B33:
        goto B40;
        goto B36;
        goto B36;

    B36:
        // cmp w20, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        goto B15;

    B39:
        UnresolvedCall();

    B40:
        // cmp w20, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        goto B17;

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnCompleted(Action<object> continuation, object state, short token)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        // cmp w8, w24, uxth
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.InvalidOperationException>(/* … */);
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    private void OnStateChangedForUniTask(LruAssetCacheLoadingState state, TAsset loadedObject)
    {
        // cmp w1, #4
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #2
        if (ArmCondition.NE) goto B11;
        // cmp w19, #0
        UnresolvedCall();
        UnresolvedCall();
        if ((w19 & (1UL << 31)) != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B8;
        goto B15;

    B6:
        UnresolvedCall();

    B14:
        goto B16;

    B8:
        UnresolvedCall();

    B15:

    B16:
        CallConstructor<LruAssetCacheHandle.Result<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        LruAssetCacheHandle.InternalHandle<__Il2CppFullySharedGenericType>.InvokeContinuation(/* … */);

    B11:
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        return;

    B13:
        UnresolvedCall();
    }

    public UniTaskStatus UnsafeGetStatus()
    {
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        return Result();
    }

    public ILruAssetCacheElement<TAsset> get_Element()
    {
        UnresolvedCall();
        return Result();
    }

    public LruAssetCacheLoadingState get_State()
    {
        UnresolvedCall();
        if (x19 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        return Result();

    B9:
        TailJumpIndirect(x2);
    }

    public short get_Version()
    {
        UnresolvedCall();
        return Result();
    }

    public void set_Element(ILruAssetCacheElement<TAsset> value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void set_Version(short value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
