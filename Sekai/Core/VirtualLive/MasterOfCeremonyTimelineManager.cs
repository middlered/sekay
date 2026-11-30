// Sekai.Core.VirtualLive.MasterOfCeremonyTimelineManager
namespace Sekai.Core.VirtualLive;

class MasterOfCeremonyTimelineManager
{
    static MasterOfCeremonyTimelineManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MasterOfCeremonyTimelineManager()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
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
        TailCall(System.Object..ctor);
    }

    private int GetSpawnCharacterIndex(int character3dId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B19;
        goto B5;

    B4:
        if (x22 == 0) goto B19;

    B5:
        // cmp x23, x8
        if (ArmCondition.GE) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (w8 == 0) goto B4;
        if (x8 == 0) goto B19;
        // cmp x23, x9
        if (ArmCondition.HS) goto B33;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, w20
        if (ArmCondition.NE) goto B4;
        goto B28;

    B13:

    B14:
        // cmp x20, x8
        if (ArmCondition.GE) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if (w8 == 0) goto B28;
        if (x22 != 0) goto B14;

    B19:
        UnresolvedCall();

    B20:
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B22:
        if (w8 == 0) goto B31;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);

    B28:
        return Result();

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B33:
        UnresolvedCall();
    }

    public void Play(float time = 0)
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
        if (x0 == 0) goto B69;
        UnityEngine.Playables.PlayableDirector.Pause(/* … */);
        if (x0 == 0) goto B69;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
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
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.MCTimelineUtil.IsSpawnedCharacter(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SpawnCharacter(/* … */);
        if (x8 == 0) goto B72;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B73;
        Core.VirtualLive.MCTimelineUtil.KeepLockOnCharacter(/* … */);
        if (x21 == 0) goto B71;
        _ = UnityEngine.Component.transform;
        Core.VirtualLive.MCTimelineUtil.GetLastPosition(/* … */);
        if (x22 == 0) goto B74;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B70;
        _ = UnityEngine.Transform.position;
        Core.VirtualLive.MCTimelineUtil.GetLastRotate(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x22 == 0) goto B75;
        UnityEngine.Transform.set_rotation(/* … */);
        Core.VirtualLive.MCTimelineUtil.GetLastMotion(/* … */);
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        Core.VirtualLive.PerformerModel.ChangeMotion(/* … */);

    B35:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        Core.VirtualLive.PerformerModel.ChangeFacial(/* … */);

    B37:
        _ = UnityEngine.Component.gameObject;
        Core.VirtualLive.MCTimelineUtil.IsSpawnedCharacter(/* … */);
        if (x21 == 0) goto B76;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B39:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B40:
        if (x0 == 0) goto B69;
        CallIndirect(x9);
        Core.VirtualLive.MCTimelineUtil.SetLightSetting(/* … */);
        Core.VirtualLive.MCTimelineUtil.GetPenlightColorSetting(/* … */);
        if (x0 == 0) goto B59;
        Core.VirtualLive.MCTimelineUtil.GetPenlightColorSetting(/* … */);
        if (x0 == 0) goto B51;
        if (x8 == 0) goto B69;
        // cmp w12, w11
        if (ArmCondition.LO) goto B69;
        // cmp x10, x9
        if (ArmCondition.NE) goto B69;
        if (w1 == 0) goto B66;
        if (x9 == 0) goto B69;
        if (x9 == 0) goto B69;
        if (x0 == 0) goto B69;
        Core.VirtualLive.FarAvatarGroup.ChangePenlightRandomColor(/* … */);

    B51:
        if (x8 == 0) goto B69;

    B52:
        // cmp w12, w11
        if (ArmCondition.LO) goto B69;
        // cmp x10, x9
        if (ArmCondition.NE) goto B69;
        if (w1 == 0) goto B62;
        if (x9 == 0) goto B69;
        if (x9 == 0) goto B69;
        if (x0 == 0) goto B69;
        Core.VirtualLive.FarAvatarGroup.ChangePenlightRandomColor(/* … */);

    B59:
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetOffset(/* … */);
        if (x0 == 0) goto B69;

    B60:
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        if (x0 == 0) goto B69;
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        return;

    B62:
        if (x9 == 0) goto B69;
        if (x0 == 0) goto B69;
        Core.VirtualLive.AvatarManager.ChangeOtherPenlightColor(/* … */);
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetOffset(/* … */);
        if (x0 != 0) goto B60;
        goto B69;

    B66:
        if (x9 == 0) goto B69;
        if (x0 == 0) goto B69;
        Core.VirtualLive.AvatarManager.ChangeOtherPenlightColor(/* … */);
        if (x8 != 0) goto B52;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        goto B77;

    B71:
        UnresolvedCall();
        goto B77;

    B72:
        UnresolvedCall();
        goto B77;

    B73:
        UnresolvedCall();
        goto B77;

    B74:
        UnresolvedCall();
        goto B77;

    B75:
        UnresolvedCall();
        goto B77;

    B76:
        UnresolvedCall();

    B77:
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;

    B107:
        // cmp w1, #1
        if (ArmCondition.NE) goto B110;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B40;
        UnresolvedCall();

    B110:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetAudienceTrack()
    {
        // Generated implementations: 1, 164 bytes total.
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

    B2:
        if (x0 == 0) goto B29;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B27;
        if (x8 == 0) goto B26;
        // cmp w13, w12
        if (ArmCondition.LO) goto B26;
        // cmp x13, x10
        if (ArmCondition.NE) goto B26;
        // cmp x9, x10
        UnresolvedCall();
        goto B12;

    B23:

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B30;

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        goto B24;

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetCharacterTrack(int characterId)
    {
        // Generated implementations: 1, 96 bytes total.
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
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        if (x23 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B84;
        CallIndirect(x9);
        UnresolvedCall();
        if (x8 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B17;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B15:
        if (x23 == 0) goto B84;
        UnresolvedCall();

    B17:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B23;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B21:
        if (x23 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();

    B23:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;
        goto B29;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B27:
        if (x23 == 0) goto B84;
        UnresolvedCall();
        UnresolvedCall();

    B29:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTracks<object>(/* … */);
        if (x0 == 0) goto B84;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B83;
        UnresolvedCall();
        goto B31;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B40:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B43;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        goto B75;

    B43:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B75;

    B44:
        if (x23 == 0) goto B84;
        UnresolvedCall();
        if (x0 == 0) goto B84;
        CallIndirect(x9);
        if (x0 == 0) goto B84;
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B54;
        goto B84;

    B53:
        CallIndirect(x8);
        if (x0 == 0) goto B84;

    B54:
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B61;
        goto B84;

    B60:
        CallIndirect(x8);
        if (x0 == 0) goto B84;

    B61:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B64;
        if (x25 != 0) goto B68;
        goto B65;

    B64:
        UnresolvedCall();
        if (x25 != 0) goto B68;

    B65:
        if (w9 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B68:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B71;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B72;
        goto B74;

    B71:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B74;

    B72:
        if (x24 == 0) goto B84;
        _ = UnityEngine.Component.gameObject;

    B74:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B75:
        Core.VirtualLive.MCTimelineUtil.GetCharacterTrack<object>(/* … */);
        if (w8 == 0) goto B78;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B79;
        goto B82;

    B78:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B82;

    B79:
        if (x22 == 0) goto B84;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B84;
        CallIndirect(x9);
        UnresolvedCall();

    B82:
        return;

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        goto B87;
        goto B87;
        goto B87;

    B87:
        // cmp w1, #1
        if (ArmCondition.NE) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B40;
        UnresolvedCall();

    B90:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetCheerTrack()
    {
        // Generated implementations: 1, 164 bytes total.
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

    B2:
        if (x0 == 0) goto B29;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B27;
        if (x8 == 0) goto B26;
        // cmp w13, w12
        if (ArmCondition.LO) goto B26;
        // cmp x13, x10
        if (ArmCondition.NE) goto B26;
        // cmp x9, x10
        UnresolvedCall();
        goto B12;

    B23:

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B30;

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        goto B24;

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetEffectTrack()
    {
        // Generated implementations: 1, 164 bytes total.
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

    B2:
        if (x0 == 0) goto B28;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B25;
        // cmp w11, w10
        if (ArmCondition.LO) goto B25;
        // cmp x9, x8
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        UnresolvedCall();
        goto B12;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:

    B28:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetFadeTrack()
    {
        // Generated implementations: 1, 164 bytes total.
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

    B2:
        if (x0 == 0) goto B29;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B27;
        if (x8 == 0) goto B26;
        // cmp w13, w12
        if (ArmCondition.LO) goto B26;
        // cmp x13, x10
        if (ArmCondition.NE) goto B26;
        // cmp x9, x10
        UnresolvedCall();
        goto B12;

    B23:

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B30;

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        goto B24;

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetGlobalSpotLightTrack()
    {
        // Generated implementations: 1, 164 bytes total.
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

    B2:
        if (x0 == 0) goto B29;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (x20 == 0) goto B26;
        // cmp w11, w10
        if (ArmCondition.LO) goto B26;
        // cmp x11, x8
        if (ArmCondition.NE) goto B26;
        // cmp x9, x8
        UnresolvedCall();
        goto B12;

    B23:

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B30;

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        goto B24;

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetLightTrack()
    {
        // Generated implementations: 1, 164 bytes total.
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

    B2:
        if (x0 == 0) goto B31;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        // cmp w12, w11
        if (ArmCondition.HS) goto B22;

    B20:
        if (x0 != 0) goto B23;
        goto B28;

    B22:
        // cmp x10, x9
        if (x0 == 0) goto B28;

    B23:
        CallIndirect(x9);
        if (x20 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        goto B12;

    B25:

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B32;

    B27:
        return;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        goto B26;

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetOffset(float time)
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
        if (x0 == 0) goto B86;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B86;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B5:
        UnresolvedCall();

    B6:
        CallIndirect(x8);

    B7:
        if (x19 != 0) goto B83;

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;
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
        if (x19 == 0) goto B82;
        System.Object.GetType(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B84;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x0 != 0) goto B30;

    B26:
        UnresolvedCall();
        goto B85;

    B27:
        if (x20 == 0) goto B65;

    B28:

    B29:
        if (x19 == 0) goto B26;

    B30:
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
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if (x19 == 0) goto B63;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if (x0 == 0) goto B64;
        if (x8 == 0) goto B47;
        // cmp w12, w11
        if (ArmCondition.HS) goto B49;

    B47:
        if (w8 != 0) goto B51;
        goto B50;

    B49:
        // cmp x10, x9
        if (w8 != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        // fcmp d0, d8
        if (ArmCondition.HI) goto B27;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d0, d8
        if (ArmCondition.LT) goto B27;
        if (x20 == 0) goto B66;
        goto B28;

    B56:
        if (x20 == 0) goto B7;

    B57:
        if (x9 == 0) goto B5;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;
        goto B5;

    B62:
        goto B6;

    B63:
        UnresolvedCall();
        goto B85;

    B64:
        UnresolvedCall();
        goto B85;

    B65:
        UnresolvedCall();
        goto B85;

    B66:
        UnresolvedCall();
        goto B85;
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
        // cmp w20, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B57;
        goto B7;

    B79:

    B80:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B87;
        return;

    B82:
        UnresolvedCall();
        goto B85;

    B83:
        UnresolvedCall();
        goto B85;

    B84:
        UnresolvedCall();

    B85:

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        goto B101;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;

    B100:

    B101:
        // cmp w20, #1
        if (ArmCondition.NE) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        goto B80;

    B104:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetPenlightColorTrack()
    {
        // Generated implementations: 1, 164 bytes total.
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

    B2:
        if (x0 == 0) goto B29;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B27;
        if (x8 == 0) goto B26;
        // cmp w13, w12
        if (ArmCondition.LO) goto B26;
        // cmp x13, x10
        if (ArmCondition.NE) goto B26;
        // cmp x9, x10
        UnresolvedCall();
        goto B12;

    B23:

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B30;

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B28;

    B27:
        UnresolvedCall();

    B28:

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        goto B24;

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetStageObjectTrack()
    {
        // Generated implementations: 1, 164 bytes total.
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
        if (x0 == 0) goto B33;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        // cmp w12, w11
        if (ArmCondition.HS) goto B22;

    B20:
        if (x0 != 0) goto B23;
        goto B30;

    B22:
        // cmp x10, x9
        if (x0 == 0) goto B30;

    B23:
        CallIndirect(x9);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterGameCharacterMap(/* … */);
        UnresolvedCall();
        goto B12;

    B26:

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B34;

    B28:
        return;

    B29:
        UnresolvedCall();
        goto B32;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        goto B27;

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetTimelineAsset(TimelineAsset timelineAsset)
    {
        if (x0 == 0) goto B2;
        UnityEngine.Playables.PlayableDirector.set_playableAsset(/* … */);
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller, Transform parent)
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
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        VirtualLive.VirtualLivePerformerBundleBuildData.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B10;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Playables.PlayableDirector.set_playOnAwake);

    B10:
        UnresolvedCall();
    }

    public void SetupCharacter(int characterId)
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
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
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
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B20;
        Core.VirtualLive.PerformerModel.SetUp(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        Core.VirtualLive.MCTimelineUtil.SetMotion(/* … */);
        Core.VirtualLive.PerformerModel.ResetSpringBone(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public void SetupTracks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetFadeTrack(/* … */);
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetEffectTrack(/* … */);
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetAudienceTrack(/* … */);
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetPenlightColorTrack(/* … */);
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetCheerTrack(/* … */);
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetGlobalSpotLightTrack(/* … */);
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetLightTrack(/* … */);
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetFadeTrack(/* … */);
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetStageObjectTrack(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetCharacterTrack(/* … */);
        goto B4;

    B16:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SpawnCharacter(int character3dId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.VirtualLive.MasterOfCeremonyTimelineManager.GetSpawnCharacterIndex(/* … */);
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B14;
        goto B22;

    B13:
        CallIndirect(x8);
        if (x21 == 0) goto B22;

    B14:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        Core.VirtualLive.PerformerModel.SetCharacterParent(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x23 == 0) goto B22;
        // cmp w22, w8
        if (ArmCondition.HS) goto B23;
        if (x19 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w22, w8
        if (ArmCondition.HS) goto B23;
        UnresolvedCall();

    B21:
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Stop()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Playables.PlayableDirector.Stop);

    B2:
        UnresolvedCall();
    }

    public void StopAllVoices()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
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
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x19 == 0) goto B19;
        Core.VirtualLive.PerformerModel.IsPlayingVoice(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        Core.VirtualLive.PerformerModel.StopVoice(/* … */);
        goto B5;

    B17:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UnLoad()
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
        if (x0 == 0) goto B65;
        CallIndirect(x9);
        if (x0 == 0) goto B65;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B11;
        goto B65;

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B65;

    B11:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        // cmp x21, x8
        if (ArmCondition.GE) goto B32;
        if (x8 == 0) goto B65;
        // cmp x21, x9
        if (ArmCondition.HS) goto B66;
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B26;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B20:
        if (x8 == 0) goto B65;
        // cmp x21, x9
        if (ArmCondition.HS) goto B66;
        if (x0 == 0) goto B65;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Object.Destroy(/* … */);

    B26:
        if (x8 == 0) goto B65;
        // cmp x21, x9
        if (ArmCondition.HS) goto B66;
        if (x8 == 0) goto B65;
        // cmp x21, x9
        if (ArmCondition.HS) goto B66;
        UnresolvedCall();
        if (w8 != 0) goto B13;
        goto B12;

    B32:
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B35;

    B34:
        UnityEngine.Object.Destroy(/* … */);

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B35;
        if (x20 == 0) goto B67;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B34;
        UnresolvedCall();
        goto B34;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B48:
        if (x0 == 0) goto B65;
        CallIndirect(x9);
        if (x0 == 0) goto B65;
        if (x9 == 0) goto B54;

    B52:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B52;

    B54:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B57;
        goto B65;

    B56:
        CallIndirect(x8);
        if (x0 == 0) goto B65;

    B57:
        CallIndirect(x9);
        if (x0 == 0) goto B65;
        if (x9 == 0) goto B62;

    B60:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B60;

    B62:
        UnresolvedCall();
        goto B64;

    B63:

    B64:
        CallIndirect(x8);
        return;

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B48;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UnspawnCharacter(int character3dId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.VirtualLive.MasterOfCeremonyTimelineManager.GetSpawnCharacterIndex(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B11;
        goto B20;

    B10:
        CallIndirect(x8);
        if (x8 == 0) goto B20;

    B11:
        // cmp w20, w9
        if (ArmCondition.HS) goto B21;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Destroy(/* … */);
        if (x8 == 0) goto B20;
        // cmp w20, w9
        if (ArmCondition.HS) goto B21;
        if (x8 == 0) goto B20;
        // cmp w20, w9
        if (ArmCondition.HS) goto B21;
        TailCall(Unresolved);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public PlayState get_PlayState()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Playables.PlayableDirector.get_state);

    B2:
        UnresolvedCall();
    }

}
