// Sekai.Live2D.Live2DManager
namespace Sekai.Live2D;

class Live2DManager
{
    static Live2DManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public Live2DManager()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CleanupRenderStudios()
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

    B2:
        if (x8 == 0) goto B43;
        // cmp w8, w9
        if (ArmCondition.LE) goto B79;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B35;
        if (x20 == 0) goto B17;
        goto B8;

    B7:
        if (x0 == 0) goto B35;

    B8:
        // cmp w21, w8
        if (ArmCondition.GE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if (w8 != 0) goto B7;
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B42;
        Live2D.Live2DRenderStudio.Destroy(/* … */);
        UnresolvedCall();
        goto B7;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B36;
        if (w8 == 0) goto B39;
        if (x0 == 0) goto B35;

    B17:
        // cmp w21, w8
        if (ArmCondition.LT) goto B14;

    B18:
        if (x20 == 0) goto B45;

    B73:
        if ((w22 & (1UL << 31)) != 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B73;

    B75:
        if (x21 == 0) goto B32;

    B25:
        // cmp w20, w8
        if (ArmCondition.GE) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B38;
        Live2D.Live2DRenderStudio.UpdateIndex(/* … */);
        if (x21 != 0) goto B25;

    B32:
        UnresolvedCall();
        goto B84;

    B33:

    B79:
        return;

    B35:
        UnresolvedCall();
        goto B84;

    B36:
        UnresolvedCall();
        goto B84;

    B37:
        UnresolvedCall();
        goto B84;

    B38:
        UnresolvedCall();
        goto B84;

    B39:
        if (x0 != 0) goto B41;

    B40:
        UnresolvedCall();
        goto B84;

    B41:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B44;

    B42:
        UnresolvedCall();
        goto B84;

    B43:
        UnresolvedCall();
        goto B84;

    B44:
        Live2D.Live2DRenderStudio.Destroy(/* … */);
        UnresolvedCall();
        goto B84;

    B45:
        UnresolvedCall();
        goto B84;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        CP.LogUtility.LogException(/* … */);
        return;

    B83:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        UnresolvedCall();

    B84:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        Live2D.Live2DManager.DestroyLoaderAll(/* … */);
        Live2D.Live2DManager.DestroyRenderStudios(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Unresolved);
    }

    public void DestroyLoader(Live2DLoaderBase loader)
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

    B2:
        if (x21 == 0) goto B27;
        System.Object.GetType(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B26;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        Live2D.Live2DModelLoader.Destroy(/* … */);
        if (x0 == 0) goto B27;
        goto B25;

    B14:
        System.Object.GetType(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B26;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B26;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        Live2D.Live2DMotionLoader.Destroy(/* … */);
        if (x0 == 0) goto B27;

    B25:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    public void DestroyLoaderAll()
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
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        Live2D.Live2DModelLoader.Destroy(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B29;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B18:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B47:
        if ((w9 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B18;
        Live2D.Live2DMotionLoader.Destroy(/* … */);
        goto B18;

    B26:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B29:
        UnresolvedCall();
        goto B33;
        goto B38;
        goto B33;
        goto B38;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B27;
        goto B40;

    B37:
        UnresolvedCall();
        goto B42;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DestroyModelLoader(string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        Live2D.Live2DModelLoader.Destroy(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void DestroyMotionLoader(string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        Live2D.Live2DMotionLoader.Destroy(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void DestroyRenderStudios()
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B8;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        Live2D.Live2DRenderStudio.Destroy(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B36;

    B32:
        UnresolvedCall();
        if (w0 == 0) goto B13;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);

    B12:
        return;

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B36;

    B15:
        UnresolvedCall();
        goto B36;
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogException(/* … */);
        return;

    B35:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void EnableMaskCommandBuffer(bool enable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        UnityEngine.GameObject.Find(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if (w8 == 0) goto B14;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        if (x21 == 0) goto B17;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B15:
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private int GetBodyIndexById(CubismUserDataBody[] bodies, string id)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        // cmp x19, x8
        if (ArmCondition.LT) goto B3;

    B5:

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public Live2DModelLoader GetModelLoader(string keyCode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B8:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public Live2DMotionLoader GetMotionLoader(string keyCode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B8:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public Live2DRenderStudio GetReadyStudio()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B23;
        if (w8 == 0) goto B12;
        if (x0 == 0) goto B23;

    B7:
        // cmp w22, w8
        if (ArmCondition.GE) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B23;
        if (w8 == 0) goto B20;
        if (x0 != 0) goto B7;

    B23:
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B23;
        goto B22;

    B14:
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B23;
        Live2D.Live2DRenderStudio.Initialize(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();
        goto B22;

    B20:
        if (x8 == 0) goto B23;

    B22:
        return Result();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B67;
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

    B67:
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B76;
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        if (x20 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();

    B73:
        Live2D.Live2DManager.DestroyLoaderAll(/* … */);
        Live2D.Live2DManager.DestroyRenderStudios(/* … */);
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        UnresolvedCall();

    B76:
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B60;

    B11:
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B28;
        Live2D.Live2DRenderStudio.Initialize(/* … */);
        if (x0 == 0) goto B26;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B11;

    B60:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        Live2D.Live2DManager.EnableMaskCommandBuffer(/* … */);

    B61:
        return;

    B26:
        UnresolvedCall();
        goto B65;

    B27:
        UnresolvedCall();
        goto B65;

    B28:
        UnresolvedCall();
        goto B65;

    B29:
        UnresolvedCall();
        goto B65;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        CP.LogUtility.LogException(/* … */);
        goto B61;

    B64:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public T InstantiateModel<T>(Live2DModelLoader modelLoader)
    {
        if (x8 != 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x21 == 0) goto B9;
        if (x0 == 0) goto B10;
        _ = UnityEngine.TextAsset.bytes;
        Live2D.Cubism.Core.CubismMoc.CreateFrom(/* … */);
        Live2D.Cubism.Core.CubismModel.InstantiateFrom(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Object.set_name(/* … */);
        Live2D.Live2DManager.SetupCubism(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Live2D.Live2DModel.add_OnChangeRenderActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Live2D.Live2DModel.add_OnDestroyModel(/* … */);
        if (x8 == 0) goto B39;
        goto B40;

    B39:

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        Live2D.Live2DManager.RegisterBundleUser(/* … */);
        Live2D.Cubism.Core.CubismModel.ForceUpdateNow(/* … */);
        Live2D.Live2DModel.set_IsRender(/* … */);

    B43:
        return Result();

    B9:
        UnresolvedCall();
        goto B68;

    B10:
        UnresolvedCall();
        goto B68;

    B11:
        UnresolvedCall();
        goto B68;

    B12:
        UnresolvedCall();
        goto B68;

    B13:
        UnresolvedCall();
        goto B68;
        goto B46;
        goto B46;
        goto B46;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B46;
        goto B46;
        goto B44;

    B44:
        goto B47;
        goto B46;

    B46:

    B47:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B43;
        if (x20 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        Live2D.Live2DManager.UnregisterBundleUser(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Live2D.Live2DModel.remove_OnChangeRenderActive(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Live2D.Live2DModel.remove_OnDestroyModel(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B65;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B65;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        UnityEngine.Object.Destroy(/* … */);

    B65:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnityEngine.Object.Destroy(/* … */);
        return Result();

    B32:
        UnresolvedCall();
        UnresolvedCall();

    B68:

    B34:
        UnresolvedCall();
        UnresolvedCall();

    B69:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsBundleInUse(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B8;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B8:
        UnresolvedCall();
    }

    public static Material MaterialPicker(CubismDrawable drawable)
    {
        if (x0 == 0) goto B36;
        _ = Live2D.Cubism.Core.CubismDrawable.IsDoubleSided;
        _ = Live2D.Cubism.Core.CubismDrawable.BlendAdditive;
        if (w20 == 0) goto B6;
        if (w0 == 0) goto B10;
        _ = Live2D.Cubism.Core.CubismDrawable.IsMasked;
        if ((w0 & (1UL << 0)) == 0) goto B18;
        _ = Live2D.Cubism.Core.CubismDrawable.IsInverted;
        if ((w0 & (1UL << 0)) == 0) goto B26;
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitAdditiveMaskedInverted);

    B6:
        if (w0 == 0) goto B14;
        _ = Live2D.Cubism.Core.CubismDrawable.IsMasked;
        if ((w0 & (1UL << 0)) == 0) goto B19;
        _ = Live2D.Cubism.Core.CubismDrawable.IsInverted;
        if ((w0 & (1UL << 0)) == 0) goto B27;
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitAdditiveMaskedInvertedCulling);

    B10:
        _ = Live2D.Cubism.Core.CubismDrawable.MultiplyBlend;
        _ = Live2D.Cubism.Core.CubismDrawable.IsMasked;
        if (w20 == 0) goto B20;
        if ((w0 & (1UL << 0)) == 0) goto B28;
        _ = Live2D.Cubism.Core.CubismDrawable.IsInverted;
        if ((w0 & (1UL << 0)) == 0) goto B32;
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitMultiplyMaskedInverted);

    B14:
        _ = Live2D.Cubism.Core.CubismDrawable.MultiplyBlend;
        _ = Live2D.Cubism.Core.CubismDrawable.IsMasked;
        if (w20 == 0) goto B23;
        if ((w0 & (1UL << 0)) == 0) goto B29;
        _ = Live2D.Cubism.Core.CubismDrawable.IsInverted;
        if ((w0 & (1UL << 0)) == 0) goto B33;
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitMultiplyMaskedInvertedCulling);

    B18:
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitAdditive);

    B19:
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitAdditiveCulling);

    B20:
        if ((w0 & (1UL << 0)) == 0) goto B30;
        _ = Live2D.Cubism.Core.CubismDrawable.IsInverted;
        if ((w0 & (1UL << 0)) == 0) goto B34;
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitMaskedInverted);

    B23:
        if ((w0 & (1UL << 0)) == 0) goto B31;
        _ = Live2D.Cubism.Core.CubismDrawable.IsInverted;
        if ((w0 & (1UL << 0)) == 0) goto B35;
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitMaskedInvertedCulling);

    B26:
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitAdditiveMasked);

    B27:
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitAdditiveMaskedCulling);

    B28:
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitMultiply);

    B29:
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitMultiplyCulling);

    B30:
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_Unlit);

    B31:
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitCulling);

    B32:
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitMultiplyMasked);

    B33:
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitMultiplyMaskedCulling);

    B34:
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitMasked);

    B35:
        TailCall(Live2D.Cubism.Rendering.CubismBuiltinMaterials.get_UnlitMaskedCulling);

    B36:
        UnresolvedCall();
    }

    private void OnDestroyModel(Live2DModel l2dModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B29;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        Live2D.Live2DManager.UnregisterBundleUser(/* … */);
        if (x8 == 0) goto B29;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B12;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (x8 == 0) goto B29;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.Destroy(/* … */);

    B12:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        goto B17;

    B15:

    B16:
        UnresolvedCall();
        // cmp x0, x23
        if (ArmCondition.EQ) goto B20;

    B17:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 != 0) goto B16;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        goto B25;

    B23:

    B24:
        UnresolvedCall();
        // cmp x0, x20
        if (ArmCondition.EQ) goto B28;

    B25:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 != 0) goto B24;
        UnresolvedCall();

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    private void OnModelChangeRenderActive(Live2DModel l2dModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if ((w9 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        goto B16;

    B7:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B16;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B11:
        Live2D.Live2DManager.GetReadyStudio(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.Live2D.Live2DRenderStudio.AttachModel);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B14:
        if (x0 == 0) goto B17;
        TailCall(Sekai.Live2D.Live2DRenderStudio.DetachModel);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private static void RegisterBundleUser(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void SetupCubism(Live2DModelLoader modelLoader, CubismModel model)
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

    B2:
        if (x19 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B79;
        _ = Live2D.Cubism.Rendering.CubismRenderController.Renderers;
        _ = Live2D.Cubism.Core.CubismModel.Drawables;
        if (x22 == 0) goto B79;
        if (x0 == 0) goto B79;
        // cmp w8, #1
        if (x21 == 0) goto B20;
        if (ArmCondition.LT) goto B21;

    B108:
        // cmp w8, w9
        if (ArmCondition.HS) goto B103;
        if (w8 != 0) goto B111;
        UnresolvedCall();

    B111:
        Live2D.Live2DManager.MaterialPicker(/* … */);
        if (x23 == 0) goto B79;
        Live2D.Cubism.Rendering.CubismRenderer.set_Material(/* … */);
        // cmp w28, w8
        if (ArmCondition.HS) goto B103;
        // cmp w28, w8
        if (ArmCondition.HS) goto B103;
        if (x0 == 0) goto B79;
        _ = Live2D.Cubism.Core.CubismDrawable.TextureIndex;
        if (x24 == 0) goto B79;
        // cmp w0, w8
        if (ArmCondition.HS) goto B103;
        if (x23 == 0) goto B79;
        Live2D.Cubism.Rendering.CubismRenderer.set_MainTexture(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B108;
        goto B21;

    B20:
        if (ArmCondition.GE) goto B102;

    B21:
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;

    B23:
        if (x0 == 0) goto B79;
        _ = Live2D.Cubism.Core.CubismDrawable.IsMasked;
        if (w0 != 0) goto B27;
        // cmp w22, w8
        if (ArmCondition.LT) goto B23;
        goto B29;

    B27:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B29:
        if (x21 == 0) goto B79;
        if (w9 == 0) goto B94;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;

    B92:
        if (w9 == 0) goto B97;

    B93:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B48;
        goto B75;

    B94:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B92;

    B36:
        if (x0 == 0) goto B79;
        _ = UnityEngine.TextAsset.text;
        Live2D.Cubism.Framework.Json.CubismPhysics3Json.LoadFrom(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B41;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B42;
        goto B44;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B44;

    B42:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B44:
        if (x22 == 0) goto B79;
        Live2D.Cubism.Framework.Json.CubismPhysics3Json.ToRig(/* … */);
        if (x23 == 0) goto B79;
        Live2D.Cubism.Framework.Physics.CubismPhysicsController.Initialize(/* … */);
        if (w9 != 0) goto B93;

    B97:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B75;

    B48:
        if (x0 == 0) goto B79;
        _ = UnityEngine.TextAsset.text;
        Live2D.Cubism.Framework.Json.CubismUserData3Json.LoadFrom(/* … */);
        if (x0 == 0) goto B79;
        Live2D.Cubism.Framework.Json.CubismUserData3Json.ToBodyArray(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B75;
        if (x0 == 0) goto B104;
        goto B99;

    B53:
        // cmp w23, w8
        if (ArmCondition.GE) goto B75;

    B99:
        if (x0 == 0) goto B79;
        _ = Live2D.Cubism.Core.CubismDrawable.Id;
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;

    B57:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;
        // cmp x24, x8
        if (ArmCondition.LT) goto B57;
        goto B53;

    B61:
        // cmp x23, x8
        if (ArmCondition.HS) goto B103;
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B67;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B68;
        goto B117;

    B67:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B117;

    B68:
        // cmp x23, x8
        if (ArmCondition.HS) goto B103;
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B117:
        // cmp w24, w8
        if (ArmCondition.HS) goto B103;
        if (x22 == 0) goto B79;
        Live2D.Cubism.Framework.UserData.CubismUserDataTag.Initialize(/* … */);
        goto B53;

    B75:
        _ = UnityEngine.Component.gameObject;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        CP.GameObjectUtility.ChangeLayer(/* … */);
        return;

    B102:
        if (w8 != 0) goto B118;

    B103:
        UnresolvedCall();

    B104:
        if (x0 == 0) goto B79;
        _ = Live2D.Cubism.Core.CubismDrawable.Id;
        UnresolvedCall();

    B118:
        if (w8 != 0) goto B120;
        UnresolvedCall();

    B120:
        Live2D.Live2DManager.MaterialPicker(/* … */);
        if (x19 == 0) goto B79;
        Live2D.Cubism.Rendering.CubismRenderer.set_Material(/* … */);
        if (w8 == 0) goto B103;

    B79:
        UnresolvedCall();
    }

    public static Texture2D TexturePicker(Texture2D[] textures, CubismDrawable drawable)
    {
        if (x1 == 0) goto B4;
        _ = Live2D.Cubism.Core.CubismDrawable.TextureIndex;
        if (x19 == 0) goto B4;
        // cmp w0, w8
        if (ArmCondition.HS) goto B5;
        return Result();

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    private static void UnregisterBundleUser(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.LE) goto B13;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B12:
        return;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public static bool get_Exists()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B7:
        if (w8 == 0) goto B11;

    B8:
        TailCall(UnityEngine.Object.op_Inequality);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B11:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static Live2DManager get_Instance()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        return Result();
    }

}
