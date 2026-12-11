// Sekai.Core.VirtualLive.MasterOfCeremonyManager
namespace Sekai.Core.VirtualLive;

class MasterOfCeremonyManager
{
    static MasterOfCeremonyManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MasterOfCeremonyManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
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
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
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
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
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

    public void Load()
    {
        return;
    }

    public void MotionCharacter(CharacterMotionEvent motionEvent, float offset = 0)
    {
        if (x1 == 0) goto B5;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        if (x8 == 0) goto B5;
        // cmp w0, w9
        if (ArmCondition.HS) goto B6;
        if (x20 == 0) goto B5;
        Core.VirtualLive.PerformerModel.ChangeMotion(/* … */);
        TailCall(Sekai.Core.VirtualLive.PerformerModel.ChangeFacial);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public void MoveCharacter(CharacterMoveEvent moveEvent, float offset = 0)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        if (x8 == 0) goto B14;
        // cmp w0, w9
        if (ArmCondition.HS) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Core.VirtualLive.PerformerModel.Rotation(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Core.VirtualLive.PerformerModel.ChangeMotion(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Core.VirtualLive.PerformerModel.Move(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void RotateCharacter(CharacterRotateEvent characterRotateEvent, float offset = 0)
    {
        // Generated implementations: 2, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B11;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        if (x8 == 0) goto B11;
        // cmp w0, w9
        if (ArmCondition.HS) goto B12;
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        Core.VirtualLive.PerformerModel.Rotation(/* … */);
        if (x0 == 0) goto B11;
        Core.VirtualLive.PerformerModel.SetLayerWeight(/* … */);
        if (x0 == 0) goto B11;
        Core.VirtualLive.PerformerModel.SetSpeed(/* … */);
        if (x0 == 0) goto B11;
        Core.VirtualLive.PerformerModel.ChangeFootMotion(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B6;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailCall(Sekai.VirtualLive.VirtualLivePerformerBundleBuildData.Initialize);

    B6:
        UnresolvedCall();
    }

    public void SpawnCharacter(CharacterSpawnEvent spawnEvent, List<string> motionKeyList, List<string> facialKeyList, List<string> footMotionKeyList, float offset = 0)
    {
        // Generated implementations: 1, 100 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B85;
        UnresolvedCall();
        if (x20 == 0) goto B85;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x19 == 0) goto B85;
        // cmp w26, w8
        if (ArmCondition.HS) goto B86;
        if (x0 == 0) goto B85;
        CallIndirect(x9);
        if (x0 == 0) goto B85;
        if (x9 == 0) goto B112;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B112:
        UnresolvedCall();
        goto B113;

    B13:

    B113:
        CallIndirect(x9);
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B114;
        UnresolvedCall();

    B114:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B85;
        Core.VirtualLive.PerformerModel.SetUp(/* … */);
        if (x19 == 0) goto B85;
        if (x27 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B87;

    B22:
        // cmp w26, w8
        if (ArmCondition.HS) goto B86;
        UnresolvedCall();
        if (x0 == 0) goto B85;
        Core.VirtualLive.PerformerModel.SetPosition(/* … */);
        if (x0 == 0) goto B85;
        Core.VirtualLive.PerformerModel.Rotation(/* … */);
        if (x19 == 0) goto B85;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B116;
        if ((w9 & (1UL << 0)) != 0) goto B115;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B115:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B81;
        Core.VirtualLive.PerformerModel.SetupMotion(/* … */);
        goto B27;

    B116:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        if (x0 == 0) goto B85;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B118;
        if ((w9 & (1UL << 0)) != 0) goto B117;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B44;

    B117:
        if ((w9 & (1UL << 0)) != 0) goto B44;

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B82;
        Core.VirtualLive.PerformerModel.SetupFacial(/* … */);
        goto B38;

    B118:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B47:
        if (x0 == 0) goto B85;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if ((w9 & (1UL << 0)) != 0) goto B119;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B119:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B127;
        Core.VirtualLive.PerformerModel.SetupFootMotion(/* … */);
        goto B49;

    B57:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B58:
        if (x0 == 0) goto B85;
        Core.VirtualLive.PerformerModel.ChangeMotion(/* … */);
        if (x0 == 0) goto B85;
        Core.VirtualLive.PerformerModel.ChangeFacial(/* … */);
        if (x0 == 0) goto B85;
        Core.VirtualLive.PerformerModel.ResetSpringBone(/* … */);
        if (x0 == 0) goto B85;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B122;
        UnresolvedCall();

    B122:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x0 == 0) goto B85;
        CallIndirect(x9);
        if (x0 == 0) goto B85;
        if (x9 == 0) goto B124;

    B68:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B71;
        if (ArmCondition.NE) goto B68;

    B124:
        UnresolvedCall();
        goto B125;

    B71:

    B125:
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B76;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B76;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B85;
        Core.VirtualLive.PerformerModel.PlayAlphaTween(/* … */);
        goto B80;

    B76:
        if (x22 == 0) goto B85;
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (x0 == 0) goto B85;
        Core.VirtualLive.LockOnModule.CheckAndSwapTargetIfSameCharacter(/* … */);

    B80:
        return;

    B81:
        UnresolvedCall();
        goto B84;

    B82:
        UnresolvedCall();
        goto B84;

    B127:
        UnresolvedCall();

    B84:

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        UnresolvedCall();
        goto B129;
        goto B128;
        goto B133;
        goto B133;
        goto B137;
        goto B137;
        goto B128;
        goto B133;
        goto B137;

    B128:

    B129:
        // cmp w1, #1
        if (ArmCondition.NE) goto B132;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B58;
        UnresolvedCall();

    B132:
        UnresolvedCall();
        goto B108;

    B133:
        // cmp w1, #1
        if (ArmCondition.NE) goto B136;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x24 == 0) goto B47;
        UnresolvedCall();

    B136:
        UnresolvedCall();
        goto B108;

    B137:
        // cmp w1, #1
        if (ArmCondition.NE) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 == 0) goto B36;
        UnresolvedCall();

    B98:
        UnresolvedCall();

    B108:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SpawnEffect(EffectMCEvent effectMcEvent, float offset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B15;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B15:
        UnresolvedCall();
        goto B16;

    B10:

    B16:
        TailJumpIndirect(x3);

    B12:
        UnresolvedCall();
    }

    public void SpawnStageObject(StageObjectSpawnEvent spawnEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B31;
        CallIndirect(x9);
        if (x19 == 0) goto B31;
        if (x0 == 0) goto B31;
        if (x9 == 0) goto B34;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B7;

    B34:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B12;
        goto B31;

    B35:
        CallIndirect(x9);
        if (x0 == 0) goto B31;

    B12:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B31;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (x0 == 0) goto B31;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetCharacter3D(/* … */);
        if (x0 == 0) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x19 == 0) goto B47;
        if (x0 != 0) goto B48;
        goto B31;

    B43:
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.Transform.set_localScale);

    B47:
        if (x0 == 0) goto B31;

    B48:
        TailCall(UnityEngine.Transform.set_localScale);

    B31:
        UnresolvedCall();
    }

    public void StartLookAtByAngle(StartLookAtByAngleEvent eventData, float offset = 0)
    {
        if (x1 == 0) goto B6;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        if (x8 == 0) goto B6;
        // cmp w0, w9
        if (ArmCondition.HS) goto B7;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Core.VirtualLive.PerformerLookAt.StartLookAtByAngle);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public void StartLookAtByChara(StartLookAtByCharaEvent eventData, float offset = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B26;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        if (x8 == 0) goto B26;
        // cmp w0, w9
        if (ArmCondition.HS) goto B27;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        if (x8 == 0) goto B26;
        // cmp w0, w9
        if (ArmCondition.HS) goto B27;
        if (x20 == 0) goto B26;
        if (w9 == 0) goto B31;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B14;

    B30:
        if (x21 == 0) goto B26;
        if (x0 == 0) goto B26;
        TailCall(Sekai.Core.VirtualLive.PerformerLookAt.StartLookAtByPerformer);

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B30;

    B14:
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        TailCall(CP.LogUtility.LogError);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public void StartLookAtByPlayer(StartLookAtByPlayerEvent eventData, float offset = 0)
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

    B2:
        if (x19 == 0) goto B51;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        if (x9 == 0) goto B51;
        // cmp w0, w8
        if (ArmCondition.HS) goto B52;
        if (x8 == 0) goto B51;
        CallIndirect(x10);
        if (x0 == 0) goto B51;
        if (x9 == 0) goto B54;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B9;

    B54:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B56;
        goto B51;

    B55:
        CallIndirect(x9);
        if (x0 == 0) goto B51;

    B56:
        if (x9 == 0) goto B57;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B16;

    B57:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B21;
        goto B51;

    B58:
        CallIndirect(x9);
        if (x0 == 0) goto B51;

    B21:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x21 != 0) goto B27;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B27:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B34;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;

    B29:
        if (w8 == 0) goto B37;

    B30:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B38;

    B31:
        if (x23 == 0) goto B51;
        UnresolvedCall();
        CallConstructor<System.WeakReference<object>>(/* … */);
        if (x21 == 0) goto B51;
        Core.VirtualLive.PerformerLookAt.StartLookAtByGameObject(/* … */);
        goto B46;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B35:
        if (x21 == 0) goto B51;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B30;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B31;

    B38:
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B40:
        if (w8 == 0) goto B49;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        CP.LogUtility.LogError(/* … */);

    B46:
        return;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
    }

    public void StartLookAtByPos(StartLookAtByPosEvent eventData, float offset = 0)
    {
        if (x1 == 0) goto B6;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        if (x8 == 0) goto B6;
        // cmp w0, w9
        if (ArmCondition.HS) goto B7;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Core.VirtualLive.PerformerLookAt.StartLookAt);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public void StopAllVoices()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B6;

    B5:
        // cmp x21, x8
        if (ArmCondition.GE) goto B13;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        if (x19 == 0) goto B14;
        Core.VirtualLive.PerformerModel.IsPlayingVoice(/* … */);
        if (w0 == 0) goto B5;
        Core.VirtualLive.PerformerModel.StopVoice(/* … */);
        goto B5;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void StopLookAt(StopLookAtEvent eventData, float offset = 0)
    {
        if (x1 == 0) goto B6;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        if (x8 == 0) goto B6;
        // cmp w0, w9
        if (ArmCondition.HS) goto B7;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Core.VirtualLive.PerformerLookAt.EndLookAt);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public void TalkCharacter(CharacterTalkEvent characterTalkEvent, float offset = 0)
    {
        if (x1 == 0) goto B5;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        if (x8 == 0) goto B5;
        // cmp w0, w9
        if (ArmCondition.HS) goto B6;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.VirtualLive.PerformerModel.PlayVoice);

    B5:
        UnresolvedCall();

    B6:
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
        if (x0 == 0) goto B64;
        CallIndirect(x9);
        if (x0 == 0) goto B64;
        if (x9 == 0) goto B76;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B76:
        UnresolvedCall();
        goto B77;

    B9:

    B77:
        CallIndirect(x9);
        if (w8 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        // cmp x21, x8
        if (ArmCondition.GE) goto B31;
        if (x8 == 0) goto B64;
        // cmp x21, x9
        if (ArmCondition.HS) goto B65;
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;
        goto B25;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B19:
        if (x8 == 0) goto B64;
        // cmp x21, x9
        if (ArmCondition.HS) goto B65;
        if (x0 == 0) goto B64;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnityEngine.Object.Destroy(/* … */);

    B25:
        if (x8 == 0) goto B64;
        // cmp x21, x9
        if (ArmCondition.HS) goto B65;
        if (x8 == 0) goto B64;
        // cmp x21, x9
        if (ArmCondition.HS) goto B65;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        goto B11;

    B31:
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B34;

    B33:
        UnityEngine.Object.Destroy(/* … */);

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x20 == 0) goto B66;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B33;
        UnresolvedCall();
        goto B33;

    B46:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B93:
        if (x20 == 0) goto B64;
        UnresolvedCall();
        if (w0 == 0) goto B97;
        // cmp w2, #1
        if (ArmCondition.LT) goto B47;
        System.Array.Clear(/* … */);
        goto B47;

    B97:

    B47:
        if (x0 == 0) goto B64;
        CallIndirect(x9);
        if (x0 == 0) goto B64;
        if (x9 == 0) goto B83;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B84;
        if (ArmCondition.NE) goto B51;

    B83:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B56;
        goto B64;

    B84:
        CallIndirect(x9);
        if (x0 == 0) goto B64;

    B56:
        CallIndirect(x9);
        if (x0 == 0) goto B64;
        if (x9 == 0) goto B86;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B86:
        UnresolvedCall();
        goto B87;

    B62:

    B87:
        CallIndirect(x9);
        return;

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        goto B88;
        goto B88;
        goto B88;
        goto B88;
        goto B88;

    B88:
        // cmp w1, #1
        if (ArmCondition.NE) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B93;
        UnresolvedCall();

    B91:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UnspawnCharacter(CharacterUnspawnEvent unspawnEvent, float offset = 0)
    {
        // Generated implementations: 2, 632 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        if (x8 == 0) goto B19;
        // cmp w0, w9
        if (ArmCondition.HS) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        // cmp w9, w10
        if (ArmCondition.HS) goto B20;
        if (x8 == 0) goto B19;
        // cmp w9, w10
        if (ArmCondition.HS) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        Core.VirtualLive.PerformerModel.OnUnspawn(/* … */);
        if (x8 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B18;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B19;
        TailCall(Sekai.Core.VirtualLive.PerformerModel.PlayAlphaTween);

    B18:
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.<>c__DisplayClass12_0.<UnspawnCharacter>g__Unspawn|0);

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    public void UpdateCharacterLight(LightEvent lightEvent, float offset = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        Core.VirtualLive.MasterOfCeremonyManager.GetSpawnCharacterIndex(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        if (x9 == 0) goto B22;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B22:
        UnresolvedCall();
        goto B23;

    B10:

    B23:
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        if (x9 == 0) goto B25;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B25:
        UnresolvedCall();
        goto B26;

    B18:

    B26:
        TailJumpIndirect(x3);

    B20:
        UnresolvedCall();
    }

    public void UpdateGlobalSpotlight(GlobalSpotlightEvent globalSpotlightEvent, float offset = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        if (x9 == 0) goto B23;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B7;

    B23:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B12;
        goto B21;

    B24:
        CallIndirect(x9);
        if (x0 == 0) goto B21;

    B12:
        if (x20 == 0) goto B21;
        if (x19 == 0) goto B21;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        return;

    B21:
        UnresolvedCall();
    }

    public void UpdateStageLight(LightEvent lightEvent, float offset = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x19 == 0) goto B12;
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B15;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B15:
        UnresolvedCall();
        goto B16;

    B10:

    B16:
        TailJumpIndirect(x2);

    B12:
        UnresolvedCall();
    }

}
