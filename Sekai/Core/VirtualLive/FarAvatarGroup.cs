// Sekai.Core.VirtualLive.FarAvatarGroup
namespace Sekai.Core.VirtualLive;

class FarAvatarGroup
{
    public FarAvatarGroup()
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
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ChangeMotion(MasterAvatarMotion motion, float fadeTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        Core.VirtualLive.FarBaseAvatar.ChangeMotion(/* … */);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public void ChangePenlightColor(PenlightColorData colorData, float start, float end, float offset)
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnityEngine.Random.InitState(/* … */);
        if (x8 == 0) goto B12;
        goto B6;

    B5:
        if (x8 == 0) goto B12;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B11;
        _ = UnityEngine.Random.value;
        // fcmp s0, s10
        if (ArmCondition.HI) goto B5;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnityEngine.Random.Range(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        goto B5;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void ChangePenlightRandomColor(UnitType unitType, float start, float end, float offset)
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnityEngine.Random.InitState(/* … */);
        if (x8 == 0) goto B12;
        goto B6;

    B5:
        if (x8 == 0) goto B12;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B11;
        _ = UnityEngine.Random.value;
        // fcmp s0, s10
        if (ArmCondition.HI) goto B5;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnityEngine.Random.Range(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        goto B5;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void CreateClone()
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

    B3:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B17;
        Core.VirtualLive.FarAvatarGroup.CloneAvatar.Setup(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        if (x22 == 0) goto B17;
        UnityEngine.MeshFilter.set_sharedMesh(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        if (x22 == 0) goto B17;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UnresolvedCall();
        // cmp w27, #0xbb8
        if (ArmCondition.NE) goto B3;
        return;

    B17:
        UnresolvedCall();
    }

    private void CreateOriginal()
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

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        if (w8 == 0) goto B22;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();

    B8:
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, w9
        if (ArmCondition.HS) goto B22;
        if (x23 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        Utility.AvatarUtility.CreateRenderAvatar(/* … */);
        Core.VirtualLive.FarBaseAvatar.SetupMesh(/* … */);
        Core.VirtualLive.FarBaseAvatar.SetupAnimation(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x25 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x23 == 0) goto B21;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.rotation;
        if (x25 == 0) goto B21;
        UnityEngine.Transform.SetPositionAndRotation(/* … */);
        _ = UnityEngine.Component.transform;
        if (x24 == 0) goto B21;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        // cmp w25, #7
        if (ArmCondition.LT) goto B8;
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void EndAdjustRhythm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        goto B4;

    B11:
        if (w8 == 0) goto B16;

    B12:
        Core.VirtualLive.FarBaseAvatar.ChangeMotion(/* … */);
        if (x0 == 0) goto B7;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        goto B11;

    B16:
        UnresolvedCall();
        goto B12;

    B17:
        return;

    B7:
        UnresolvedCall();
    }

    public void FinishJumpMode()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    public GameObject GetAvatar(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        // cmp w8, w1
        if (ArmCondition.LE) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private GameObject GetRandomActiveAvatar()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w1, #1
        if (ArmCondition.LT) goto B6;
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private float GetRandomJumpPower(float power, float randomness)
    {
        UnityEngine.Random.Range(/* … */);
        return Result();
    }

    public void InitializeFarAvatars()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:

    B3:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.transform;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        if (x21 == 0) goto B20;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #0xbb8
        if (ArmCondition.NE) goto B3;
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);

    B18:
        return;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void Jump(float power, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        // cmp w8, w1
        if (ArmCondition.LE) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        goto B5;

    B4:
        if (x8 == 0) goto B11;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B10;
        _ = UnityEngine.Time.frameCount;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.SkinnedMeshRenderer.BakeMesh(/* … */);
        goto B4;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void PlayAction(string userName, string userId, ActionParam action)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.VirtualLive.FarAvatarGroup.GetRandomActiveAvatar(/* … */);
        // cmp w8, #5
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B6:
        if (x21 == 0) goto B46;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B46;
        CallIndirect(x9);
        if (x0 == 0) goto B46;
        if (x9 == 0) goto B49;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B14;

    B49:
        UnresolvedCall();
        goto B52;

    B17:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B46;
        _ = ApplicationLocalSettings.VirtualLiveOtherRoomItem;
        if (w0 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        MasterDataManager.GetMasterVirtualItem(/* … */);
        if (x21 == 0) goto B46;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B46;
        CallIndirect(x9);
        if (x0 == 0) goto B46;
        CallIndirect(x9);
        if (x0 == 0) goto B46;
        if (x9 == 0) goto B51;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B27;

    B51:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B35;
        goto B46;

    B31:
        return;

    B32:

    B52:
        TailJumpIndirect(x5);

    B53:
        CallIndirect(x9);
        if (x0 == 0) goto B46;

    B35:
        if (x21 == 0) goto B46;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B43;
        goto B46;

    B42:
        CallIndirect(x8);
        if (x0 == 0) goto B46;

    B43:
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.UseItem);

    B46:
        UnresolvedCall();
    }

    public Transform Relayout(Vector3 position, Vector3 centerPosition, int index)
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
        if (x0 == 0) goto B51;
        // cmp w8, w19
        if (ArmCondition.LE) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B51;
        if (x21 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B51;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B51;
        UnityEngine.Transform.LookAt(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.eulerAngles;
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Transform.set_eulerAngles(/* … */);
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B51;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        if (x22 == 0) goto B51;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();

    B67:
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if (x0 == 0) goto B51;
        CallIndirect(x9);
        if (x0 == 0) goto B51;
        if (x9 == 0) goto B69;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B25;

    B69:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B31;
        goto B51;

    B29:
        goto B74;

    B70:
        CallIndirect(x9);
        if (x0 == 0) goto B51;

    B31:
        if (x22 == 0) goto B51;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B53;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Transform.position;
        if (x22 == 0) goto B51;
        Core.VirtualLive.VirtualLiveStageSettings.CheckAvatarPositionIsActive(/* … */);
        if (w0 == 0) goto B53;
        if (x0 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B51;
        UnresolvedCall();

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B59;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B62;
        goto B63;

    B59:
        if (x22 == 0) goto B51;
        goto B45;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B63;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();

    B45:
        if (x0 == 0) goto B51;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        UnityEngine.Renderer.set_enabled(/* … */);
        _ = UnityEngine.GameObject.transform;

    B74:
        return Result();

    B51:
        UnresolvedCall();
    }

    public void ResetPenlightVisibleOverride()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        if (x0 == 0) goto B39;
        CallIndirect(x9);
        if (x0 == 0) goto B39;
        if (x9 == 0) goto B50;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B7;

    B50:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B12;
        goto B39;

    B51:
        CallIndirect(x9);
        if (x0 == 0) goto B39;

    B12:
        if (x20 == 0) goto B39;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B20;
        goto B39;

    B19:
        CallIndirect(x8);
        if (x0 == 0) goto B39;

    B20:
        if (x0 == 0) goto B39;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B53;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B53;

    B27:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B35;
        if (x0 == 0) goto B36;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if (x0 == 0) goto B37;
        UnityEngine.Renderer.set_enabled(/* … */);
        goto B22;

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
        return;

    B35:
        UnresolvedCall();
        goto B38;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B34;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetPenlightVisible(bool visible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B17;
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if (x0 == 0) goto B19;
        UnityEngine.Renderer.set_enabled(/* … */);
        goto B4;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B20;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Core.VirtualLive.FarAvatarGroup.CreateOriginal(/* … */);
        Core.VirtualLive.FarAvatarGroup.CreateClone(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        TailCall(Sekai.Core.VirtualLive.AutoOtherRoomAction.Setup);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void StartAdjustRhythm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B7;
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public void StartJumpMode(float powerMin, float powerMax, float gravity, float cpuRandomTimeMin, float cpuRandomTimeMax, float autoJumpRandomness)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B14;
        UnityEngine.Random.Range(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B13;
        // cmp w8, w20
        if (ArmCondition.LE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Random.Range(/* … */);
        if (x25 == 0) goto B13;
        if (x8 != 0) goto B4;

    B13:
        UnresolvedCall();

    B14:
        return;
    }

    private void Update()
    {
        Core.VirtualLive.FarAvatarGroup.UpdateJump(/* … */);
        if (x19 == 0) goto B2;
        Core.VirtualLive.AutoOtherRoomAction.PlayStamp(/* … */);
        TailCall(Sekai.Core.VirtualLive.AutoOtherRoomAction.PlayItem);

    B2:
        return;
    }

    private void UpdateJump()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B33;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B34;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B33;
        _ = UnityEngine.Time.deltaTime;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B18;
        UnityEngine.Random.Range(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B33;
        // cmp w8, w20
        if (ArmCondition.LE) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;

    B16:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Random.Range(/* … */);
        if (x25 == 0) goto B33;

    B18:
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B33;
        _ = UnityEngine.Time.deltaTime;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s10, s0
        if (ArmCondition.HI) goto B29;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;

    B29:
        // fcmp s10, s0
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 != 0) goto B4;

    B33:
        UnresolvedCall();

    B34:
        return;
    }

    public void UpdateRhythm(MusicScoreInfo info, AvatarBehaviour.EventData timelineEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w22, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        Core.VirtualLive.FarBaseAvatar.UpdateRhythm(/* … */);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public void UpdateRhythm(MusicScoreInfo info, AvatarEvent performanceEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w22, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        Core.VirtualLive.FarBaseAvatar.UpdateRhythm(/* … */);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public AutoOtherRoomAction get_AutoAction()
    {
        return Result();
    }

    private float get_JumpCpuRandomTime()
    {
        TailCall(UnityEngine.Random.Range);
    }

    private void set_AutoAction(AutoOtherRoomAction value)
    {
        TailCall(Unresolved);
    }

}
