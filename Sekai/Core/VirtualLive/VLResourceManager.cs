// Sekai.Core.VirtualLive.VLResourceManager
namespace Sekai.Core.VirtualLive;

class VLResourceManager
{
    static VLResourceManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public VLResourceManager()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public CharacterModel GetCharacter(int character3dId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public CharacterModel GetCharacterAtIndex(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public EffectController GetEffect(string effectKey)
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
        System.String.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        _ = Core.VirtualLive.EffectController.IsPlaying;
        if ((w0 & (1UL << 0)) == 0) goto B25;
        // cmp w21, w8
        if (ArmCondition.LT) goto B9;

    B12:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (w8 == 0) goto B23;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B25:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B26:
        UnresolvedCall();
    }

    public GameObject GetExtentionModel(int stageId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public MusicItemModel GetMusicItemModel(int musicItemId)
    {
        // Generated implementations: 1, 52 bytes total.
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

    B2:
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;
        goto B21;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B15:
        if (w8 == 0) goto B24;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B26:
        UnresolvedCall();
    }

    public GameObject GetStage(StageModelData stageModelData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.StageFactory.OverrideStageTextures(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public GameObject[] GetStageDecorations(int musicId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public GameObject GetStageObject(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public VirtualLiveStageSettings GetStageSettings(int stageId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public void InstanceMusicVideoModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        Live.Model.MusicVideoModel.CreateInstance(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B63;
        Live.Model.MusicVideoModel.RegisterSetup3DType(/* … */);
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B63;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B20;
        goto B57;

    B19:
        CallIndirect(x9);
        if (x0 == 0) goto B57;

    B20:
        goto B22;

    B21:
        if (x20 == 0) goto B57;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x20 == 0) goto B59;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if (x0 == 0) goto B58;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B61;
        Live.Model.MusicVideoModel.RegisterVLAddonSettings(/* … */);
        goto B21;

    B47:
        if (x20 == 0) goto B55;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);

    B55:
        if (x19 != 0) goto B64;
        return;

    B57:
        UnresolvedCall();
        goto B62;

    B58:
        UnresolvedCall();
        goto B62;

    B59:
        UnresolvedCall();
        goto B62;

    B60:
        UnresolvedCall();
        goto B62;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B48;
        goto B55;

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Load()
    {
        // Generated implementations: 15, 556 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B613;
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

    B613:
        if (x8 == 0) goto B414;
        if (x8 == 0) goto B414;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x21 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        if (x21 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B27;
        if (x21 != 0) goto B31;
        goto B28;

    B27:
        UnresolvedCall();
        if (x21 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B35;
        if (x21 == 0) goto B36;

    B33:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B614;
        goto B414;

    B35:
        UnresolvedCall();
        if (x21 != 0) goto B33;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B414;

    B614:
        if (x9 == 0) goto B615;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B615:
        UnresolvedCall();
        goto B616;

    B44:

    B616:
        CallIndirect(x9);

    B46:
        if (x20 == 0) goto B417;
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B74;
        if (x20 == 0) goto B418;
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        Live.ModelUtility.CreateMusicItemModel(/* … */);
        if (x0 == 0) goto B420;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B419;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B421;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B437;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B71:
        if (x0 == 0) goto B423;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B422;
        UnresolvedCall();
        goto B46;

    B74:
        if (x21 == 0) goto B82;

    B75:
        if (x9 == 0) goto B79;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B77;

    B79:
        UnresolvedCall();
        goto B81;

    B80:

    B81:
        CallIndirect(x8);

    B82:
        if (x20 != 0) goto B764;
        // cmp w22, #0xa
        if (ArmCondition.EQ) goto B85;
        if (w22 != 0) goto B413;

    B85:
        if (x8 == 0) goto B414;
        if (x8 == 0) goto B414;
        if (x0 == 0) goto B414;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B89:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B133;
        if ((w9 & (1UL << 0)) != 0) goto B618;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B94;
        goto B95;

    B618:
        if ((w9 & (1UL << 0)) != 0) goto B95;

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B435;
        if (x0 == 0) goto B436;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B103;
        Core.StageFactory.CreateVirtualLiveStage(/* … */);
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x21 == 0) goto B441;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B442;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B103:
        if (x0 == 0) goto B434;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B113;
        Core.StageFactory.TryCreateVirtualLiveMcExtension(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B111;
        if (w8 != 0) goto B108;
        UnresolvedCall();

    B108:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x0 == 0) goto B448;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B451;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B113;

    B111:
        if (x0 == 0) goto B450;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B113:
        if ((w8 & (1UL << 0)) != 0) goto B620;
        UnresolvedCall();

    B620:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B89;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B440;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B128;
        Core.StageFactory.CreateVirtualLiveDecorations(/* … */);
        if (x0 == 0) goto B449;
        // cmp w9, #1
        if (ArmCondition.LT) goto B126;

    B623:
        // cmp w8, w9
        if (ArmCondition.HS) goto B415;
        if (w8 != 0) goto B124;
        UnresolvedCall();

    B124:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x22 == 0) goto B416;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B623;

    B126:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B452;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B128:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B443;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B89;
        if ((w8 & (1UL << 0)) == 0) goto B89;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        Core.StageFactory.CreateVirtualLiveOverrideTextures(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B453;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B89;

    B133:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B134:
        if (x8 == 0) goto B414;
        if (x8 == 0) goto B414;
        if (x0 == 0) goto B414;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B138:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B631;
        if ((w9 & (1UL << 0)) != 0) goto B629;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B143;
        goto B144;

    B629:
        if ((w9 & (1UL << 0)) != 0) goto B144;

    B143:
        UnresolvedCall();

    B144:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B425;
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        AssetBundleNames.GetVirtualLiveExtensionModelBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B426;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B138;
        if (x0 == 0) goto B438;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B138;
        Core.StageFactory.CreateVirtualLiveExtentionModel(/* … */);
        if (w8 != 0) goto B153;
        UnresolvedCall();

    B153:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x21 == 0) goto B445;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B444;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B138;

    B631:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B157:
        if (x8 == 0) goto B414;
        if (x8 == 0) goto B414;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B162;
        if (x21 != 0) goto B166;
        goto B163;

    B162:
        UnresolvedCall();
        if (x21 != 0) goto B166;

    B163:
        if (w9 != 0) goto B165;
        UnresolvedCall();

    B165:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B166:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B169;
        if (x21 != 0) goto B173;
        goto B170;

    B169:
        UnresolvedCall();
        if (x21 != 0) goto B173;

    B170:
        if (w9 != 0) goto B172;
        UnresolvedCall();

    B172:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B173:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B176;
        if (x21 != 0) goto B632;
        goto B177;

    B176:
        UnresolvedCall();
        if (x21 != 0) goto B632;

    B177:
        if (w9 != 0) goto B179;
        UnresolvedCall();

    B179:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B632:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B414;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B182:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B189;
        if ((w9 & (1UL << 0)) != 0) goto B634;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B187;
        goto B188;

    B634:
        if ((w9 & (1UL << 0)) != 0) goto B188;

    B187:
        UnresolvedCall();

    B188:
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.VLResourceManager.LoadStageObject(/* … */);
        goto B182;

    B189:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B190:
        if (x8 == 0) goto B414;
        if (x8 == 0) goto B414;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B195;
        if (x21 != 0) goto B635;
        goto B196;

    B195:
        UnresolvedCall();
        if (x21 != 0) goto B635;

    B196:
        if (w9 != 0) goto B198;
        UnresolvedCall();

    B198:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B635:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B414;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B201:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B208;
        if ((w9 & (1UL << 0)) != 0) goto B637;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B206;
        goto B207;

    B637:
        if ((w9 & (1UL << 0)) != 0) goto B207;

    B206:
        UnresolvedCall();

    B207:
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.VLResourceManager.LoadStageObject(/* … */);
        goto B201;

    B208:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B209:
        if (x8 == 0) goto B414;
        if (x8 == 0) goto B414;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B639;
        if (x1 != 0) goto B642;
        goto B640;

    B639:
        UnresolvedCall();
        if (x1 != 0) goto B642;

    B640:
        if (w9 != 0) goto B641;
        UnresolvedCall();

    B641:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B642:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B644;
        if (x1 != 0) goto B647;
        goto B645;

    B644:
        UnresolvedCall();
        if (x1 != 0) goto B647;

    B645:
        if (w9 != 0) goto B646;
        UnresolvedCall();

    B646:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B647:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B414;
        // cmp w9, #1
        if (ArmCondition.LT) goto B275;

    B228:
        // cmp w8, w9
        if (ArmCondition.HS) goto B424;
        if (x21 == 0) goto B414;
        if (x9 == 0) goto B650;

    B232:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B653;
        if (ArmCondition.NE) goto B232;

    B650:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 != 0) goto B652;

    B651:
        UnresolvedCall();

    B652:
        AssetBundleNames.GetVirtualLivePerformerEffectBundleName(/* … */);
        if (x9 == 0) goto B242;

    B240:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B243;
        if (ArmCondition.NE) goto B240;

    B242:
        UnresolvedCall();
        goto B244;

    B653:
        CallIndirect(x8);
        if (w9 != 0) goto B652;
        goto B651;

    B243:

    B244:
        CallIndirect(x8);
        if (w8 != 0) goto B655;
        UnresolvedCall();

    B655:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w9 != 0) goto B657;
        UnresolvedCall();

    B657:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B414;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B414;
        Core.VirtualLive.EffectController.Setup(/* … */);
        if (x9 == 0) goto B254;

    B252:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B256;
        if (ArmCondition.NE) goto B252;

    B254:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B257;
        goto B414;

    B256:
        CallIndirect(x8);
        if (x23 == 0) goto B414;

    B257:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B266;
        if (x9 == 0) goto B262;

    B260:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B263;
        if (ArmCondition.NE) goto B260;

    B262:
        UnresolvedCall();
        goto B264;

    B263:

    B264:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B414;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B266:
        if (x9 == 0) goto B270;

    B268:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B272;
        if (ArmCondition.NE) goto B268;

    B270:
        UnresolvedCall();
        CallIndirect(x8);
        if (x23 != 0) goto B273;
        goto B414;

    B272:
        CallIndirect(x8);
        if (x23 == 0) goto B414;

    B273:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B414;
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.LT) goto B228;

    B275:
        if (x8 == 0) goto B414;
        if (x8 == 0) goto B414;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B660;
        if (x1 != 0) goto B663;
        goto B661;

    B660:
        UnresolvedCall();
        if (x1 != 0) goto B663;

    B661:
        if (w9 != 0) goto B662;
        UnresolvedCall();

    B662:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B663:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B414;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B286:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B307;
        if ((w9 & (1UL << 0)) != 0) goto B664;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B291;
        goto B292;

    B664:
        if ((w9 & (1UL << 0)) != 0) goto B292;

    B291:
        UnresolvedCall();

    B292:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B294;
        UnresolvedCall();

    B294:
        AssetBundleNames.GetVirtualLivePerformerEffectBundleName(/* … */);
        if (w8 != 0) goto B296;
        UnresolvedCall();

    B296:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 != 0) goto B665;
        UnresolvedCall();

    B665:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B430;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B431;
        Core.VirtualLive.EffectController.Setup(/* … */);
        if (x0 == 0) goto B429;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B304;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B439;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B304:
        if (x0 == 0) goto B432;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B433;
        UnresolvedCall();
        goto B286;

    B307:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B308:
        if (x8 == 0) goto B414;
        if (x8 == 0) goto B414;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B667;
        if (x20 != 0) goto B317;
        goto B668;

    B667:
        UnresolvedCall();
        if (x20 != 0) goto B317;

    B668:
        if (w9 != 0) goto B669;
        UnresolvedCall();

    B669:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B317:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B671;
        if (x20 != 0) goto B324;
        goto B672;

    B671:
        UnresolvedCall();
        if (x20 != 0) goto B324;

    B672:
        if (w9 != 0) goto B673;
        UnresolvedCall();

    B673:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B324:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B675;
        if (x20 != 0) goto B331;
        goto B676;

    B675:
        UnresolvedCall();
        if (x20 != 0) goto B331;

    B676:
        if (w9 != 0) goto B677;
        UnresolvedCall();

    B677:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B331:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B414;
        // cmp w9, #1
        if (ArmCondition.LT) goto B351;

    B680:
        // cmp w8, w9
        if (ArmCondition.HS) goto B424;
        if (x26 == 0) goto B414;
        if (w8 != 0) goto B682;
        UnresolvedCall();

    B682:
        AssetBundleNames.GetVirtualLiveEffectBundleName(/* … */);
        if (w9 != 0) goto B684;
        UnresolvedCall();

    B684:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w9 != 0) goto B686;
        UnresolvedCall();

    B686:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B414;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B414;
        Core.VirtualLive.EffectController.Setup(/* … */);
        if (x0 == 0) goto B414;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B348;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B414;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B348:
        if (x0 == 0) goto B414;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B414;
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.LT) goto B680;

    B351:
        if (x8 == 0) goto B414;
        if (x8 == 0) goto B414;
        if (x0 == 0) goto B414;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B357;

    B355:
        if (w8 == 0) goto B385;

    B356:
        CP.LogUtility.LogError(/* … */);

    B357:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B386;
        if ((w9 & (1UL << 0)) != 0) goto B689;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B362;
        goto B363;

    B689:
        if ((w9 & (1UL << 0)) != 0) goto B363;

    B362:
        UnresolvedCall();

    B363:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B427;
        if (x0 == 0) goto B428;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B357;
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B368;
        UnresolvedCall();

    B368:
        AssetBundleNames.GetVirtualLiveStageSettingsBundleName(/* … */);
        if (w8 != 0) goto B370;
        UnresolvedCall();

    B370:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 != 0) goto B372;
        UnresolvedCall();

    B372:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B376;
        if (x20 == 0) goto B446;
        Core.VirtualLive.VirtualLiveStageSettings.Setup(/* … */);
        if (x0 == 0) goto B447;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B357;

    B376:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B379;
        if ((w8 & (1UL << 0)) == 0) goto B380;
        goto B381;

    B379:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B381;

    B380:
        UnresolvedCall();

    B381:
        if (w8 != 0) goto B383;
        UnresolvedCall();

    B383:
        if ((w8 & (1UL << 0)) != 0) goto B355;
        UnresolvedCall();
        goto B355;

    B385:
        UnresolvedCall();
        goto B356;

    B386:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B387:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B389;

    B388:
        UnresolvedCall();

    B389:
        // cmp w22, w8
        if (ArmCondition.GE) goto B397;
        if (w8 != 0) goto B392;
        UnresolvedCall();

    B392:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B414;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B414;
        Core.VirtualLive.StampViewBase.Setup(/* … */);
        if (x0 == 0) goto B414;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (w8 != 0) goto B389;
        goto B388;

    B397:
        if (w8 != 0) goto B399;

    B398:
        UnresolvedCall();

    B399:
        // cmp w22, w8
        if (ArmCondition.GE) goto B407;
        if (w8 != 0) goto B402;
        UnresolvedCall();

    B402:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B414;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B414;
        Core.VirtualLive.StampViewBase.Setup(/* … */);
        if (x0 == 0) goto B414;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (w8 != 0) goto B399;
        goto B398;

    B407:
        if (w8 != 0) goto B409;
        UnresolvedCall();

    B409:
        AssetBundleNames.GetVirtualLiveSEBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B414;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B413;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B414;
        SoundManager.LoadSoundBundle(/* … */);

    B413:
        return;

    B414:
        UnresolvedCall();

    B415:
        UnresolvedCall();
        goto B454;

    B416:
        UnresolvedCall();
        goto B454;

    B417:
        UnresolvedCall();
        goto B454;

    B418:
        UnresolvedCall();
        goto B454;

    B419:
        UnresolvedCall();
        goto B454;

    B420:
        UnresolvedCall();
        goto B454;

    B421:
        UnresolvedCall();
        goto B454;

    B422:
        UnresolvedCall();
        goto B454;

    B423:
        UnresolvedCall();
        goto B454;

    B424:
        UnresolvedCall();

    B425:
        UnresolvedCall();
        goto B454;

    B426:
        UnresolvedCall();
        goto B454;

    B427:
        UnresolvedCall();
        goto B454;

    B428:
        UnresolvedCall();
        goto B454;

    B429:
        UnresolvedCall();
        goto B454;

    B430:
        UnresolvedCall();
        goto B454;

    B431:
        UnresolvedCall();
        goto B454;

    B432:
        UnresolvedCall();
        goto B454;

    B433:
        UnresolvedCall();
        goto B454;

    B434:
        UnresolvedCall();
        goto B454;

    B435:
        UnresolvedCall();
        goto B454;

    B436:
        UnresolvedCall();
        goto B454;

    B437:
        UnresolvedCall();
        goto B454;

    B438:
        UnresolvedCall();
        goto B454;

    B439:
        UnresolvedCall();
        goto B454;

    B440:
        UnresolvedCall();
        goto B454;

    B441:
        UnresolvedCall();
        goto B454;

    B442:
        UnresolvedCall();
        goto B454;

    B443:
        UnresolvedCall();
        goto B454;

    B444:
        UnresolvedCall();
        goto B454;

    B445:
        UnresolvedCall();
        goto B454;

    B446:
        UnresolvedCall();
        goto B454;

    B447:
        UnresolvedCall();
        goto B454;

    B448:
        UnresolvedCall();
        goto B454;

    B449:
        UnresolvedCall();
        goto B454;

    B450:
        UnresolvedCall();
        goto B454;

    B451:
        UnresolvedCall();
        goto B454;

    B452:
        UnresolvedCall();
        goto B454;

    B453:
        UnresolvedCall();

    B454:
        goto B607;
        goto B754;
        goto B607;
        goto B727;
        goto B607;
        goto B607;
        goto B607;
        goto B607;
        goto B751;
        goto B751;
        goto B751;
        goto B607;
        goto B607;
        goto B727;
        goto B607;
        goto B727;
        goto B607;
        goto B607;
        goto B727;
        goto B727;
        goto B607;
        goto B727;
        goto B607;
        goto B751;
        goto B744;
        goto B744;
        goto B751;
        goto B751;
        goto B751;
        goto B754;
        goto B754;
        goto B754;
        goto B754;
        goto B754;
        goto B754;
        goto B748;
        goto B748;
        goto B748;
        goto B727;
        goto B607;
        goto B607;
        goto B727;
        goto B607;
        goto B607;
        goto B727;
        goto B607;
        goto B727;
        goto B607;
        goto B607;
        goto B607;
        goto B607;
        goto B738;
        goto B751;
        goto B751;
        goto B751;
        goto B751;
        goto B754;
        goto B754;
        goto B759;
        goto B758;
        goto B751;
        goto B727;
        goto B727;

    B727:
        goto B607;
        goto B607;
        goto B607;
        goto B738;
        goto B748;
        goto B748;
        goto B748;
        goto B748;
        goto B738;
        goto B738;
        goto B738;

    B738:
        goto B748;
        goto B748;
        goto B748;
        goto B748;
        goto B748;
        goto B744;

    B744:
        goto B751;
        goto B751;
        goto B754;
        goto B754;
        goto B754;
        goto B754;
        goto B754;
        goto B583;
        goto B588;
        goto B607;
        goto B748;
        goto B751;
        goto B754;
        goto B583;
        goto B588;
        goto B754;
        goto B607;
        goto B748;
        goto B758;
        goto B759;
        goto B759;
        goto B758;
        goto B758;
        goto B758;
        goto B758;
        goto B758;
        goto B759;
        goto B759;
        goto B759;
        goto B758;
        goto B607;
        goto B607;

    B748:
        // cmp w1, #1
        if (ArmCondition.NE) goto B750;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B308;
        goto B764;

    B750:
        UnresolvedCall();
        goto B611;

    B751:
        // cmp w1, #1
        if (ArmCondition.NE) goto B753;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B387;
        goto B764;

    B753:
        UnresolvedCall();
        goto B611;

    B754:
        // cmp w1, #1
        if (ArmCondition.NE) goto B756;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B157;
        goto B764;

    B756:
        UnresolvedCall();
        goto B611;

    B583:
        // cmp w1, #1
        if (ArmCondition.NE) goto B587;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B209;
        goto B764;

    B587:
        UnresolvedCall();
        goto B611;

    B588:
        // cmp w1, #1
        if (ArmCondition.NE) goto B592;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B190;
        goto B764;

    B592:
        UnresolvedCall();
        goto B611;
        goto B759;

    B758:
        goto B760;
        goto B759;
        goto B759;

    B759:

    B760:
        // cmp w1, #1
        if (ArmCondition.NE) goto B762;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B75;
        goto B82;

    B762:
        UnresolvedCall();
        goto B611;
        goto B607;
        goto B607;

    B607:
        // cmp w1, #1
        if (ArmCondition.NE) goto B609;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B134;

    B764:
        UnresolvedCall();

    B609:
        UnresolvedCall();

    B611:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void LoadStageObject(string bundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Live.ModelUtility.CreateStageObject(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x21 == 0) goto B13;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add);

    B13:
        UnresolvedCall();
    }

    public void LoadStateCharacter(int[] character3dIds, bool isMcState, int musicId = 0)
    {
        // Generated implementations: 2, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B120;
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

    B120:
        if (w22 == 0) goto B8;
        if (w8 != 0) goto B121;
        UnresolvedCall();

    B121:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        goto B123;

    B8:

    B123:
        if (x8 == 0) goto B147;
        if (x8 == 0) goto B147;
        if (x8 == 0) goto B124;
        // cmp w12, w11
        if (ArmCondition.HS) goto B125;

    B124:
        if (x24 != 0) goto B16;
        goto B147;

    B125:
        // cmp x10, x9
        if (x24 == 0) goto B147;

    B16:
        // cmp w8, #1
        if (ArmCondition.LT) goto B77;
        goto B19;

    B127:
        UnresolvedCall();

    B128:
        // cmp x20, x8
        if (ArmCondition.GE) goto B77;

    B19:
        if (x8 == 0) goto B147;
        if (x8 == 0) goto B147;
        if (x0 == 0) goto B147;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B128;
        if (x8 == 0) goto B147;
        if (x8 == 0) goto B147;
        if (x0 == 0) goto B147;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B52;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B150;

    B129:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (x8 == 0) goto B147;
        if (x8 == 0) goto B147;
        UnresolvedCall();
        CallConstructor<Scripts.Live.Common.CharacterLightData>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        Live.ModelUtility.CreateCharacterModel(/* … */);
        if (w8 == 0) goto B132;
        if (x28 == 0) goto B147;
        Core.CharacterModel.SetupShadowController(/* … */);
        goto B95;

    B132:
        if (x28 == 0) goto B147;
        Core.CharacterModel.SetupOriginalSpringParams(/* … */);

    B95:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B147;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B147;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B46;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B46:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B48;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B48:
        _ = UnityEngine.Component.gameObject;
        Ik.IKUtility.SetupCharacterLookAtIK(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B147;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B57;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B107;
        goto B71;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B129;

    B150:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.VLResourceManager.<>c__DisplayClass29_0>(/* … */);
        if (x28 == 0) goto B147;
        if (x26 == 0) goto B147;
        if (x8 == 0) goto B147;
        CharacterUtility.IsMiku(/* … */);
        if (w0 == 0) goto B140;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B147;
        if (x0 == 0) goto B147;
        MasterCharacter3D.GetUnitType(/* … */);
        if (x19 == 0) goto B147;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 != 0) goto B141;
        goto B147;

    B57:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B71;

    B107:
        if (x8 == 0) goto B71;
        _ = Core.VirtualLive.GyroCamera.ZoomRate;
        if (x24 == 0) goto B147;
        Core.VirtualLive.LockOnHitCollision.OnUpdateZoom(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B115;
        UnresolvedCall();
        if (x0 != 0) goto B143;
        goto B80;

    B140:
        if (x0 == 0) goto B147;

    B141:
        if (x25 == 0) goto B147;
        if (w8 == 0) goto B63;
        if (x19 != 0) goto B142;
        goto B64;

    B63:
        UnresolvedCall();
        if (x19 != 0) goto B142;

    B64:
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B142:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B115:

    B143:
        UnresolvedCall();

    B71:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B147;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x26 == 0) goto B147;
        if (x8 == 0) goto B147;
        if (x0 == 0) goto B147;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 != 0) goto B127;

    B147:
        UnresolvedCall();

    B77:
        // cmp x9, x8
        if (ArmCondition.NE) goto B81;
        return;

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
    }

    public void RecycleObject(GameObject obj)
    {
        if (x1 == 0) goto B3;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B4;
        UnityEngine.Transform.SetParent(/* … */);
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void RecycleObjects(GameObject[] objects)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B5;

    B4:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B8;

    B5:
        if (x21 == 0) goto B4;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B7;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B8:
        return;

    B7:
        UnresolvedCall();
    }

    public void RecycleStage(GameObject stage)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (x19 == 0) goto B10;

    B4:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.SetParent(/* … */);
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        Core.StageFactory.OverrideStageTextures(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x19 != 0) goto B4;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void RegisterMusicVideoCameraModel(Camera avatarCamera, SubCamera subCamera)
    {
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B23:
        if (x8 == 0) goto B9;

    B24:
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoCameraModel>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B21;
        TailCall(Sekai.Live.Model.MusicVideoModel.RegisterMainCameraModel);

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B26:
        UnresolvedCall();
        if (x8 != 0) goto B24;

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    public void RegisterMusicVideoCharacterModel(IVLCharacterResource characterResource)
    {
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B23:
        if (x8 == 0) goto B9;

    B24:
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoCharacterModel>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B21;
        TailCall(Sekai.Live.Model.MusicVideoModel.RegisterMainCharacterModel);

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B26:
        UnresolvedCall();
        if (x8 != 0) goto B24;

    B9:
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(CP.LogUtility.LogError);

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    public void RegisterMusicVideoLightModel(StageManager stageManager)
    {
        if ((w8 & (1UL << 0)) == 0) goto B56;
        if ((w8 & (1UL << 0)) == 0) goto B57;

    B55:
        if (x8 == 0) goto B19;

    B3:
        if (x19 == 0) goto B53;
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B28;

    B6:
        if (x8 == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B8:
        if (w8 == 0) goto B47;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        if (x21 == 0) goto B29;

    B14:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B53;
        _ = System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B53;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CopyTo(/* … */);
        goto B58;

    B56:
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
        if ((w8 & (1UL << 0)) != 0) goto B55;

    B57:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B19:
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B21:
        if (w8 == 0) goto B43;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(CP.LogUtility.LogError);

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B28:
        if (x21 != 0) goto B14;

    B29:
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B31:
        if (w8 == 0) goto B51;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        CP.LogUtility.LogError(/* … */);

    B58:
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoLightModel>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x0 == 0) goto B53;
        TailCall(Sekai.Live.Model.MusicVideoModel.RegisterMainLightModel);

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B53:
        UnresolvedCall();
    }

    public void SetCharacterFormation(int character3dId, int formationId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B5;
        Core.CharacterModel.SetupFormation(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B5;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.SetParent);

    B5:
        UnresolvedCall();
    }

    public void SpawnStamp(int stampId, Vector3 position, bool isOtherRoom, PlayerView followPlayer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0
        if (x20 == 0) goto B24;
        if (w8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<MasterStampModel>(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        CallIndirect(x9);
        if (x0 == 0) goto B24;
        if (x9 == 0) goto B26;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B11;

    B26:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B16;
        goto B24;

    B27:
        CallIndirect(x9);
        if (x0 == 0) goto B24;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x22 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        UnityEngine.Transform.set_position(/* … */);
        if (x24 == 0) goto B24;
        Core.VirtualLive.StampView.PlayAsOtherPlayer(/* … */);
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public bool TryGetMcExtension(int stageId, out GameObject extension)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void Unload()
    {
        // Generated implementations: 13, 500 bytes total.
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
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetVirtualLiveSEBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B271;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B271;
        SoundManager.UnloadSoundBundle(/* … */);

    B8:
        if (x8 == 0) goto B271;
        if (x8 == 0) goto B271;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B19;
        if (x21 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B26;
        if (x21 != 0) goto B30;
        goto B27;

    B26:
        UnresolvedCall();
        if (x21 != 0) goto B30;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B33;
        if (x21 != 0) goto B37;
        goto B34;

    B33:
        UnresolvedCall();
        if (x21 != 0) goto B37;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B41;
        if (x21 == 0) goto B42;

    B39:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B366;
        goto B271;

    B41:
        UnresolvedCall();
        if (x21 != 0) goto B39;

    B42:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B271;

    B366:
        if (x9 == 0) goto B367;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B367:
        UnresolvedCall();
        goto B368;

    B50:

    B368:
        CallIndirect(x9);
        if (x0 == 0) goto B71;

    B53:
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B72;
        if (x20 == 0) goto B273;
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B67;

    B66:

    B67:
        CallIndirect(x8);
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        Live.ModelUtility.UnloadMusicItemModel(/* … */);
        if (x0 == 0) goto B272;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x20 != 0) goto B53;

    B71:
        UnresolvedCall();
        goto B291;

    B72:
        if (x21 == 0) goto B80;

    B73:
        if (x9 == 0) goto B77;

    B75:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B75;

    B77:
        UnresolvedCall();
        goto B79;

    B78:

    B79:
        CallIndirect(x8);

    B80:
        if (x20 != 0) goto B357;
        // cmp w22, #0xa
        if (ArmCondition.EQ) goto B83;
        if (w22 != 0) goto B270;

    B83:
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B271;
        if (x8 == 0) goto B271;
        if (x0 == 0) goto B271;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B88:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B111;
        if ((w9 & (1UL << 0)) != 0) goto B369;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B93;
        goto B94;

    B369:
        if ((w9 & (1UL << 0)) != 0) goto B94;

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B278;
        if (x0 == 0) goto B279;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B99;
        Core.StageFactory.UnloadVirtualLiveStage(/* … */);
        if (x0 == 0) goto B283;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B99:
        if ((w8 & (1UL << 0)) != 0) goto B370;
        UnresolvedCall();

    B370:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B88;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B284;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B106;
        Core.StageFactory.UnloadVirtualLiveDecorations(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B289;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B106:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B285;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if ((w8 & (1UL << 0)) == 0) goto B88;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        Core.StageFactory.UnloadVirtualLiveOverrideTextures(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B290;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B88;

    B111:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B112:
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B271;
        if (x8 == 0) goto B271;
        if (x0 == 0) goto B271;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B119:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B134;
        if ((w9 & (1UL << 0)) != 0) goto B372;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B124;
        goto B125;

    B372:
        if ((w9 & (1UL << 0)) != 0) goto B125;

    B124:
        UnresolvedCall();

    B125:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B276;
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B128;
        UnresolvedCall();

    B128:
        AssetBundleNames.GetVirtualLiveExtensionModelBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B277;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B119;
        if (x0 == 0) goto B282;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B119;
        Core.StageFactory.UnloadVirtualLiveExtentionModel(/* … */);
        if (x0 == 0) goto B288;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B119;

    B134:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B135:
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 != 0) goto B138;
        UnresolvedCall();

    B138:
        Core.CharacterShadowController.ClearShadowMeshAndMaterial(/* … */);
        if (x8 == 0) goto B271;
        if (x8 == 0) goto B271;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B143;
        if (x21 != 0) goto B147;
        goto B144;

    B143:
        UnresolvedCall();
        if (x21 != 0) goto B147;

    B144:
        if (w9 != 0) goto B146;
        UnresolvedCall();

    B146:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B147:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B150;
        if (x21 != 0) goto B154;
        goto B151;

    B150:
        UnresolvedCall();
        if (x21 != 0) goto B154;

    B151:
        if (w9 != 0) goto B153;
        UnresolvedCall();

    B153:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B154:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B157;
        if (x21 != 0) goto B373;
        goto B158;

    B157:
        UnresolvedCall();
        if (x21 != 0) goto B373;

    B158:
        if (w9 != 0) goto B160;
        UnresolvedCall();

    B160:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B373:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B271;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B163:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B375;
        if ((w9 & (1UL << 0)) != 0) goto B374;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B168;
        goto B169;

    B374:
        if ((w9 & (1UL << 0)) != 0) goto B169;

    B168:
        UnresolvedCall();

    B169:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B171;
        UnresolvedCall();

    B171:
        Live.ModelUtility.UnloadStageObject(/* … */);
        if (x0 == 0) goto B275;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B163;

    B375:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B174:
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B271;
        if (x8 == 0) goto B271;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B377;
        if (x1 != 0) goto B380;
        goto B378;

    B377:
        UnresolvedCall();
        if (x1 != 0) goto B380;

    B378:
        if (w9 != 0) goto B379;
        UnresolvedCall();

    B379:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B380:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B382;
        if (x1 != 0) goto B385;
        goto B383;

    B382:
        UnresolvedCall();
        if (x1 != 0) goto B385;

    B383:
        if (w9 != 0) goto B384;
        UnresolvedCall();

    B384:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B385:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B271;
        // cmp w9, #1
        if (ArmCondition.LT) goto B213;

    B194:
        // cmp w8, w9
        if (ArmCondition.HS) goto B274;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B271;
        if (x9 == 0) goto B388;

    B198:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B391;
        if (ArmCondition.NE) goto B198;

    B388:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 != 0) goto B390;

    B389:
        UnresolvedCall();

    B390:
        AssetBundleNames.GetVirtualLivePerformerEffectBundleName(/* … */);
        if (x22 == 0) goto B271;
        AssetManager.Dispose(/* … */);
        if (x9 == 0) goto B209;

    B207:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B211;
        if (ArmCondition.NE) goto B207;

    B209:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B212;
        goto B271;

    B391:
        CallIndirect(x8);
        if (w9 != 0) goto B390;
        goto B389;

    B211:
        CallIndirect(x8);
        if (x22 == 0) goto B271;

    B212:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B194;

    B213:
        if (x8 == 0) goto B271;
        if (x8 == 0) goto B271;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B394;
        if (x1 != 0) goto B397;
        goto B395;

    B394:
        UnresolvedCall();
        if (x1 != 0) goto B397;

    B395:
        if (w9 != 0) goto B396;
        UnresolvedCall();

    B396:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B397:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B399;
        if (x1 != 0) goto B402;
        goto B400;

    B399:
        UnresolvedCall();
        if (x1 != 0) goto B402;

    B400:
        if (w9 != 0) goto B401;
        UnresolvedCall();

    B401:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B402:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B404;
        if (x1 != 0) goto B407;
        goto B405;

    B404:
        UnresolvedCall();
        if (x1 != 0) goto B407;

    B405:
        if (w9 != 0) goto B406;
        UnresolvedCall();

    B406:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B407:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B271;
        // cmp w9, #1
        if (ArmCondition.LT) goto B246;

    B239:
        // cmp w8, w9
        if (ArmCondition.HS) goto B274;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B271;
        if (w8 != 0) goto B243;
        UnresolvedCall();

    B243:
        AssetBundleNames.GetVirtualLiveEffectBundleName(/* … */);
        if (x21 == 0) goto B271;
        AssetManager.Dispose(/* … */);
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B239;

    B246:
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B271;
        if (x8 == 0) goto B271;
        if (x0 == 0) goto B271;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B251:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B263;
        if ((w9 & (1UL << 0)) != 0) goto B412;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B256;
        goto B257;

    B412:
        if ((w9 & (1UL << 0)) != 0) goto B257;

    B256:
        UnresolvedCall();

    B257:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B280;
        if (x0 == 0) goto B281;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B251;
        System.Int32.ToString(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B286;
        AssetManager.Dispose(/* … */);
        if (x0 == 0) goto B287;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B251;

    B263:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B264:
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B414;
        UnresolvedCall();

    B414:
        if (x0 == 0) goto B271;
        Live.Model.MusicVideoModel.OnDestroy(/* … */);

    B270:
        return;

    B271:
        UnresolvedCall();

    B272:
        UnresolvedCall();
        goto B291;

    B273:
        UnresolvedCall();
        goto B291;

    B274:
        UnresolvedCall();

    B275:
        UnresolvedCall();
        goto B291;

    B276:
        UnresolvedCall();
        goto B291;

    B277:
        UnresolvedCall();
        goto B291;

    B278:
        UnresolvedCall();
        goto B291;

    B279:
        UnresolvedCall();
        goto B291;

    B280:
        UnresolvedCall();
        goto B291;

    B281:
        UnresolvedCall();
        goto B291;

    B282:
        UnresolvedCall();
        goto B291;

    B283:
        UnresolvedCall();
        goto B291;

    B284:
        UnresolvedCall();
        goto B291;

    B285:
        UnresolvedCall();
        goto B291;

    B286:
        UnresolvedCall();
        goto B291;

    B287:
        UnresolvedCall();
        goto B291;

    B288:
        UnresolvedCall();
        goto B291;

    B289:
        UnresolvedCall();
        goto B291;

    B290:
        UnresolvedCall();

    B291:
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B326;
        goto B351;
        goto B351;
        goto B415;
        goto B415;
        goto B415;
        goto B415;
        goto B415;
        goto B415;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B326;
        goto B351;
        goto B415;
        goto B415;
        goto B415;
        goto B343;
        goto B343;
        goto B343;
        goto B326;

    B326:
        goto B351;
        goto B351;
        goto B351;
        goto B351;
        goto B416;
        goto B416;
        goto B415;
        goto B343;
        goto B351;
        goto B416;
        goto B351;
        goto B416;
        goto B343;
        goto B361;
        goto B361;
        goto B361;
        goto B361;

    B415:
        // cmp w1, #1
        if (ArmCondition.NE) goto B346;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B264;
        goto B357;

    B346:
        UnresolvedCall();
        goto B365;

    B343:
        // cmp w1, #1
        if (ArmCondition.NE) goto B350;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B112;
        goto B357;

    B350:
        UnresolvedCall();
        goto B365;

    B351:
        // cmp w1, #1
        if (ArmCondition.NE) goto B354;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B135;
        goto B357;

    B354:
        UnresolvedCall();
        goto B365;

    B416:
        // cmp w1, #1
        if (ArmCondition.NE) goto B358;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B174;

    B357:
        UnresolvedCall();

    B358:
        UnresolvedCall();
        goto B365;
        goto B361;
        goto B361;

    B361:
        // cmp w1, #1
        if (ArmCondition.NE) goto B364;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B73;
        goto B80;

    B364:
        UnresolvedCall();

    B365:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UnloadCharacter()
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

    B2:
        if (x0 == 0) goto B50;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B7;
        // cmp w12, w11
        if (ArmCondition.HS) goto B9;

    B7:
        if (x0 != 0) goto B10;
        goto B50;

    B9:
        // cmp x10, x9
        if (x0 == 0) goto B50;

    B10:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B13;

    B12:
        UnityEngine.Object.Destroy(/* … */);

    B13:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B78;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x27 == 0) goto B77;
        if (x20 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B48;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B33;
        UnresolvedCall();
        if (x1 != 0) goto B34;
        goto B52;

    B77:
        if (x20 != 0) goto B35;
        goto B51;

    B33:

    B34:
        UnresolvedCall();

    B35:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B78:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B81;

    B38:
        // cmp w19, #5
        if (ArmCondition.EQ) goto B79;
        if (w19 != 0) goto B47;

    B79:
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x19 == 0) goto B50;
        UnresolvedCall();
        if (w0 == 0) goto B45;
        // cmp w2, #1
        if (ArmCondition.LT) goto B46;
        System.Array.Clear(/* … */);
        goto B46;

    B45:

    B46:

    B47:
        return;

    B48:
        UnresolvedCall();
        goto B53;

    B49:
        UnresolvedCall();
        goto B53;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        goto B53;

    B52:
        UnresolvedCall();

    B53:
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B38;

    B81:
        UnresolvedCall();

    B82:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public int get_CharacterCount()
    {
        return Result();
    }

    private void set_CharacterCount(int value)
    {
        return;
    }

}
