// Sekai.Core.Streaming.CharacterManager
namespace Sekai.Core.Streaming;

class CharacterManager
{
    static CharacterManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public CharacterManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BindTimeline(StreamingLivePerformanceController livePerformanceController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B31;
        // cmp w8, #1
        if (x19 == 0) goto B21;
        if (ArmCondition.LT) goto B40;
        goto B36;

    B35:
        // cmp w23, w8
        if (ArmCondition.GE) goto B40;

    B36:
        if (x25 == 0) goto B31;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;

    B12:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Object.name;
        Core.Streaming.StreamingLivePerformanceController.BindMotionTimeline(/* … */);
        if (x8 == 0) goto B31;
        if (x25 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;

    B18:
        if (x20 == 0) goto B31;
        _ = UnityEngine.Object.name;
        Core.Streaming.StreamingLivePerformanceController.BindTimeline(/* … */);
        // cmp w26, w8
        if (ArmCondition.LT) goto B18;
        goto B35;

    B21:
        if (ArmCondition.LT) goto B40;

    B23:
        if (x24 == 0) goto B31;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        // cmp w20, w8
        if (ArmCondition.LT) goto B23;

    B40:
        return;

    B29:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        _ = UnityEngine.Object.name;
        UnresolvedCall();
    }

    public static CharacterManager Create(Transform parent)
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

    private IEnumerator CreateReservedCharacter(List<CharacterManager.ReservedCharacterData> reservedCharacterList, float preloadReserveFirstCharacterDelay, float preloadReserveCharacterInterval)
    {
        // Generated implementations: 7, 2868 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator DelayedUnloadUnusedAssets(float delaySeconds)
    {
        // Generated implementations: 6, 316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    private void DestroyCharacter(int characterIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B71;
        // cmp w9, w20
        if (ArmCondition.LE) goto B70;
        // cmp w9, w20
        if (ArmCondition.LS) goto B72;
        if (x28 == 0) goto B71;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if (w8 == 0) goto B36;

    B9:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B80;

    B79:
        if (x22 != 0) goto B43;
        goto B53;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        if (x21 == 0) goto B71;
        if (x0 == 0) goto B71;
        Core.VirtualLive.LockOnModule.TryClearTarget(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B71;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B71;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B27;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B21:
        if (x22 == 0) goto B71;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 != 0) goto B26;
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();

    B27:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B29:
        if (x0 != 0) goto B35;
        goto B71;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B71;

    B35:
        Core.CharacterModel.UnloadAssetBundles(/* … */);
        if (w8 != 0) goto B9;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B79;

    B80:
        Core.Streaming.CharacterManager.ReserveMusicItemAssetUnload(/* … */);
        if (x22 == 0) goto B53;

    B43:
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;
        goto B47;

    B45:
        UnityEngine.Object.Destroy(/* … */);

    B46:
        // cmp x23, x8
        if (ArmCondition.GE) goto B53;

    B47:
        if (w8 == 0) goto B50;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B46;
        goto B51;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B46;

    B51:
        if (w8 != 0) goto B45;
        UnresolvedCall();
        goto B45;

    B53:
        if (x8 == 0) goto B71;
        // cmp w9, w20
        if (ArmCondition.LS) goto B72;
        if (x20 == 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = Core.Streaming.CharacterManager.IsEmptySpawnCharacter;
        if (w0 == 0) goto B70;
        Core.Streaming.CharacterManager.UnloadMusicItemAssetBundles(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B70:
        return;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
    }

    private void DestroyCharacterOnComplete(int characterIndex, bool isCompleteCharacter, bool isCompleteMusicItemProp)
    {
        if (w2 == 0) goto B3;
        if (w3 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.CharacterManager.DestroyCharacter);

    B3:
        return;
    }

    public CharacterModel FindVisibleCharacterModelById(int characterDataId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        goto B6;

    B4:
        // cmp w8, w19
        if (ArmCondition.EQ) goto B26;

    B5:
        if (x8 == 0) goto B27;

    B6:
        // cmp x22, x9
        if (ArmCondition.GE) goto B25;
        if (x24 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B13;
        goto B12;

    B11:
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x24 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x8 == 0) goto B21;
        CallIndirect(x9);
        if (x21 == 0) goto B27;
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B5;

    B21:
        if (x21 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B5;

    B25:

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    public MotionStreamingCharacterBase GetCharacter(int characterIndex)
    {
        if (x8 == 0) goto B5;
        if ((w1 & (1UL << 31)) != 0) goto B9;
        // cmp w9, w1
        if (ArmCondition.LE) goto B9;
        if (x8 == 0) goto B10;

    B9:
        return Result();

    B5:
        return Result();

    B10:
        UnresolvedCall();
    }

    public int GetCharacterId(int characterIndex, int costumeIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B13;
        if (x8 == 0) goto B14;
        if ((w19 & (1UL << 31)) != 0) goto B12;
        // cmp w9, w20
        if (ArmCondition.LE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        // cmp w8, w19
        if (ArmCondition.LE) goto B13;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public int[] GetCharacterIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B6:
        if (x8 == 0) goto B18;
        // cmp w22, w9
        if (ArmCondition.HS) goto B19;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B11:
        goto B15;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B13:
        if (x21 == 0) goto B18;

    B15:
        // cmp w22, w9
        if (ArmCondition.HS) goto B19;
        // cmp w22, w9
        if (ArmCondition.LT) goto B6;

    B17:
        return Result();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private CharacterManager.SpawnCharacterData GetReservedCharacter(CharacterManager.ReservedCharacterData reservedCharacterData)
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
        if (x0 == 0) goto B24;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B19;

    B6:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B33;
        // cmp w8, w9
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B23;
        Streaming.StreamingLiveData.CharacterCostumeData.IsEqualsCostume(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B21;

    B19:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B25;

    B20:

    B21:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B35;

    B24:
        UnresolvedCall();

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        goto B30;

    B27:
        UnresolvedCall();
        goto B35;

    B28:
        UnresolvedCall();
        goto B35;

    B29:

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B34;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:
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
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private CharacterManager.SpawnCharacterData InternalSpawnCharacter(int characterIndex, StreamingLiveData.CharacterCostumeData costumeData)
    {
        if (x2 == 0) goto B10;
        if (x8 == 0) goto B11;
        // cmp w9, w10
        if (ArmCondition.HS) goto B12;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B13;
        CallIndirect(x9);
        Core.Streaming.CharacterManager.StreamingCharacterSetup(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        goto B34;

    B11:
        UnresolvedCall();
        goto B34;

    B12:
        UnresolvedCall();
        goto B34;

    B13:
        UnresolvedCall();
        goto B34;
        goto B21;
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x20 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.Destroy(/* … */);

    B31:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsSpawnCharacter(int characterIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        // cmp w9, w19
        if (ArmCondition.LE) goto B9;
        if (ArmCondition.LS) goto B10;
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public bool IsSpawnCharacter(int characterIndex, StreamingLiveData.CharacterCostumeData checkCostumeData)
    {
        if (x8 == 0) goto B15;
        // cmp w9, w1
        if (ArmCondition.LE) goto B15;
        // cmp w9, w19
        if (ArmCondition.LS) goto B16;
        if (x20 == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B22:
        // cmp w9, w19
        if (ArmCondition.LE) goto B15;
        if (ArmCondition.LS) goto B16;
        if (x8 == 0) goto B17;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;

    B15:
        return Result();

    B25:
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B15;
        TailCall(Sekai.Streaming.StreamingLiveData.CharacterCostumeData.IsEqualsCostume);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    public bool IsUnspawningCharacter(int characterIndex)
    {
        if (x8 == 0) goto B5;
        // cmp w9, w1
        if (ArmCondition.LE) goto B9;
        if (ArmCondition.LS) goto B6;
        if (x8 == 0) goto B7;

    B5:
        return Result();

    B9:
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public void Release()
    {
        Core.Streaming.CharacterManager.StopCreateReservedCharacter(/* … */);
        if (x8 == 0) goto B4;

    B2:
        // cmp w20, w8
        if (ArmCondition.GE) goto B5;
        Core.Streaming.CharacterManager.DestroyCharacter(/* … */);
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();

    B5:
        return;
    }

    private void ReserveMusicItemAssetUnload(MotionStreamingMusicItemProp musicItemProp)
    {
        if (x1 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        // cmp w21, #1
        if (x19 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void ReserveMusicItemAssetUnload(int musicItemId, MusicItemSource source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (x20 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetReservedCharacter(int[] costumeIndexes, bool isPreload, float preloadReserveFirstCharacterDelay, float preloadReserveCharacterInterval)
    {
        if ((w8 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B98:
        if (x0 == 0) goto B96;
        System.Array.Copy(/* … */);
        if (x20 == 0) goto B96;
        System.Array.Copy(/* … */);
        if (w21 == 0) goto B48;
        if (x8 == 0) goto B96;
        if (x9 == 0) goto B77;
        if (x10 == 0) goto B77;
        // cmp x9, #1
        if (ArmCondition.EQ) goto B77;
        // cmp x10, #1
        if (ArmCondition.EQ) goto B77;
        // cmp x9, #2
        if (ArmCondition.EQ) goto B77;
        // cmp x10, #3
        if (ArmCondition.LO) goto B77;
        // cmp x9, #3
        if (ArmCondition.EQ) goto B77;
        // cmp x10, #3
        if (ArmCondition.EQ) goto B77;
        // cmp x9, #4
        if (ArmCondition.EQ) goto B77;
        // cmp x10, #5
        if (ArmCondition.LO) goto B77;
        // cmp x9, #5
        if (ArmCondition.EQ) goto B77;
        // cmp x10, #5
        if (ArmCondition.EQ) goto B77;
        // cmp x9, #6
        if (ArmCondition.EQ) goto B77;
        // cmp x10, #7
        if (ArmCondition.LO) goto B77;
        // cmp x9, #7
        if (ArmCondition.EQ) goto B77;
        // cmp x10, #7
        if (ArmCondition.EQ) goto B77;
        // cmp x9, #8
        if (ArmCondition.EQ) goto B77;
        // cmp x10, #9
        if (ArmCondition.LO) goto B77;
        // cmp x9, #9
        if (ArmCondition.EQ) goto B77;
        // cmp x10, #9
        if (ArmCondition.EQ) goto B77;
        // cmp w9, w10
        if (ArmCondition.NE) goto B99;
        // cmp w9, w10
        if (ArmCondition.NE) goto B99;
        // cmp w9, w10
        if (ArmCondition.NE) goto B99;
        // cmp w9, w10
        if (ArmCondition.NE) goto B99;
        // cmp w9, w10
        if (ArmCondition.NE) goto B99;
        // cmp w9, w10
        if (ArmCondition.NE) goto B99;
        // cmp w9, w10
        if (ArmCondition.NE) goto B99;
        // cmp w9, w10
        if (ArmCondition.NE) goto B99;
        // cmp w9, w10
        if (ArmCondition.NE) goto B99;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B75;

    B99:
        Core.Streaming.CharacterManager.StopCreateReservedCharacter(/* … */);
        Core.Streaming.CharacterManager.UnloadReservedCharacter(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B108;
        goto B103;

    B101:
        UnresolvedCall();
        UnresolvedCall();

    B102:
        // cmp x22, #0xa
        if (ArmCondition.EQ) goto B72;

    B103:
        // cmp x22, x8
        if (ArmCondition.HS) goto B77;
        // cmn w23, #1
        if (ArmCondition.EQ) goto B102;
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.Streaming.CharacterManager.IsSpawnCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 != 0) goto B101;
        goto B96;

    B48:
        Core.Streaming.CharacterManager.UnloadReservedCharacter(/* … */);
        if (x8 == 0) goto B96;
        if (x9 == 0) goto B77;
        // cmp x9, #1
        if (ArmCondition.EQ) goto B77;
        // cmp x9, #2
        if (ArmCondition.EQ) goto B77;
        // cmp x9, #3
        if (ArmCondition.EQ) goto B77;
        // cmp x9, #4
        if (ArmCondition.EQ) goto B77;
        // cmp x9, #5
        if (ArmCondition.EQ) goto B77;
        // cmp x9, #6
        if (ArmCondition.EQ) goto B77;
        // cmp x9, #7
        if (ArmCondition.EQ) goto B77;
        // cmp x9, #8
        if (ArmCondition.EQ) goto B77;
        // cmp x9, #9
        if (ArmCondition.EQ) goto B77;
        goto B75;

    B108:
        goto B110;

    B109:
        // cmp x22, #0xa
        if (ArmCondition.EQ) goto B72;

    B110:
        // cmp x22, x8
        if (ArmCondition.HS) goto B77;
        // cmn w23, #1
        if (ArmCondition.EQ) goto B109;
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.Streaming.CharacterManager.IsSpawnCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 != 0) goto B113;

    B96:
        UnresolvedCall();

    B72:
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        UnresolvedCall();

    B75:
        return;

    B77:
        UnresolvedCall();

    B113:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(StreamingLiveData data, StreamingLiveController controller, GyroCamera gyroCamera)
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
        if (x22 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B12;

    B7:
        // cmp x24, x8
        if (ArmCondition.GE) goto B13;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B10:
        // cmp x24, x8
        if (ArmCondition.HS) goto B55;
        UnresolvedCall();
        if (x23 != 0) goto B7;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B12;
        goto B16;

    B15:
        if (x8 == 0) goto B12;

    B16:
        // cmp w22, w9
        if (ArmCondition.GE) goto B25;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B12;
        UnresolvedCall();
        if (x25 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B21:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LT) goto B21;
        goto B15;

    B25:
        if (x8 == 0) goto B12;
        if (x10 == 0) goto B55;
        if (x9 == 0) goto B12;
        if (x11 == 0) goto B55;
        // cmp x10, #1
        if (ArmCondition.EQ) goto B55;
        // cmp x11, #1
        if (ArmCondition.EQ) goto B55;
        // cmp x10, #2
        if (ArmCondition.EQ) goto B55;
        // cmp x11, #3
        if (ArmCondition.LO) goto B55;
        // cmp x10, #3
        if (ArmCondition.EQ) goto B55;
        // cmp x11, #3
        if (ArmCondition.EQ) goto B55;
        // cmp x10, #4
        if (ArmCondition.EQ) goto B55;
        // cmp x11, #5
        if (ArmCondition.LO) goto B55;
        // cmp x10, #5
        if (ArmCondition.EQ) goto B55;
        // cmp x11, #5
        if (ArmCondition.EQ) goto B55;
        // cmp x10, #6
        if (ArmCondition.EQ) goto B55;
        // cmp x11, #7
        if (ArmCondition.LO) goto B55;
        // cmp x10, #7
        if (ArmCondition.EQ) goto B55;
        // cmp x11, #7
        if (ArmCondition.EQ) goto B55;
        // cmp x10, #8
        if (ArmCondition.EQ) goto B55;
        // cmp x11, #9
        if (ArmCondition.LO) goto B55;
        // cmp x10, #9
        if (ArmCondition.EQ) goto B55;
        // cmp x11, #9
        if (ArmCondition.EQ) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();

    B59:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B56;
        if (w8 == 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Streaming.CharacterLoaderCollaboE>(/* … */);
        if (x21 == 0) goto B53;
        UnresolvedCall();
        if (x0 == 0) goto B56;

    B53:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        return;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool SpawnCharacter(int characterIndex, int costumeIndex, bool useFx)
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
        if (x0 == 0) goto B53;
        // cmp w8, w21
        if (ArmCondition.LE) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B65;
        // cmp w8, w22
        if (ArmCondition.LE) goto B20;
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.Streaming.CharacterManager.IsSpawnCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        Core.Streaming.CharacterManager.IsSpawnCharacter(/* … */);
        if (w0 == 0) goto B43;
        if (x8 == 0) goto B65;
        // cmp w9, w21
        if (ArmCondition.LS) goto B66;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        goto B44;

    B43:

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B49;
        if (x0 == 0) goto B65;
        Core.VirtualLive.LockOnModule.IsTargeting(/* … */);
        goto B50;

    B49:

    B50:
        Core.Streaming.CharacterManager.IsSpawnCharacter(/* … */);
        if (w0 == 0) goto B51;
        Core.Streaming.CharacterManager.IsUnspawningCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        Core.Streaming.CharacterManager.UnspawnCharacter(/* … */);

    B51:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B65;
        UnresolvedCall();
        Core.Streaming.CharacterManager.GetReservedCharacter(/* … */);
        if (x0 != 0) goto B52;
        Core.Streaming.CharacterManager.InternalSpawnCharacter(/* … */);
        if (x0 == 0) goto B65;

    B52:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B54;

    B20:

    B53:
        return Result();

    B54:
        if (x26 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        if (w20 == 0) goto B30;
        if (x25 == 0) goto B65;
        Streaming.MotionStreamingCharacterBase.PlaySpawnTweenAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;
        if (x23 == 0) goto B65;
        Streaming.MotionStreamingMusicItemProp.PlaySpawnTweenAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);

    B30:
        if (x8 == 0) goto B65;
        UnresolvedCall();
        if (x0 == 0) goto B65;
        Core.VirtualLive.LockOnModule.CheckAndSwapTargetIfSameCharacter(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B64;
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B64;
        if (x1 == 0) goto B65;
        if (x22 == 0) goto B65;
        // cmp w8, w9
        if (ArmCondition.NE) goto B64;
        if (x0 == 0) goto B65;
        Core.VirtualLive.LockOnModule.SetTarget(/* … */);

    B64:
        goto B53;

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
    }

    private void StopCreateReservedCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B16;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        AssetManager.DisposeImmediate(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        UnresolvedCall();

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private CharacterManager.SpawnCharacterData StreamingCharacterSetup(int characterIndex, StreamingLiveData.CharacterCostumeData costumeData, CharacterModel characterModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B58;
        if (w8 == 0) goto B59;

    B56:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B60;

    B57:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        goto B89;

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B56;

    B59:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B57;

    B60:
        if (x23 == 0) goto B93;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B94;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B95;
        if (x24 == 0) goto B96;
        CallIndirect(x9);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B97;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B72;
        if (x0 == 0) goto B72;
        _ = Core.VirtualLive.GyroCamera.ZoomRate;
        if (x0 == 0) goto B105;
        Core.VirtualLive.LockOnHitCollision.OnUpdateZoom(/* … */);
        if (x25 == 0) goto B106;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x1 != 0) goto B18;
        UnresolvedCall();
        goto B166;

    B72:
        goto B73;

    B17:

    B18:
        UnresolvedCall();

    B73:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B98;
        Core.CharacterModel.SetupFormation(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B99;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x26 == 0) goto B100;
        UnityEngine.Object.set_name(/* … */);
        if (x8 == 0) goto B101;
        // cmp w9, w10
        if (ArmCondition.HS) goto B102;
        _ = UnityEngine.Component.transform;
        if (x26 == 0) goto B103;
        CallIndirect(x9);
        if (x0 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;
        goto B80;

    B79:
        // cmp w20, w8
        if (ArmCondition.GE) goto B87;

    B80:
        if (x27 == 0) goto B90;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B79;
        if (x28 == 0) goto B92;
        Core.MusicItemModel.Setup(/* … */);
        if (x26 == 0) goto B91;
        // cmp w8, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Object.set_name(/* … */);
        goto B79;

    B40:

    B87:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B89:
        return Result();

    B90:
        UnresolvedCall();
        goto B166;

    B91:
        UnresolvedCall();
        goto B166;

    B92:
        UnresolvedCall();
        goto B166;

    B93:
        UnresolvedCall();
        goto B166;

    B94:
        UnresolvedCall();
        goto B166;

    B95:
        UnresolvedCall();
        goto B166;

    B96:
        UnresolvedCall();
        goto B166;

    B97:
        UnresolvedCall();
        goto B166;

    B98:
        UnresolvedCall();
        goto B166;

    B99:
        UnresolvedCall();
        goto B166;

    B100:
        UnresolvedCall();
        goto B166;

    B101:
        UnresolvedCall();
        goto B166;

    B102:
        UnresolvedCall();
        goto B166;

    B103:
        UnresolvedCall();
        goto B166;

    B104:
        UnresolvedCall();
        goto B166;

    B105:
        UnresolvedCall();
        goto B166;

    B106:
        UnresolvedCall();
        goto B166;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B119;
        goto B119;
        goto B119;
        goto B119;

    B119:
        goto B149;
        goto B138;
        goto B138;
        goto B138;
        goto B128;
        goto B135;
        goto B135;
        goto B135;
        goto B135;

    B128:
        goto B149;
        goto B148;
        goto B148;
        goto B148;
        goto B138;
        goto B135;
        goto B135;

    B135:
        goto B149;
        goto B148;
        goto B138;

    B138:
        goto B149;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;
        goto B148;

    B148:

    B149:
        // cmp w1, #1
        if (ArmCondition.NE) goto B172;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B165;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B154;
        if (x24 == 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B154:
        if (x22 == 0) goto B167;
        // cmp w8, #1
        if (ArmCondition.LT) goto B167;
        goto B159;

    B157:
        UnityEngine.Object.Destroy(/* … */);

    B158:
        // cmp x19, x8
        if (ArmCondition.GE) goto B167;

    B159:
        UnresolvedCall();
        if (w8 == 0) goto B162;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B158;
        goto B163;

    B162:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B158;

    B163:
        UnresolvedCall();
        if (w8 != 0) goto B157;
        UnresolvedCall();
        goto B157;

    B165:
        UnresolvedCall();
        UnresolvedCall();

    B166:

    B167:
        if (w28 == 0) goto B171;
        if (x8 != 0) goto B169;

    B43:
        UnresolvedCall();

    B169:
        if (w1 == 0) goto B171;
        Core.Streaming.CharacterManager.ReserveMusicItemAssetUnload(/* … */);

    B171:
        UnresolvedCall();
        UnresolvedCall();

    B172:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool TryGetCharacter(int characterIndex, out MotionStreamingCharacterBase character)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if ((w20 & (1UL << 31)) != 0) goto B9;
        // cmp w9, w20
        if (ArmCondition.LE) goto B9;
        if (x8 == 0) goto B10;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(UnityEngine.Object.op_Inequality);

    B9:
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
    }

    private void UnloadMusicItemAssetBundles()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        goto B5;

    B4:
        Live.ModelUtility.UnloadMusicItemModel(/* … */);
        if (x0 == 0) goto B23;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B8:
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x0 == 0) goto B23;
        goto B15;

    B14:
        Live.ModelUtility.UnloadStreamingLiveMusicItemModel(/* … */);
        if (x0 == 0) goto B23;

    B15:
        // cmp w20, w8
        if (ArmCondition.GE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B18:
        UnresolvedCall();
        if (w0 == 0) goto B22;
        // cmp w2, #1
        if (ArmCondition.LT) goto B21;
        System.Array.Clear(/* … */);

    B21:
        return;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void UnloadReservedCharacter()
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
        _ = Core.Streaming.CharacterManager.IsEmptyReservedCharacter;
        if ((w0 & (1UL << 0)) != 0) goto B119;
        if (x0 == 0) goto B120;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B120;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if ((w9 & (1UL << 0)) != 0) goto B106;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B115;

    B106:
        if ((w9 & (1UL << 0)) != 0) goto B115;

    B11:
        UnresolvedCall();

    B115:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B72;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if (x20 == 0) goto B73;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.Destroy(/* … */);

    B23:
        if (x0 == 0) goto B74;
        Core.CharacterModel.UnloadAssetBundles(/* … */);

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x20 == 0) goto B75;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B116;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.Destroy(/* … */);

    B116:
        Core.Streaming.CharacterManager.ReserveMusicItemAssetUnload(/* … */);

    B39:
        if (x21 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B44;

    B42:
        UnityEngine.Object.Destroy(/* … */);

    B117:
        // cmp x25, x8
        if (ArmCondition.GE) goto B6;

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B117;
        if (w8 != 0) goto B42;
        UnresolvedCall();
        goto B42;

    B49:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B50:
        _ = Core.Streaming.CharacterManager.IsEmptySpawnCharacter;
        if ((w0 & (1UL << 0)) == 0) goto B67;
        _ = Core.Streaming.CharacterManager.IsEmptyReservedCharacter;
        if (w0 == 0) goto B67;
        Core.Streaming.CharacterManager.UnloadMusicItemAssetBundles(/* … */);
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B67:
        if (x0 == 0) goto B120;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B119:
        return;

    B72:
        UnresolvedCall();
        goto B61;

    B73:
        UnresolvedCall();
        goto B61;

    B74:
        UnresolvedCall();
        goto B61;

    B75:
        UnresolvedCall();

    B61:

    B120:
        UnresolvedCall();
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;

    B102:
        // cmp w1, #1
        if (ArmCondition.NE) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B50;
        UnresolvedCall();

    B105:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool UnspawnCharacter(int characterIndex, bool useFx)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B37;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B18;
        // cmp w9, w22
        if (ArmCondition.LE) goto B18;
        if (ArmCondition.LS) goto B38;
        if (x8 == 0) goto B37;
        if (w9 == 0) goto B41;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        goto B18;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B42:
        if (x9 == 0) goto B37;
        // cmp w8, w10
        if (ArmCondition.GE) goto B47;
        // cmp w8, w10
        if (ArmCondition.HS) goto B38;
        if (x11 == 0) goto B37;
        if ((w11 & (1UL << 0)) == 0) goto B47;

    B18:
        return Result();

    B47:
        // cmp w8, w10
        if (ArmCondition.HS) goto B38;
        if (x23 == 0) goto B37;
        if (w21 == 0) goto B27;
        if (x0 == 0) goto B37;
        Streaming.MotionStreamingCharacterBase.PlayUnSpawnTween(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B34;
        return Result();

    B27:
        if (x0 == 0) goto B37;
        Streaming.MotionStreamingCharacterBase.ResetTween(/* … */);
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;
        if (x0 == 0) goto B37;
        Streaming.MotionStreamingMusicItemProp.ResetTween(/* … */);

    B33:
        Core.Streaming.CharacterManager.DestroyCharacter(/* … */);
        goto B36;

    B34:
        if (x0 == 0) goto B37;
        Streaming.MotionStreamingMusicItemProp.PlayUnSpawnTween(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);

    B36:
        return Result();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
    }

    public void UpdateCharacter(int characterIndex, PoseData poseData, PoseData nextPoseData, float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B73;
        // cmp w9, w22
        if (ArmCondition.LE) goto B73;
        if (ArmCondition.LS) goto B75;
        if (x25 == 0) goto B74;
        if (w9 == 0) goto B78;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B73;

    B78:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B73;

    B10:
        if (x21 == 0) goto B74;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B82;

    B14:
        if (x20 == 0) goto B74;

    B82:
        if (x8 == 0) goto B74;
        UnresolvedCall();
        if (x0 == 0) goto B74;
        Core.VirtualLive.LockOnModule.CheckAndSwapTargetIfSameCharacter(/* … */);
        if (w8 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B19:
        if (w8 == 0) goto B30;

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;

    B21:
        if (x23 != 0) goto B37;
        goto B43;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B24:
        if (x23 == 0) goto B74;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B74;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B74;
        UnityEngine.GameObject.SetActive(/* … */);

    B29:
        CallIndirect(x9);
        if (w8 != 0) goto B20;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B31:
        if (x23 == 0) goto B74;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B74;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B36;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B74;
        UnityEngine.GameObject.SetActive(/* … */);

    B36:
        Streaming.MotionStreamingMusicItemProp.SetPose(/* … */);
        if (x23 == 0) goto B43;

    B37:
        // cmp w8, #1
        if (ArmCondition.LT) goto B43;
        goto B40;

    B39:
        // cmp w26, w8
        if (ArmCondition.GE) goto B43;

    B40:
        if (x21 == 0) goto B74;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B39;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B39;

    B43:
        if (w8 == 0) goto B46;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B47;
        goto B73;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B73;

    B47:
        if (x21 == 0) goto B74;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B67;
        if (x20 == 0) goto B74;
        // cmp w8, #1
        if (ArmCondition.NE) goto B67;
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B71;
        if (x0 == 0) goto B74;
        CallIndirect(x9);
        if (x0 == 0) goto B71;
        if (x0 == 0) goto B74;
        CallIndirect(x9);
        if (x0 == 0) goto B74;
        UnresolvedCall();
        if (x0 == 0) goto B71;
        if (x0 == 0) goto B74;
        CallIndirect(x9);
        if (x0 == 0) goto B71;
        // cmp w11, w10
        if (ArmCondition.LO) goto B71;
        // cmp x9, x8
        if (ArmCondition.NE) goto B71;
        if (x8 == 0) goto B74;
        if (x0 == 0) goto B74;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B74;
        UnresolvedCall();
        CallConstructor<System.WeakReference<object>>(/* … */);
        CallIndirect(x9);
        goto B71;

    B67:
        CallIndirect(x9);
        if (w0 == 0) goto B71;
        if (x20 == 0) goto B74;
        if ((w8 & (1UL << 0)) != 0) goto B71;
        CallIndirect(x9);

    B71:
        if (x8 == 0) goto B74;
        CallIndirect(x9);
        CallIndirect(x9);

    B73:
        return;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
    }

    private bool get_IsEmptyReservedCharacter()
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
        if (x0 == 0) goto B23;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B30;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B21:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B31;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B32;

    B30:

    B31:
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool get_IsEmptySpawnCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B5:
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B10:
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public CharacterManager.SpawnCharacterData[] get_SpawnCharacterArray()
    {
        return Result();
    }

}
