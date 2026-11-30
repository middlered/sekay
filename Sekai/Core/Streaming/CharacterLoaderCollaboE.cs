// Sekai.Core.Streaming.CharacterLoaderCollaboE
namespace Sekai.Core.Streaming;

class CharacterLoaderCollaboE
{
    public CharacterLoaderCollaboE()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public override CharacterModel LoadCharacterModel(StreamingLiveData.CharacterCostumeData costumeData, Transform transform, int formationId)
    {
        // Generated implementations: 3, 1364 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B75;
        UnresolvedCall();
        if (x19 == 0) goto B75;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 == 0) goto B15;
        System.String.Concat(/* … */);
        if (x0 == 0) goto B75;
        System.String.ToLower(/* … */);
        System.String.Concat(/* … */);
        if (x0 == 0) goto B75;
        System.String.ToLower(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B18;

    B12:
        System.String.Concat(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Debug.LogError(/* … */);

    B15:

    B16:
        return Result();

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B75;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B75;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w8 == 0) goto B26;
        if (x28 == 0) goto B27;

    B24:
        if (x27 != 0) goto B77;
        goto B75;

    B26:
        UnresolvedCall();
        if (x28 != 0) goto B24;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x27 == 0) goto B75;

    B77:
        Streaming.BlendShapeController.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<Live.CharacterSetupSignals>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B75;
        if (w8 == 0) goto B76;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B76;
        // cmp w8, #2
        if (ArmCondition.LS) goto B76;
        UnresolvedCall();
        CallConstructor<Core.CharacterModel.AnotherCharacterSetup>(/* … */);
        if (x24 == 0) goto B75;
        Core.CharacterModel.Setup(/* … */);
        if (x0 == 0) goto B75;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B75;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        goto B40;

    B39:
        // cmp w27, w8
        if (ArmCondition.GE) goto B49;

    B40:
        if (x0 == 0) goto B75;
        _ = UnityEngine.Renderer.materials;
        if (x0 == 0) goto B75;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        if (x20 == 0) goto B75;
        UnityEngine.Material.SetInt(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B44;
        goto B39;

    B49:
        Core.Streaming.CharacterLoaderCollaboE.RemoveComponentsInChildren<object>(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B75;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        Core.VirtualLive.LockOnHitCollision.Setup(/* … */);
        if (w8 == 0) goto B53;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B54;
        goto B56;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B56;

    B54:
        if (x22 == 0) goto B75;

    B56:
        Core.Streaming.CharacterLoaderCollaboE.SetupEyeLookAt(/* … */);
        if (x0 == 0) goto B75;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B75;
        UnityEngine.Transform.SetParent(/* … */);
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        if (x0 == 0) goto B75;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B62;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B63;
        goto B16;

    B62:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B63:
        if (x22 == 0) goto B75;
        if (x22 == 0) goto B75;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B68;

    B67:
        // cmp x24, x8
        if (ArmCondition.GE) goto B74;

    B68:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B67;
        if (x27 == 0) goto B75;
        if (x0 == 0) goto B75;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B75;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B67;
        goto B67;

    B74:
        goto B16;

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
    }

    public override GameObject[] LoadPropModels(StreamingLiveData.CharacterCostumeData costumeData, Transform transform, int formationId, CharacterModel characterModel)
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
        if (x20 == 0) goto B67;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B67;
        UnityEngine.Transform.Find(/* … */);
        if (x26 == 0) goto B67;
        if (x0 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B7:
        UnityEngine.Debug.LogError(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B61;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        System.String.Concat(/* … */);
        if (x0 == 0) goto B62;
        System.String.ToLower(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        System.String.Concat(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x27 == 0) goto B63;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        Live.Extensions.FindDeep(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        goto B35;

    B34:

    B35:
        if (x0 == 0) goto B68;
        UnresolvedCall();
        if (x0 == 0) goto B69;
        UnresolvedCall();

    B38:
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B64;
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;

    B41:
        if (x22 == 0) goto B60;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B41;

    B43:
        Core.Streaming.CharacterLoaderCollaboE.SetPropFormationId(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B66;
        UnityEngine.Transform.SetParent(/* … */);
        if (x26 == 0) goto B65;
        UnresolvedCall();
        goto B8;

    B46:
        goto B8;

    B47:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = UnityEngine.Component.transform;
        Live.Extensions.FindDeep(/* … */);
        goto B8;

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B117;

    B53:
        // cmp w19, #0xd
        if (ArmCondition.EQ) goto B55;
        if (w19 != 0) goto B59;

    B55:
        if (x26 == 0) goto B67;
        if (w8 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        goto B59;

    B58:

    B59:
        return Result();

    B60:
        UnresolvedCall();
        goto B70;

    B61:
        UnresolvedCall();
        goto B70;

    B62:
        UnresolvedCall();
        goto B70;

    B63:
        UnresolvedCall();
        goto B70;

    B64:
        UnresolvedCall();
        goto B70;

    B65:
        UnresolvedCall();
        goto B70;

    B66:
        UnresolvedCall();
        goto B70;

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        goto B70;

    B69:
        UnresolvedCall();

    B70:
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B114;
        goto B114;
        goto B113;
        goto B113;
        goto B113;
        goto B114;
        goto B113;
        goto B113;
        goto B114;
        goto B114;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B114;
        goto B114;
        goto B113;
        goto B114;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B114;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B114;
        goto B113;
        goto B113;
        goto B113;

    B113:
        goto B115;

    B114:

    B115:
        // cmp w1, #1
        if (ArmCondition.NE) goto B118;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B53;

    B117:
        UnresolvedCall();

    B118:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RemoveComponentsInChildren<T>(GameObject gameObject)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B11;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B8;

    B7:
        UnityEngine.Object.Destroy(/* … */);
        // cmp x21, x8
        if (ArmCondition.GE) goto B10;

    B8:
        if (w8 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetPropFormationId(GameObject prop, int formationId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B7;

    B6:
        // cmp w23, w8
        if (ArmCondition.GE) goto B16;

    B7:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Renderer.materials;
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x22 == 0) goto B17;
        UnityEngine.Material.SetInt(/* … */);
        // cmp w25, w8
        if (ArmCondition.LT) goto B11;
        goto B6;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void SetupEyeLookAt(CharacterModel characterModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.Ik.LookAtEyeECollabo.Setup);

    B6:
        UnresolvedCall();
    }

}
