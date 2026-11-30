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
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B11;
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
        Live.Model.MusicVideoModel.CreateInstance(/* … */);
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.Live.Model.MusicVideoModel.RegisterSetup3DType);

    B4:
        UnresolvedCall();
    }

    public void Load()
    {
        // Generated implementations: 15, 572 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        if (x0 != 0) goto B39;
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

    B39:
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);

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
        if (x20 == 0) goto B419;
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
        if (x0 == 0) goto B418;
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
        if (x20 != 0) goto B609;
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
        if ((w9 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B94;
        goto B95;

    B93:
        if ((w9 & (1UL << 0)) != 0) goto B95;

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B434;
        if (x0 == 0) goto B435;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B103;
        Core.StageFactory.CreateVirtualLiveStage(/* … */);
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x21 == 0) goto B442;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B443;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B103:
        if (x0 == 0) goto B436;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B113;
        Core.StageFactory.TryCreateVirtualLiveMcExtension(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B111;
        if (w8 != 0) goto B108;
        UnresolvedCall();

    B108:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x0 == 0) goto B450;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B451;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B113;

    B111:
        if (x0 == 0) goto B452;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B113:
        if ((w8 & (1UL << 0)) != 0) goto B115;
        UnresolvedCall();

    B115:
        UnresolvedCall();
        if (w8 == 0) goto B89;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B438;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B128;
        Core.StageFactory.CreateVirtualLiveDecorations(/* … */);
        if (x0 == 0) goto B444;
        // cmp w8, #1
        if (ArmCondition.LT) goto B126;

    B121:
        // cmp w9, w8
        if (ArmCondition.HS) goto B415;
        if (w8 != 0) goto B124;
        UnresolvedCall();

    B124:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x22 == 0) goto B416;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w9, w8
        if (ArmCondition.LT) goto B121;

    B126:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B445;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B128:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B439;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B89;
        if (w8 == 0) goto B89;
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
        if ((w0 & (1UL << 0)) == 0) goto B156;
        if ((w9 & (1UL << 0)) != 0) goto B142;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B143;
        goto B144;

    B142:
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
        if (x0 == 0) goto B440;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B138;
        Core.StageFactory.CreateVirtualLiveExtentionModel(/* … */);
        if (w8 != 0) goto B153;
        UnresolvedCall();

    B153:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x21 == 0) goto B446;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B447;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B138;

    B156:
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
        if (x21 != 0) goto B180;
        goto B177;

    B176:
        UnresolvedCall();
        if (x21 != 0) goto B180;

    B177:
        if (w9 != 0) goto B179;
        UnresolvedCall();

    B179:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B180:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B414;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B182:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B189;
        if ((w9 & (1UL << 0)) != 0) goto B186;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B187;
        goto B188;

    B186:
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
        if (x21 != 0) goto B199;
        goto B196;

    B195:
        UnresolvedCall();
        if (x21 != 0) goto B199;

    B196:
        if (w9 != 0) goto B198;
        UnresolvedCall();

    B198:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B199:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B414;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B201:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B208;
        if ((w9 & (1UL << 0)) != 0) goto B205;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B206;
        goto B207;

    B205:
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
        if (w8 == 0) goto B214;
        if (x21 != 0) goto B218;
        goto B215;

    B214:
        UnresolvedCall();
        if (x21 != 0) goto B218;

    B215:
        if (w9 != 0) goto B217;
        UnresolvedCall();

    B217:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B218:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B221;
        if (x21 != 0) goto B225;
        goto B222;

    B221:
        UnresolvedCall();
        if (x21 != 0) goto B225;

    B222:
        if (w9 != 0) goto B224;
        UnresolvedCall();

    B224:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B225:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B414;
        // cmp w9, #1
        if (ArmCondition.LT) goto B275;

    B228:
        // cmp w8, w9
        if (ArmCondition.HS) goto B424;
        if (x21 == 0) goto B414;
        if (x9 == 0) goto B234;

    B232:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B235;
        if (ArmCondition.NE) goto B232;

    B234:
        UnresolvedCall();
        goto B236;

    B235:

    B236:
        CallIndirect(x8);
        if (w8 != 0) goto B238;
        UnresolvedCall();

    B238:
        AssetBundleNames.GetVirtualLivePerformerEffectBundleName(/* … */);
        if (x9 == 0) goto B242;

    B240:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B243;
        if (ArmCondition.NE) goto B240;

    B242:
        UnresolvedCall();
        goto B244;

    B243:

    B244:
        CallIndirect(x8);
        if (w8 != 0) goto B246;
        UnresolvedCall();

    B246:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 != 0) goto B248;
        UnresolvedCall();

    B248:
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
        if (w8 == 0) goto B280;
        if (x21 != 0) goto B284;
        goto B281;

    B280:
        UnresolvedCall();
        if (x21 != 0) goto B284;

    B281:
        if (w9 != 0) goto B283;
        UnresolvedCall();

    B283:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B284:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B414;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B286:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B307;
        if ((w9 & (1UL << 0)) != 0) goto B290;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B291;
        goto B292;

    B290:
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
        if (w8 != 0) goto B298;
        UnresolvedCall();

    B298:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B429;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B430;
        Core.VirtualLive.EffectController.Setup(/* … */);
        if (x0 == 0) goto B431;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B304;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B441;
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
        if (w8 == 0) goto B313;
        if (x21 != 0) goto B317;
        goto B314;

    B313:
        UnresolvedCall();
        if (x21 != 0) goto B317;

    B314:
        if (w9 != 0) goto B316;
        UnresolvedCall();

    B316:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B317:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B320;
        if (x21 != 0) goto B324;
        goto B321;

    B320:
        UnresolvedCall();
        if (x21 != 0) goto B324;

    B321:
        if (w9 != 0) goto B323;
        UnresolvedCall();

    B323:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B324:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B327;
        if (x21 != 0) goto B331;
        goto B328;

    B327:
        UnresolvedCall();
        if (x21 != 0) goto B331;

    B328:
        if (w9 != 0) goto B330;
        UnresolvedCall();

    B330:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B331:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B414;
        // cmp w8, #1
        if (ArmCondition.LT) goto B351;

    B334:
        // cmp w9, w8
        if (ArmCondition.HS) goto B424;
        if (x25 == 0) goto B414;
        if (w8 != 0) goto B338;
        UnresolvedCall();

    B338:
        AssetBundleNames.GetVirtualLiveEffectBundleName(/* … */);
        if (w8 != 0) goto B340;
        UnresolvedCall();

    B340:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w8 != 0) goto B342;
        UnresolvedCall();

    B342:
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
        // cmp w9, w8
        if (ArmCondition.LT) goto B334;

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
        if ((w9 & (1UL << 0)) != 0) goto B361;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B362;
        goto B363;

    B361:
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
        if (x20 == 0) goto B448;
        Core.VirtualLive.VirtualLiveStageSettings.Setup(/* … */);
        if (x0 == 0) goto B449;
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
        goto B606;
        goto B577;
        goto B606;
        goto B571;
        goto B571;
        goto B571;
        goto B519;
        goto B606;
        goto B606;
        goto B606;
        goto B606;
        goto B606;
        goto B606;
        goto B606;
        goto B519;
        goto B519;
        goto B519;
        goto B606;
        goto B534;
        goto B534;
        goto B571;
        goto B571;
        goto B571;
        goto B571;
        goto B537;
        goto B537;
        goto B577;
        goto B577;
        goto B577;
        goto B577;
        goto B519;
        goto B606;
        goto B606;
        goto B606;
        goto B519;
        goto B565;
        goto B565;
        goto B565;
        goto B519;
        goto B606;
        goto B519;
        goto B606;
        goto B606;
        goto B606;
        goto B606;
        goto B528;
        goto B571;
        goto B571;
        goto B571;
        goto B571;
        goto B537;
        goto B577;
        goto B598;
        goto B606;
        goto B519;
        goto B606;
        goto B606;
        goto B519;
        goto B606;
        goto B594;
        goto B571;
        goto B606;
        goto B606;
        goto B519;
        goto B519;

    B519:
        goto B607;
        goto B528;
        goto B565;
        goto B528;
        goto B528;
        goto B565;
        goto B565;
        goto B565;
        goto B528;

    B528:
        goto B566;
        goto B565;
        goto B565;
        goto B565;
        goto B565;
        goto B534;

    B534:
        goto B572;
        goto B571;
        goto B537;

    B537:
        goto B578;
        goto B577;
        goto B577;
        goto B577;
        goto B583;
        goto B588;
        goto B606;
        goto B565;
        goto B571;
        goto B577;
        goto B583;
        goto B588;
        goto B577;
        goto B606;
        goto B565;
        goto B594;
        goto B598;
        goto B598;
        goto B594;
        goto B594;
        goto B594;
        goto B594;
        goto B594;
        goto B598;
        goto B598;
        goto B598;
        goto B594;
        goto B606;

    B565:

    B566:
        // cmp w1, #1
        if (ArmCondition.NE) goto B570;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B308;
        goto B609;

    B570:
        UnresolvedCall();
        goto B611;

    B571:

    B572:
        // cmp w1, #1
        if (ArmCondition.NE) goto B576;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B387;
        goto B609;

    B576:
        UnresolvedCall();
        goto B611;

    B577:

    B578:
        // cmp w1, #1
        if (ArmCondition.NE) goto B582;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B157;
        goto B609;

    B582:
        UnresolvedCall();
        goto B611;

    B583:
        // cmp w1, #1
        if (ArmCondition.NE) goto B587;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B209;
        goto B609;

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
        goto B609;

    B592:
        UnresolvedCall();
        goto B611;
        goto B598;

    B594:
        goto B599;
        goto B606;
        goto B598;
        goto B598;

    B598:

    B599:
        // cmp w1, #1
        if (ArmCondition.NE) goto B603;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B75;
        goto B82;

    B603:
        UnresolvedCall();
        goto B611;
        goto B606;
        goto B606;

    B606:

    B607:
        // cmp w1, #1
        if (ArmCondition.NE) goto B610;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B134;

    B609:
        UnresolvedCall();

    B610:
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
        if (w22 == 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        goto B83;

    B8:

    B83:
        if (x8 == 0) goto B79;
        if (x8 == 0) goto B79;
        if (x8 == 0) goto B84;
        // cmp w12, w11
        if (ArmCondition.HS) goto B85;

    B84:
        if (x26 != 0) goto B16;
        goto B79;

    B85:
        // cmp x10, x9
        if (x26 == 0) goto B79;

    B16:
        // cmp w8, #1
        if (ArmCondition.LT) goto B77;
        goto B19;

    B18:
        // cmp x24, x8
        if (ArmCondition.GE) goto B77;

    B19:
        if (x8 == 0) goto B79;
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B79;
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B52;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B98;

    B89:
        if (w8 != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (x8 == 0) goto B79;
        if (x8 == 0) goto B79;
        UnresolvedCall();
        CallConstructor<Scripts.Live.Common.CharacterLightData>(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        Live.ModelUtility.CreateCharacterModel(/* … */);
        if (w8 == 0) goto B93;
        if (x25 == 0) goto B79;
        Core.CharacterModel.SetupShadowController(/* … */);
        goto B95;

    B93:
        if (x25 == 0) goto B79;
        // cmp w23, #0
        Core.CharacterModel.SetupOriginalSpringParams(/* … */);

    B95:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B79;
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
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B57;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B107;
        goto B71;

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B89;

    B98:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.VLResourceManager.<>c__DisplayClass29_0>(/* … */);
        if (x25 == 0) goto B79;
        if (x27 == 0) goto B79;
        if (x8 == 0) goto B79;
        CharacterUtility.IsMiku(/* … */);
        if (w0 == 0) goto B111;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        MasterCharacter3D.GetUnitType(/* … */);
        if (x19 == 0) goto B79;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B79;
        goto B113;

    B57:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B71;

    B107:
        if (x8 == 0) goto B71;
        _ = Core.VirtualLive.GyroCamera.ZoomRate;
        if (x26 == 0) goto B79;
        Core.VirtualLive.LockOnHitCollision.OnUpdateZoom(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B115;
        UnresolvedCall();
        if (x0 != 0) goto B70;
        goto B80;

    B111:
        if (x8 == 0) goto B79;

    B113:
        if (x23 == 0) goto B79;
        if (w8 == 0) goto B63;
        if (x19 != 0) goto B114;
        goto B64;

    B63:
        UnresolvedCall();
        if (x19 != 0) goto B114;

    B64:
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B114:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B31;
        goto B30;

    B115:

    B70:
        UnresolvedCall();

    B71:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x27 == 0) goto B79;
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B79;
        UnresolvedCall();
        goto B18;

    B77:
        // cmp x9, x8
        if (ArmCondition.NE) goto B81;
        return;

    B79:
        UnresolvedCall();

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

    B3:
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.SetActive(/* … */);

    B4:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B8;

    B5:
        if (x21 == 0) goto B4;
        _ = UnityEngine.GameObject.transform;
        if (x0 != 0) goto B3;
        UnresolvedCall();

    B8:
        return;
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
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (x8 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoCameraModel>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B21;
        TailCall(Sekai.Live.Model.MusicVideoModel.RegisterMainCameraModel);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B3;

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
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (x8 == 0) goto B9;

    B3:
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoCharacterModel>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B21;
        TailCall(Sekai.Live.Model.MusicVideoModel.RegisterMainCharacterModel);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B3;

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
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B2:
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
        goto B37;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B18:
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

    B37:
        UnresolvedCall();
        CallConstructor<Live.Model.MusicVideoLightModel>(/* … */);
        if (w8 != 0) goto B39;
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B16;
        goto B24;

    B15:
        CallIndirect(x8);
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
        // Generated implementations: 13, 516 bytes total.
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
        if (x0 != 0) goto B45;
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

    B45:
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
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
        if ((w9 & (1UL << 0)) != 0) goto B92;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B93;
        goto B94;

    B92:
        if ((w9 & (1UL << 0)) != 0) goto B94;

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B280;
        if (x0 == 0) goto B281;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B99;
        Core.StageFactory.UnloadVirtualLiveStage(/* … */);
        if (x0 == 0) goto B287;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B99:
        if ((w8 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();

    B101:
        UnresolvedCall();
        if (w8 == 0) goto B88;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B283;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B106;
        Core.StageFactory.UnloadVirtualLiveDecorations(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B288;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B106:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B282;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if (w8 == 0) goto B88;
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
        if ((w9 & (1UL << 0)) != 0) goto B123;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B124;
        goto B125;

    B123:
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
        if (x0 == 0) goto B284;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B119;
        Core.StageFactory.UnloadVirtualLiveExtentionModel(/* … */);
        if (x0 == 0) goto B289;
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
        if (x21 != 0) goto B161;
        goto B158;

    B157:
        UnresolvedCall();
        if (x21 != 0) goto B161;

    B158:
        if (w9 != 0) goto B160;
        UnresolvedCall();

    B160:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B161:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B271;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B163:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B173;
        if ((w9 & (1UL << 0)) != 0) goto B167;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B168;
        goto B169;

    B167:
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

    B173:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B174:
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B271;
        if (x8 == 0) goto B271;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B180;
        if (x21 != 0) goto B184;
        goto B181;

    B180:
        UnresolvedCall();
        if (x21 != 0) goto B184;

    B181:
        if (w9 != 0) goto B183;
        UnresolvedCall();

    B183:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B184:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B187;
        if (x21 != 0) goto B191;
        goto B188;

    B187:
        UnresolvedCall();
        if (x21 != 0) goto B191;

    B188:
        if (w9 != 0) goto B190;
        UnresolvedCall();

    B190:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B191:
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
        if (x9 == 0) goto B200;

    B198:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B201;
        if (ArmCondition.NE) goto B198;

    B200:
        UnresolvedCall();
        goto B202;

    B201:

    B202:
        CallIndirect(x8);
        if (w8 != 0) goto B204;
        UnresolvedCall();

    B204:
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
        if (w8 == 0) goto B218;
        if (x21 != 0) goto B222;
        goto B219;

    B218:
        UnresolvedCall();
        if (x21 != 0) goto B222;

    B219:
        if (w9 != 0) goto B221;
        UnresolvedCall();

    B221:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B222:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B225;
        if (x21 != 0) goto B229;
        goto B226;

    B225:
        UnresolvedCall();
        if (x21 != 0) goto B229;

    B226:
        if (w9 != 0) goto B228;
        UnresolvedCall();

    B228:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B229:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B232;
        if (x21 != 0) goto B236;
        goto B233;

    B232:
        UnresolvedCall();
        if (x21 != 0) goto B236;

    B233:
        if (w9 != 0) goto B235;
        UnresolvedCall();

    B235:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B236:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B271;
        // cmp w9, #1
        if (ArmCondition.LT) goto B246;

    B239:
        // cmp w8, w9
        if (ArmCondition.HS) goto B274;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B271;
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
        if ((w9 & (1UL << 0)) != 0) goto B255;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B256;
        goto B257;

    B255:
        if ((w9 & (1UL << 0)) != 0) goto B257;

    B256:
        UnresolvedCall();

    B257:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B278;
        if (x0 == 0) goto B279;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B251;
        System.Int32.ToString(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B285;
        AssetManager.Dispose(/* … */);
        if (x0 == 0) goto B286;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B251;

    B263:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B264:
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B271;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 != 0) goto B268;
        UnresolvedCall();

    B268:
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
        goto B326;
        goto B351;
        goto B351;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B347;
        goto B347;
        goto B347;
        goto B347;
        goto B347;
        goto B347;
        goto B326;
        goto B351;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B343;
        goto B347;
        goto B347;
        goto B347;
        goto B326;

    B326:
        goto B351;
        goto B351;
        goto B351;
        goto B351;
        goto B355;
        goto B355;
        goto B343;
        goto B347;
        goto B351;
        goto B355;
        goto B351;
        goto B355;
        goto B343;
        goto B361;
        goto B361;
        goto B361;
        goto B361;

    B343:
        // cmp w1, #1
        if (ArmCondition.NE) goto B346;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B112;
        goto B357;

    B346:
        UnresolvedCall();
        goto B365;

    B347:
        // cmp w1, #1
        if (ArmCondition.NE) goto B350;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B264;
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

    B355:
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
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B17:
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
        if (x28 == 0) goto B31;
        if (x21 == 0) goto B49;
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

    B31:
        if (x21 != 0) goto B35;
        goto B51;

    B33:

    B34:
        UnresolvedCall();

    B35:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B37:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B69;

    B38:
        // cmp w19, #5
        if (ArmCondition.EQ) goto B40;
        if (w19 != 0) goto B47;

    B40:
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
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B38;

    B69:
        UnresolvedCall();

    B70:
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
