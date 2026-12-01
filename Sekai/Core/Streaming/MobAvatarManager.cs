// Sekai.Core.Streaming.MobAvatarManager
namespace Sekai.Core.Streaming;

class MobAvatarManager
{
    static MobAvatarManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public MobAvatarManager()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float CalcDot(Vector2 a, Vector2 b, float aSqr, float bSqr)
    {
        return Result();
    }

    private float CalcDot(Vector3 a, Vector3 b)
    {
        return Result();
    }

    private float CalcDot(Vector3 a, Vector3 b, float aSqr, float bSqr)
    {
        return Result();
    }

    private float CalcSqrMagnitude(Vector2 v)
    {
        return Result();
    }

    private float CalcSqrMagnitude(Vector3 v)
    {
        return Result();
    }

    public void ChangeState(MobStateType nextStateType)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
        if (x21 != 0) goto B10;
        goto B22;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B22;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x21 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B22;
        goto B21;

    B16:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Core.Streaming.MobAvatarManager.MobAvatarStateChange.GetMobAvatarStateChange(/* … */);
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;

    B21:
        UnresolvedCall();
        return;

    B22:
        UnresolvedCall();
    }

    private void ClearMobAvatar()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B4;

    B55:
        UnityEngine.Object.Destroy(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B56;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B56;

    B9:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B55;
        UnresolvedCall();
        goto B55;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B15;

    B63:
        UnityEngine.Object.Destroy(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B64;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B64;

    B20:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B36;
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();

    B67:
        if (x0 == 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B63;
        UnresolvedCall();
        goto B63;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        if (x20 == 0) goto B38;
        UnresolvedCall();
        if (w0 == 0) goto B28;
        // cmp w2, #1
        if (ArmCondition.LT) goto B29;
        System.Array.Clear(/* … */);
        goto B29;

    B28:

    B29:
        if (x19 == 0) goto B38;
        UnresolvedCall();
        if (w0 == 0) goto B33;
        // cmp w2, #1
        if (ArmCondition.LT) goto B70;
        System.Array.Clear(/* … */);
        goto B70;

    B33:

    B70:
        return;

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();
        goto B42;
        goto B46;
        goto B42;
        goto B46;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        goto B50;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MobAvatarManager Create(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B7:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.SetParent(/* … */);
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    private float GetDistanceFromStageCenterPosition(Vector3 position)
    {
        return Result();
    }

    public MobAvatar GetRandomNonStampMobAvatar()
    {
        // Generated implementations: 2, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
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

    B14:
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatarManager.<>c__DisplayClass81_0>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        if (x20 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    public MobAvatar GetReplaceMobAvatar(NetworkObject networkObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B9;
        if (w8 == 0) goto B12;

    B12:
        Core.Streaming.MobAvatar.ChangeState(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    private ValueTuple<int, int> GroupByRegionAvatar(MobAvatar avatar, float[] sqrtRadiusArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x19 == 0) goto B18;
        // cmp w20, #1
        if (ArmCondition.LT) goto B10;

    B7:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B22;
        // cmp x10, x8
        if (ArmCondition.NE) goto B7;
        goto B20;

    B10:

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B12:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        // fcmp s1, s0
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B21;

    B18:
        UnresolvedCall();
    }

    private AvatarMap LoadAvatarMap(Stack<ValueTuple<string, string>> loadAssetBundleStack)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B5:
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Pop(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        // cmp w8, #0
        if (ArmCondition.GT) goto B5;

    B11:

    B12:
        return Result();
    }

    private void MobAvatarStateChangeMoveAtLast(MobAvatarManager.MobAvatarStateChange stateChange)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void OnSpawnMobAvatarStamp(IMobAvatarStampEventData eventData)
    {
        // Generated implementations: 4, 1156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatarManager.<>c__DisplayClass70_0>(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B27;
        if (x9 == 0) goto B28;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B7;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B31;
        goto B27;

    B30:
        CallIndirect(x8);
        if (x21 == 0) goto B27;

    B31:
        // fcmp s0, s2
        // fcmp s0, s3
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B32:
        UnityEngine.Random.Range(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B27;
        if (x9 == 0) goto B33;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B17;

    B33:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B35;

    B34:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        if (x22 == 0) goto B27;
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B32;
        goto B26;

    B37:
        CallIndirect(x8);
        if (x23 != 0) goto B35;
        goto B34;

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    public void OnUpdate(float zoomRate)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B87;

    B86:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        if (w8 == 0) goto B10;

    B4:
        if (w8 == 0) goto B11;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B85;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B86;

    B87:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B85;

    B12:
        if (w8 == 0) goto B89;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B14:
        if (w8 == 0) goto B21;

    B15:
        if (x8 == 0) goto B22;

    B16:
        if (w8 == 0) goto B23;

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B85;

    B89:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B21:
        UnresolvedCall();
        if (x8 != 0) goto B16;

    B22:
        if (w8 != 0) goto B17;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B85;

    B24:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        if (w8 == 0) goto B91;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B28:
        if (w8 == 0) goto B33;

    B29:
        if (x8 != 0) goto B34;
        goto B80;

    B91:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B33:
        UnresolvedCall();
        if (x8 == 0) goto B80;

    B34:
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B80;
        _ = UnityEngine.Transform.position;
        UnresolvedCall();
        if (x0 == 0) goto B80;
        goto B44;

    B41:

    B101:
        Core.Streaming.MobAvatar.OnUpdate(/* … */);

    B43:
        if (x0 == 0) goto B80;

    B44:
        // cmp w20, w8
        if (ArmCondition.GE) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B80;

    B47:
        // cmp w22, w8
        if (ArmCondition.GE) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B80;
        Core.Streaming.MobAvatarManager.MobAvatarStateChange.Process(/* … */);
        if (x0 != 0) goto B47;
        goto B80;

    B51:
        _ = UnityEngine.Time.frameCount;
        if (w8 == 0) goto B43;
        if (x21 == 0) goto B80;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        if (w8 == 0) goto B43;

    B55:
        if (x0 == 0) goto B80;
        _ = UnityEngine.Transform.localPosition;
        // fcmp s2, #0.0
        if (ArmCondition.GT) goto B41;
        // fcmp s2, s3
        if (ArmCondition.GE) goto B60;
        // fcmp s2, s3
        if (ArmCondition.LS) goto B41;
        // fcmp s0, s13
        // fcmp s0, #0.0
        goto B101;

    B60:
        // fcmp s4, s3
        if (ArmCondition.GE) goto B65;
        // fcmp s2, s3
        if (ArmCondition.PL) goto B66;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B65;
        if (w8 != 0) goto B66;
        UnresolvedCall();
        // fcmp s0, s15
        goto B67;

    B65:
        goto B67;

    B66:

    B67:
        goto B101;

    B97:
        if (x0 == 0) goto B80;
        goto B70;

    B104:
        Core.Streaming.MobAvatarManager.MobAvatarStateChange.SetMobAvatarStateChange(/* … */);
        if (x0 == 0) goto B80;

    B70:
        // cmp w20, w8
        if (ArmCondition.GE) goto B100;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B104;
        UnresolvedCall();
        goto B104;

    B100:
        UnresolvedCall();
        if (w0 == 0) goto B84;
        // cmp w2, #1
        if (ArmCondition.LT) goto B85;
        System.Array.Clear(/* … */);
        goto B85;

    B84:

    B85:
        return;

    B80:
        UnresolvedCall();
    }

    public void RefreshMobAvatar(bool isAfterEvent)
    {
        Core.Streaming.MobAvatarManager.ClearMobAvatar(/* … */);
        TailCall(Sekai.Core.Streaming.MobAvatarManager.SetupMobAvatar);
    }

    public void Release()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.Dispose);

    B2:
        return;
    }

    public void SetDirection(Vector3 targetPosition)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B22;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B22;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x20 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B22;
        goto B21;

    B16:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Core.Streaming.MobAvatarManager.MobAvatarStateChange.GetMobAvatarStateChange(/* … */);
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;

    B21:
        UnresolvedCall();
        return;

    B22:
        UnresolvedCall();
    }

    public void SetPenlightColorMaps(int mcIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B12;
        if (x10 == 0) goto B27;
        // cmp w11, w20
        if (ArmCondition.LS) goto B28;
        if ((w1 & (1UL << 31)) != 0) goto B30;
        // cmp w1, w9
        if (ArmCondition.GE) goto B30;
        if (x20 == 0) goto B42;
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B27;
        Core.Streaming.MobAvatarPenlightController.ChangeMcPenlightColorByMap(/* … */);

    B12:
        return;

    B30:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B38;
        if ((w8 & (1UL << 0)) == 0) goto B39;

    B32:
        if (w8 == 0) goto B40;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        goto B44;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B42:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:

    B44:
        CP.LogUtility.LogError(/* … */);
        return;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    public void SetReplaceMobAvatar(NetworkObject networkObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(string streamingDataId, StreamingLiveData data, bool isAfterEvent)
    {
        // Generated implementations: 4, 84 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B40;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B53;
        System.Array.Clear(/* … */);
        goto B53;

    B6:

    B53:
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatarPenlightController>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B40;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x26 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B40;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        Core.Streaming.MobAvatarManager.SetupMobAvatar(/* … */);
        if (x0 == 0) goto B40;
        Core.Streaming.MobAvatarPenlightController.ChangeMcPenlightColorByColor(/* … */);
        if (x20 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;

    B45:
        if (x9 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;

    B23:
        if (ArmCondition.NE) goto B23;
        if (x0 != 0) goto B27;
        goto B40;

    B26:
        if (x0 == 0) goto B40;

    B27:
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B45;

    B28:
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B32;
        if (x21 != 0) goto B36;
        goto B33;

    B32:
        UnresolvedCall();
        if (x21 != 0) goto B36;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B36:
        System.Array.Sort<__Il2CppFullySharedGenericType>(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B40;
        Core.Streaming.MobAvatarManager.UpdateViewPattern(/* … */);
        _ = ApplicationLocalSettings.VirtualLiveQuality;
        // cmp w0, #2
        if (ArmCondition.HI) goto B39;

    B39:
        Core.Streaming.MobAvatarManager.SetupRegionAvatarGroupList(/* … */);
        Core.Streaming.MobAvatarManager.SetupStamp(/* … */);
        return;

    B40:
        UnresolvedCall();
    }

    public void SetupCameraObject(Transform cameraTransform, GyroCamera gyroCamera)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void SetupMobAvatar(string streamingDataId, StreamingLiveData data, bool isAfterEvent)
    {
        // Generated implementations: 1, 428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B74;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatarManager.<>c__DisplayClass54_0>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B71;
        if (w8 == 0) goto B58;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B58;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        if (x22 == 0) goto B62;
        if ((w8 & (1UL << 0)) == 0) goto B29;
        goto B10;

    B9:
        // cmp x19, x8
        if (ArmCondition.GE) goto B23;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleNames.GetVirtualLiveAvatarMapName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B9;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);
        if (x23 == 0) goto B71;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);
        goto B9;

    B62:

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleNames.GetVirtualLiveAvatarMapName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 != 0) goto B60;
        // cmp x19, x8
        if (ArmCondition.LT) goto B18;

    B23:
        Core.Streaming.MobAvatarManager.LoadAvatarMap(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B71;
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B71;
        if (x21 == 0) goto B71;
        UnresolvedCall();
        if (x8 == 0) goto B71;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatar.ResourceGroup>(/* … */);
        if (x24 == 0) goto B71;
        Core.Streaming.MobAvatar.ResourceGroup.Setup(/* … */);
        if (x8 == 0) goto B71;
        goto B66;

    B64:
        UnresolvedCall();

    B65:
        if (x8 == 0) goto B71;

    B66:
        // cmp w9, w8
        if (ArmCondition.GE) goto B50;
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatar>(/* … */);
        if (w8 == 0) goto B67;
        UnresolvedCall();
        if (x8 == 0) goto B71;
        // cmp w9, w10
        if (ArmCondition.HS) goto B58;
        if (x0 == 0) goto B71;
        if (w10 == 0) goto B58;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B71;
        // cmp w9, w10
        if (ArmCondition.LO) goto B68;
        goto B58;

    B67:
        if (x26 != 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        if (x23 == 0) goto B71;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B71;
        // cmp w9, w10
        if (ArmCondition.HS) goto B58;

    B68:
        if (x25 == 0) goto B71;
        Core.Streaming.MobAvatar.Setup(/* … */);
        if (x0 == 0) goto B71;
        UnresolvedCall();
        UnityEngine.Random.Range(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LE) goto B65;
        if (x0 != 0) goto B64;

    B71:
        UnresolvedCall();

    B50:
        return;

    B29:
        goto B53;

    B52:
        // cmp x19, x8
        if (ArmCondition.GE) goto B23;

    B53:
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        AssetBundleNames.GetVirtualLiveAvatarMapName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B52;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Stack<__Il2CppFullySharedGenericType>.Push(/* … */);
        goto B52;

    B58:
        UnresolvedCall();

    B60:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
    }

    private void SetupRegionAvatarGroupList()
    {
        // Generated implementations: 3, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B51;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatarManager.<>c__DisplayClass56_0>(/* … */);
        if (x21 == 0) goto B40;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B6:

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B39;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x19 == 0) goto B40;
        UnresolvedCall();
        if (w0 == 0) goto B22;
        // cmp w2, #1
        if (ArmCondition.LT) goto B23;
        System.Array.Clear(/* … */);
        goto B23;

    B22:

    B23:
        if (w8 == 0) goto B26;
        if (w8 == 0) goto B27;

    B25:
        goto B28;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B27:
        UnresolvedCall();

    B28:
        if (x23 != 0) goto B32;
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        if (x19 != 0) goto B38;
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B18;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupStamp()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B14;
        // cmp w22, #1
        if (ArmCondition.LT) goto B13;

    B7:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B14;
        Core.VirtualLive.StampViewBase.Setup(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (ArmCondition.NE) goto B7;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void SpawnMobAvatarStamp(MobAvatar avatar, string stampName, int balloonId)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatarManager.<>c__DisplayClass71_0>(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (w8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B23;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B10:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x23 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x25 == 0) goto B24;
        UnityEngine.Transform.set_position(/* … */);
        Core.Live.LiveAssetBundleUtility.GetStampBalloonNameFromCache(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        Core.Streaming.StampView.PlayAsOtherPlayer(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Core.VirtualLive.StampViewBase.add_OnEndHandler(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void SpawnPenlightTalkStamp(MobAvatar avatar, int colorID)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatarManager.<>c__DisplayClass72_0>(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (w8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B23;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B10:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x22 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x24 == 0) goto B24;
        UnityEngine.Transform.set_position(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        Core.Streaming.StampView.PlayAsOtherPlayerPenlightTalk(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Core.VirtualLive.StampViewBase.add_OnEndHandler(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void StartTimelineControl(float time, float fade, MobAvatarMotionBehaviour.EventData eventData)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
        if (x21 != 0) goto B10;
        goto B23;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B23;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x21 == 0) goto B17;
        if (x20 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        // cmp w22, #4
        if (ArmCondition.HI) goto B32;
        goto B33;

    B17:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        Core.Streaming.MobAvatarManager.MobAvatarStateChange.GetMobAvatarStateChange(/* … */);
        if (x0 == 0) goto B23;
        if (x20 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B30:
        // cmp w22, #4
        if (ArmCondition.HI) goto B35;
        goto B36;

    B32:

    B33:
        UnresolvedCall();
        _ = Timeline.Streaming.MobAvatarMotionBehaviour.EventData.duration;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B23;

    B22:
        UnresolvedCall();
        return;

    B35:

    B36:
        UnresolvedCall();
        _ = Timeline.Streaming.MobAvatarMotionBehaviour.EventData.duration;
        if (x0 != 0) goto B22;

    B23:
        UnresolvedCall();
    }

    public void StopTimelineControl()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B22;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B22;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x20 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B22;
        goto B21;

    B16:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Core.Streaming.MobAvatarManager.MobAvatarStateChange.GetMobAvatarStateChange(/* … */);
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;

    B21:
        UnresolvedCall();
        return;

    B22:
        UnresolvedCall();
    }

    public void UpdateCheerVolume(float volume)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B22;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B22;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x20 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B22;
        goto B21;

    B16:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Core.Streaming.MobAvatarManager.MobAvatarStateChange.GetMobAvatarStateChange(/* … */);
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;

    B21:
        UnresolvedCall();
        return;

    B22:
        UnresolvedCall();
    }

    public void UpdateGayaVolume(float volume)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B22;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B22;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x20 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B22;
        goto B21;

    B16:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Core.Streaming.MobAvatarManager.MobAvatarStateChange.GetMobAvatarStateChange(/* … */);
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;

    B21:
        UnresolvedCall();
        return;

    B22:
        UnresolvedCall();
    }

    public void UpdateQualitySettings(VLQuality quality)
    {
        // cmp w1, #2
        if (ArmCondition.HI) goto B2;

    B2:
        return;
    }

    public void UpdateViewPattern(MobAvatarViewPattern pattern)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B56;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B20;
        if (w20 != 0) goto B67;
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        goto B7;

    B15:
        UnresolvedCall();
        goto B69;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B71;

    B20:
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B41;
        goto B22;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if ((w9 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B82:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B42;
        goto B33;

    B41:
        UnresolvedCall();
        goto B69;

    B42:
        UnresolvedCall();
        goto B69;

    B44:
        UnresolvedCall();
        goto B79;
        goto B54;
        goto B49;
        goto B54;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B31;
        goto B71;

    B53:
        UnresolvedCall();
        goto B79;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B71;

    B56:
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B58:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if ((w9 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B63;
        goto B64;

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B64;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B68;
        goto B58;

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B67:
        return;

    B68:
        UnresolvedCall();

    B69:

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        goto B79;
        goto B75;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B67;
        UnresolvedCall();

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<MobAvatar> get_AvatarList()
    {
        return Result();
    }

    public MobAvatar[] get_AvatarListRandom()
    {
        return Result();
    }

    private StreamingLiveData.McPenlightColorMap[] get_McPenlightColorMap()
    {
        return Result();
    }

    public MobAvatarPenlightController get_PenlightController()
    {
        return Result();
    }

    public List<MobAvatar> get_ReducedAvatarList()
    {
        return Result();
    }

    public Vector3 get_StageCenterPosition()
    {
        return Result();
    }

    public MobAvatarTimelineController get_TimelineController()
    {
        return Result();
    }

    private StreamingLiveData.TimelineData[] get_TimelineDatas()
    {
        return Result();
    }

    private void set_AvatarList(List<MobAvatar> value)
    {
        TailCall(Unresolved);
    }

    private void set_AvatarListRandom(MobAvatar[] value)
    {
        TailCall(Unresolved);
    }

    private void set_McPenlightColorMap(StreamingLiveData.McPenlightColorMap[] value)
    {
        TailCall(Unresolved);
    }

    private void set_PenlightController(MobAvatarPenlightController value)
    {
        TailCall(Unresolved);
    }

    private void set_ReducedAvatarList(List<MobAvatar> value)
    {
        TailCall(Unresolved);
    }

    public void set_StageCenterPosition(Vector3 value)
    {
        return;
    }

    private void set_TimelineController(MobAvatarTimelineController value)
    {
        TailCall(Unresolved);
    }

    private void set_TimelineDatas(StreamingLiveData.TimelineData[] value)
    {
        TailCall(Unresolved);
    }

}
