// Sekai.Live2D.Live2DManager
namespace Sekai.Live2D;

class Live2DManager
{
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
        if (ArmCondition.LE) goto B34;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B36;
        if (x20 == 0) goto B17;
        goto B8;

    B7:
        if (x0 == 0) goto B36;

    B8:
        // cmp w21, w8
        if (ArmCondition.GE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        if (w8 != 0) goto B7;
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B42;
        Live2D.Live2DRenderStudio.Destroy(/* … */);
        UnresolvedCall();
        goto B7;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        if (w8 == 0) goto B39;
        if (x0 == 0) goto B36;

    B17:
        // cmp w21, w8
        if (ArmCondition.LT) goto B14;

    B18:
        if (x20 == 0) goto B45;

    B20:
        if ((w21 & (1UL << 31)) != 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B20;

    B23:
        if (x23 == 0) goto B32;

    B25:
        // cmp w20, w8
        if (ArmCondition.GE) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();

    B29:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x23 == 0) goto B35;
        UnityEngine.Object.set_name(/* … */);
        if (x23 != 0) goto B25;

    B32:
        UnresolvedCall();
        goto B70;

    B33:

    B34:
        return;

    B35:
        UnresolvedCall();
        goto B70;

    B36:
        UnresolvedCall();
        goto B70;

    B37:
        UnresolvedCall();
        goto B70;

    B38:
        UnresolvedCall();
        goto B70;

    B39:
        if (x0 != 0) goto B41;

    B40:
        UnresolvedCall();
        goto B70;

    B41:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 != 0) goto B44;

    B42:
        UnresolvedCall();
        goto B70;

    B43:
        UnresolvedCall();
        goto B70;

    B44:
        Live2D.Live2DRenderStudio.Destroy(/* … */);
        UnresolvedCall();
        goto B70;

    B45:
        UnresolvedCall();
        goto B70;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B68;
        UnresolvedCall();

    B68:
        CP.LogUtility.LogException(/* … */);
        goto B34;

    B69:
        UnresolvedCall();
        UnresolvedCall();

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Live2D.Live2DManager.DestroyLoaderAll(/* … */);
        Live2D.Live2DManager.DestroyRenderStudios(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Live2D.Live2DManager.EnableMaskCommandBuffer);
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
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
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
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B22:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        Live2D.Live2DRenderStudio.Destroy(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x21 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B27;

    B9:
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
        goto B27;

    B15:
        UnresolvedCall();
        goto B27;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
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

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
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
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B8:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B10:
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
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B8:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B10:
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
        goto B23;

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

    B23:
        UnresolvedCall();
    }

    public void Initialize()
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
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x20 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        Live2D.Live2DManager.DestroyLoaderAll(/* … */);
        Live2D.Live2DManager.DestroyRenderStudios(/* … */);
        UnresolvedCall();
        Live2D.Live2DManager.EnableMaskCommandBuffer(/* … */);

    B9:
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
        if (ArmCondition.LT) goto B24;

    B11:
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B18;
        if (w8 != 0) goto B20;
        goto B19;

    B18:

    B19:
        goto B21;

    B20:

    B21:
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnityEngine.Camera.set_targetTexture(/* … */);
        Live2D.Live2DRenderStudio.UpdateIndex(/* … */);
        if (x0 == 0) goto B28;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B11;

    B24:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        Live2D.Live2DManager.EnableMaskCommandBuffer(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B52;

    B27:
        UnresolvedCall();
        goto B52;

    B28:
        UnresolvedCall();
        goto B52;

    B29:
        UnresolvedCall();
        goto B52;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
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
        goto B25;

    B51:
        UnresolvedCall();
        UnresolvedCall();

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
    }

    public T InstantiateModel<T>(Live2DModelLoader modelLoader)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x22 == 0) goto B9;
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
        Live2D.Cubism.Core.CubismModel.ForceUpdateNow(/* … */);
        Live2D.Live2DModel.set_IsRender(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        goto B33;

    B10:
        UnresolvedCall();
        goto B33;

    B11:
        UnresolvedCall();
        goto B33;

    B12:
        UnresolvedCall();
        goto B33;

    B13:
        UnresolvedCall();
        goto B33;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B32:
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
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

    B2:
        if (x19 == 0) goto B29;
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
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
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
        if (w9 == 0) goto B7;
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

    B2:
        if (x19 == 0) goto B81;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B81;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B81;
        _ = Live2D.Cubism.Rendering.CubismRenderController.Renderers;
        _ = Live2D.Cubism.Core.CubismModel.Drawables;
        if (x22 == 0) goto B81;
        if (x0 == 0) goto B81;
        // cmp w8, #1
        if (x21 == 0) goto B20;
        if (ArmCondition.LT) goto B21;

    B10:
        // cmp w24, w8
        if (ArmCondition.HS) goto B79;
        Live2D.Live2DManager.MaterialPicker(/* … */);
        if (x23 == 0) goto B81;
        Live2D.Cubism.Rendering.CubismRenderer.set_Material(/* … */);
        // cmp w24, w8
        if (ArmCondition.HS) goto B79;
        // cmp w24, w8
        if (ArmCondition.HS) goto B79;
        if (x0 == 0) goto B81;
        _ = Live2D.Cubism.Core.CubismDrawable.TextureIndex;
        if (x27 == 0) goto B81;
        // cmp w0, w8
        if (ArmCondition.HS) goto B79;
        if (x23 == 0) goto B81;
        Live2D.Cubism.Rendering.CubismRenderer.set_MainTexture(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B10;
        goto B21;

    B20:
        if (ArmCondition.GE) goto B76;

    B21:
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;

    B23:
        if (x0 == 0) goto B81;
        _ = Live2D.Cubism.Core.CubismDrawable.IsMasked;
        if (w0 != 0) goto B27;
        // cmp w22, w8
        if (ArmCondition.LT) goto B23;
        goto B29;

    B27:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B81;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B29:
        if (x21 == 0) goto B81;
        if (w8 == 0) goto B35;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;

    B32:
        if (w8 == 0) goto B47;

    B33:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B48;
        goto B75;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B36:
        if (x0 == 0) goto B81;
        _ = UnityEngine.TextAsset.text;
        Live2D.Cubism.Framework.Json.CubismPhysics3Json.LoadFrom(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B81;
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
        if (x0 == 0) goto B81;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B44:
        if (x22 == 0) goto B81;
        Live2D.Cubism.Framework.Json.CubismPhysics3Json.ToRig(/* … */);
        if (x23 == 0) goto B81;
        Live2D.Cubism.Framework.Physics.CubismPhysicsController.Initialize(/* … */);
        if (w8 != 0) goto B33;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B75;

    B48:
        if (x0 == 0) goto B81;
        _ = UnityEngine.TextAsset.text;
        Live2D.Cubism.Framework.Json.CubismUserData3Json.LoadFrom(/* … */);
        if (x0 == 0) goto B81;
        Live2D.Cubism.Framework.Json.CubismUserData3Json.ToBodyArray(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B75;
        if (x0 == 0) goto B80;
        goto B54;

    B53:
        // cmp w23, w8
        if (ArmCondition.GE) goto B75;

    B54:
        if (x0 == 0) goto B81;
        _ = Live2D.Cubism.Core.CubismDrawable.Id;
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;

    B57:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B60;
        // cmp x27, x8
        if (ArmCondition.LT) goto B57;
        goto B53;

    B60:
        if ((w27 & (1UL << 31)) != 0) goto B53;
        // cmp x23, x8
        if (ArmCondition.HS) goto B79;
        if (x0 == 0) goto B81;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B81;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B67;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B68;
        goto B72;

    B67:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B72;

    B68:
        // cmp x23, x8
        if (ArmCondition.HS) goto B79;
        if (x0 == 0) goto B81;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B81;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B72:
        // cmp w27, w8
        if (ArmCondition.HS) goto B79;
        if (x22 == 0) goto B81;
        Live2D.Cubism.Framework.UserData.CubismUserDataTag.Initialize(/* … */);
        goto B53;

    B75:
        _ = UnityEngine.Component.gameObject;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        CP.GameObjectUtility.ChangeLayer(/* … */);
        return;

    B76:
        if (w8 == 0) goto B79;
        Live2D.Live2DManager.MaterialPicker(/* … */);
        if (x19 == 0) goto B81;
        Live2D.Cubism.Rendering.CubismRenderer.set_Material(/* … */);
        if (w8 != 0) goto B81;

    B79:
        UnresolvedCall();

    B80:
        if (x0 != 0) goto B82;

    B81:
        UnresolvedCall();

    B82:
        _ = Live2D.Cubism.Core.CubismDrawable.Id;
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

    public static bool get_Exists()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static Live2DManager get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
