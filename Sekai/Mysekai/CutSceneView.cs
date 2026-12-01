// Sekai.Mysekai.CutSceneView
namespace Sekai.Mysekai;

class CutSceneView
{
    public CutSceneView()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BindAnimator(Animator animator, int characterUnitId)
    {
        // Generated implementations: 2, 436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B49;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B49;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B49;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B49;
        if (x9 == 0) goto B64;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B11;

    B64:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B16;
        goto B35;

    B66:
        CallIndirect(x9);
        if (x0 == 0) goto B35;

    B16:

    B17:
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x21 == 0) goto B47;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x9);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B46;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x21 != 0) goto B17;

    B35:
        UnresolvedCall();
        goto B48;

    B36:
        if (x20 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x19 != 0) goto B50;

    B45:
        return;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B37;
        goto B44;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindCameraObject(Camera camera)
    {
        // Generated implementations: 1, 296 bytes total.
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
        if (x21 == 0) goto B23;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B9:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (w8 == 0) goto B19;
        if (x22 == 0) goto B20;

    B13:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;

    B71:
        if (x9 == 0) goto B72;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B16;

    B72:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B26;
        goto B45;

    B19:
        UnresolvedCall();
        if (x22 != 0) goto B13;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B71;

    B23:
        UnresolvedCall();

    B74:
        CallIndirect(x9);
        if (x0 == 0) goto B45;

    B26:

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x21 == 0) goto B57;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x9);
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B56;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x21 != 0) goto B27;

    B45:
        UnresolvedCall();
        goto B58;

    B46:
        if (x20 == 0) goto B54;

    B47:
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

    B54:
        if (x19 != 0) goto B59;
        return;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B59:
        UnresolvedCall();
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B47;
        goto B54;

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindCharacter<T>(NPCAvatarView view, int characterUnitId)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<Mysekai.CutSceneView.<>c__DisplayClass34_0<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B52;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B52;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B48;
        if (x0 == 0) goto B52;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B52;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B52;
        if (x9 == 0) goto B66;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B14;

    B66:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B19;
        goto B38;

    B68:
        CallIndirect(x9);
        if (x0 == 0) goto B38;

    B19:

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x21 == 0) goto B50;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x9);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B49;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x21 != 0) goto B20;

    B38:
        UnresolvedCall();
        goto B51;

    B39:
        if (x20 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x19 != 0) goto B53;

    B48:
        return;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;
        goto B69;

    B69:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B40;
        goto B47;

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindCinemaChineBrain(GameObject instanceFieldCamera)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (w8 == 0) goto B7;
        if (x22 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x19 == 0) goto B16;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void BindComponent(PlayableDirector playableDirector)
    {
        TailCall(Unresolved);
    }

    public void BindDoorAnimator(GameObject doorObject)
    {
        // Generated implementations: 1, 296 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B52;

    B4:
        UnresolvedCall();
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

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;

    B6:
        if (x0 == 0) goto B56;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if (w8 == 0) goto B11;
        if (x22 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B70;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B18;

    B70:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B23;
        goto B42;

    B72:
        CallIndirect(x9);
        if (x0 == 0) goto B42;

    B23:

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x21 == 0) goto B54;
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
        CallIndirect(x9);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B53;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x21 != 0) goto B24;

    B42:
        UnresolvedCall();
        goto B55;

    B43:
        if (x20 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x19 != 0) goto B57;

    B52:
        return;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B44;
        goto B51;

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindGameObject(NPCAvatarView npcAvatarView, int npcCharacterUnitId)
    {
        // Generated implementations: 1, 300 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B48;
        if (x0 == 0) goto B48;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B48;
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B48;
        if (x9 == 0) goto B64;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B8;

    B64:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B13;
        goto B33;

    B66:
        CallIndirect(x9);
        if (x0 == 0) goto B33;

    B13:

    B14:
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
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x21 == 0) goto B46;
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
        CallIndirect(x9);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x19 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B45;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x21 != 0) goto B14;

    B33:
        UnresolvedCall();
        goto B47;

    B34:
        if (x20 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x19 != 0) goto B49;
        return;

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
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
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B35;
        goto B42;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindGateAnimator(Animator gate)
    {
        // Generated implementations: 1, 296 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B52;

    B4:
        UnresolvedCall();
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

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;

    B6:
        if (x0 == 0) goto B56;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B56;
        CallIndirect(x9);
        if (w8 == 0) goto B11;
        if (x22 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x22 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B56;
        if (x9 == 0) goto B70;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B18;

    B70:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B23;
        goto B42;

    B72:
        CallIndirect(x9);
        if (x0 == 0) goto B42;

    B23:

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x21 == 0) goto B54;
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
        CallIndirect(x9);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B53;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x21 != 0) goto B24;

    B42:
        UnresolvedCall();
        goto B55;

    B43:
        if (x20 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x19 != 0) goto B57;

    B52:
        return;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;
        goto B73;

    B73:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B44;
        goto B51;

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindIK(NPCAvatarView npcAvatarView)
    {
        // Generated implementations: 4, 648 bytes total.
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

    B2:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B25;
        // cmp w10, w9
        if (ArmCondition.LO) goto B69;
        // cmp x8, x1
        if (ArmCondition.NE) goto B69;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B9;
        if (x22 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x22 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        if (x22 == 0) goto B22;

    B15:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;

    B89:
        if (x9 == 0) goto B90;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B92;
        if (ArmCondition.NE) goto B18;

    B90:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B28;
        goto B62;

    B21:
        UnresolvedCall();
        if (x22 != 0) goto B15;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B89;

    B25:
        UnresolvedCall();

    B92:
        CallIndirect(x9);
        if (x0 == 0) goto B62;

    B28:
        goto B30;

    B29:
        if (x21 == 0) goto B62;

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
        if ((w0 & (1UL << 0)) == 0) goto B52;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B64;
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
        if (x21 == 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B29;
        if (x0 == 0) goto B65;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        Mysekai.CutSceneView.GetCharacterUnitId(/* … */);
        if (x8 == 0) goto B66;
        // cmp w8, w0
        if (ArmCondition.NE) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x22 == 0) goto B67;
        UnityEngine.Playables.PlayableDirector.SetReferenceValue(/* … */);
        goto B29;

    B52:
        if (x20 == 0) goto B60;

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

    B60:
        if (x19 != 0) goto B70;
        return;

    B62:
        UnresolvedCall();
        goto B68;

    B63:
        UnresolvedCall();
        goto B68;

    B64:
        UnresolvedCall();
        goto B68;

    B65:
        UnresolvedCall();
        goto B68;

    B66:
        UnresolvedCall();
        goto B68;

    B67:
        UnresolvedCall();

    B68:

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;

    B93:
        // cmp w1, #1
        if (ArmCondition.NE) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B53;
        goto B60;

    B95:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindPlayerAnimator(Animator animator)
    {
        // Generated implementations: 1, 296 bytes total.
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
        if (x0 == 0) goto B16;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (w8 == 0) goto B12;
        if (x22 == 0) goto B13;

    B6:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;

    B64:
        if (x9 == 0) goto B65;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B9;

    B65:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B19;
        goto B38;

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B64;

    B16:
        UnresolvedCall();

    B67:
        CallIndirect(x9);
        if (x0 == 0) goto B38;

    B19:

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x21 == 0) goto B50;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x9);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B49;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x21 != 0) goto B20;

    B38:
        UnresolvedCall();
        goto B51;

    B39:
        if (x20 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x19 != 0) goto B52;
        return;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B40;
        goto B47;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindPlayerEmoticon(ITimelinePlayerView playerAvatarView)
    {
        // Generated implementations: 1, 200 bytes total.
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
        if (x0 == 0) goto B16;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (w8 == 0) goto B12;
        if (x22 == 0) goto B13;

    B6:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;

    B73:
        if (x9 == 0) goto B74;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B9;

    B74:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B19;
        goto B45;

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B73;

    B16:
        UnresolvedCall();

    B76:
        CallIndirect(x9);
        if (x0 == 0) goto B45;

    B19:

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x21 == 0) goto B57;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x9);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x19 == 0) goto B56;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if (x21 == 0) goto B58;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x21 != 0) goto B20;

    B45:
        UnresolvedCall();
        goto B59;

    B46:
        if (x20 == 0) goto B54;

    B47:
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

    B54:
        if (x19 != 0) goto B60;
        return;

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B47;
        goto B54;

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindPlayerGameObject<T>(GameObject view)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B68;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B68;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B8:
        if (x23 != 0) goto B22;
        goto B13;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B12:
        UnresolvedCall();
        if (x23 != 0) goto B22;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B61;
        if (w8 == 0) goto B62;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B68;
        if (x9 == 0) goto B83;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B85;
        if (ArmCondition.NE) goto B25;

    B83:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B30;
        goto B50;

    B85:
        CallIndirect(x9);
        if (x0 == 0) goto B50;

    B30:

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (x21 == 0) goto B66;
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
        CallIndirect(x9);
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x19 == 0) goto B64;
        _ = UnityEngine.GameObject.gameObject;
        if (x21 == 0) goto B65;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x21 != 0) goto B31;

    B50:
        UnresolvedCall();
        goto B67;

    B51:
        if (x20 == 0) goto B59;

    B52:
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);

    B59:
        if (x19 != 0) goto B69;
        return;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B64:
        UnresolvedCall();
        goto B67;

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;

    B86:
        // cmp w1, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B52;
        goto B59;

    B88:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindPlayerView<T>(PlayerAvatarView view)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 == 0) goto B66;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B66;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B8:
        if (x23 != 0) goto B22;
        goto B13;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B12:
        UnresolvedCall();
        if (x23 != 0) goto B22;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B60;
        if (w8 == 0) goto B61;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B66;
        if (x9 == 0) goto B80;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B82;
        if (ArmCondition.NE) goto B25;

    B80:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B30;
        goto B49;

    B82:
        CallIndirect(x9);
        if (x0 == 0) goto B49;

    B30:

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x21 == 0) goto B64;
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
        CallIndirect(x9);
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x21 == 0) goto B63;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x21 != 0) goto B31;

    B49:
        UnresolvedCall();
        goto B65;

    B50:
        if (x20 == 0) goto B58;

    B51:
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);

    B58:
        if (x19 != 0) goto B67;
        return;

    B60:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B61:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B63:
        UnresolvedCall();
        goto B65;

    B64:
        UnresolvedCall();

    B65:

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B51;
        goto B58;

    B85:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindScreenLayer(IScreenLayerMysekaiCutScene screenLayerMysekaiCutScene)
    {
        // Generated implementations: 1, 200 bytes total.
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
        if (x0 == 0) goto B16;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (w8 == 0) goto B12;
        if (x22 == 0) goto B13;

    B6:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B16;

    B73:
        if (x9 == 0) goto B74;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B9;

    B74:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B19;
        goto B45;

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B73;

    B16:
        UnresolvedCall();

    B76:
        CallIndirect(x9);
        if (x0 == 0) goto B45;

    B19:

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x21 == 0) goto B57;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x9);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = UnityEngine.Playables.PlayableBinding.sourceObject;
        if (x19 == 0) goto B56;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if (x21 == 0) goto B58;
        UnityEngine.Playables.PlayableDirector.SetGenericBinding(/* … */);
        if (x21 != 0) goto B20;

    B45:
        UnresolvedCall();
        goto B59;

    B46:
        if (x20 == 0) goto B54;

    B47:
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

    B54:
        if (x19 != 0) goto B60;
        return;

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B47;
        goto B54;

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void BindShaderToEffect()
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

    B2:
        if (x0 == 0) goto B61;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B61;
        // cmp w10, w9
        if (ArmCondition.LO) goto B62;
        // cmp x8, x1
        if (ArmCondition.NE) goto B62;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B54;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;

    B16:
        if (x20 == 0) goto B61;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B61;
        if (x9 == 0) goto B75;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B75:
        UnresolvedCall();
        goto B76;

    B23:

    B76:
        CallIndirect(x9);

    B25:
        if (x20 == 0) goto B56;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x20 == 0) goto B58;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if (x0 == 0) goto B59;
        if (x0 == 0) goto B57;
        // cmp w10, w9
        if (ArmCondition.LO) goto B55;
        // cmp x8, x1
        if (ArmCondition.NE) goto B55;
        UnityEngine.ExposedReference<object>.Resolve(/* … */);
        goto B25;

    B45:
        if (x20 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x19 != 0) goto B63;

    B54:
        return;

    B55:
        UnresolvedCall();
        goto B60;

    B56:
        UnresolvedCall();
        goto B60;

    B57:
        UnresolvedCall();
        goto B60;

    B58:
        UnresolvedCall();
        goto B60;

    B59:
        UnresolvedCall();

    B60:

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B46;
        goto B53;

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CanExitFixtureTimeline()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        return Result();

    B2:
        UnresolvedCall();
    }

    public List<string> CollectBgmBundle()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B116;
        _ = UnityEngine.Playables.PlayableDirector.playableAsset;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.HS) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B7:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B12:
        // cmp x9, x8
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B14:
        if (x20 == 0) goto B116;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (x0 == 0) goto B116;
        if (x9 == 0) goto B144;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B146;
        if (ArmCondition.NE) goto B18;

    B144:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B30;
        goto B110;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B22:
        if (w8 == 0) goto B10;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        goto B140;

    B146:
        CallIndirect(x9);
        if (x0 == 0) goto B110;

    B30:
        goto B32;

    B31:
        if (x20 == 0) goto B110;

    B32:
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
        if ((w0 & (1UL << 0)) == 0) goto B131;
        if (x20 == 0) goto B111;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if (x0 == 0) goto B112;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B113;
        if (x9 == 0) goto B148;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B148:
        UnresolvedCall();
        goto B149;

    B53:

    B149:
        CallIndirect(x9);
        if (x0 != 0) goto B57;

    B55:
        UnresolvedCall();
        goto B115;

    B56:
        if (x20 == 0) goto B55;

    B57:
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        goto B63;

    B62:

    B63:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B82;
        if (x20 == 0) goto B95;
        if (x9 == 0) goto B69;

    B67:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B67;

    B69:
        UnresolvedCall();
        goto B71;

    B70:

    B71:
        CallIndirect(x8);
        if (x0 == 0) goto B94;
        if (x8 == 0) goto B74;
        // cmp w12, w11
        if (ArmCondition.HS) goto B76;

    B74:
        if (w8 != 0) goto B78;
        goto B77;

    B76:
        // cmp x10, x9
        if (w8 != 0) goto B78;

    B77:
        UnresolvedCall();

    B78:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B56;
        if (x20 == 0) goto B96;
        if (x19 == 0) goto B97;
        UnresolvedCall();
        goto B56;

    B82:
        if (x21 == 0) goto B90;

    B83:
        if (x9 == 0) goto B87;

    B85:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B88;
        if (ArmCondition.NE) goto B85;

    B87:
        UnresolvedCall();
        goto B89;

    B88:

    B89:
        CallIndirect(x8);

    B90:
        if (x20 != 0) goto B114;
        // cmp w25, #3
        if (ArmCondition.EQ) goto B31;
        if (w25 == 0) goto B31;
        goto B131;

    B94:
        UnresolvedCall();
        goto B115;

    B95:
        UnresolvedCall();
        goto B115;

    B96:
        UnresolvedCall();
        goto B115;

    B97:
        UnresolvedCall();
        goto B115;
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
        if (ArmCondition.NE) goto B117;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B83;
        goto B90;

    B110:
        UnresolvedCall();
        goto B115;

    B111:
        UnresolvedCall();
        goto B115;

    B112:
        UnresolvedCall();
        goto B115;

    B113:
        UnresolvedCall();
        goto B115;

    B114:
        UnresolvedCall();

    B115:

    B116:
        UnresolvedCall();

    B117:
        UnresolvedCall();

    B118:
        goto B129;
        goto B125;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;

    B125:
        goto B118;
        goto B128;
        goto B128;

    B128:

    B129:
        // cmp w20, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();

    B131:
        if (x20 == 0) goto B139;
        if (x9 == 0) goto B136;

    B134:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B137;
        if (ArmCondition.NE) goto B134;

    B136:
        UnresolvedCall();
        goto B138;

    B137:

    B138:
        CallIndirect(x8);

    B139:
        if (x0 != 0) goto B141;

    B140:
        return Result();

    B141:
        UnresolvedCall();

    B142:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.Destroy);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    private static int GetCharacterUnitId(string name)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B6;
        System.String.Split(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #2
        if (ArmCondition.LS) goto B7;
        System.Linq.Enumerable.Skip<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        System.String.CreateString(/* … */);
        TailCall(System.Int32.Parse);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public void HideEffects()
    {
        // Generated implementations: 3, 364 bytes total.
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
        if (x8 == 0) goto B47;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;
        if (x0 == 0) goto B57;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B57;
        if (x9 == 0) goto B81;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B83;
        if (ArmCondition.NE) goto B8;

    B81:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B13;
        goto B48;

    B83:
        CallIndirect(x9);
        if (x0 == 0) goto B48;

    B13:
        goto B15;

    B14:
        if (x20 == 0) goto B48;

    B15:
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B52;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if (x20 == 0) goto B53;
        UnresolvedCall();
        if (x0 == 0) goto B54;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        _ = UnityEngine.GameObject.activeSelf;
        if (x0 == 0) goto B49;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B14;

    B38:
        if (x20 == 0) goto B46;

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
        if (x19 != 0) goto B58;

    B47:
        return;

    B48:
        UnresolvedCall();
        goto B56;

    B49:
        UnresolvedCall();
        goto B56;

    B50:
        UnresolvedCall();
        goto B56;

    B51:
        UnresolvedCall();
        goto B56;

    B52:
        UnresolvedCall();
        goto B56;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;
        goto B85;

    B85:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B39;
        goto B46;

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        return;
    }

    public UniTask PlayAsync(CancellationToken ct, Action onSkip)
    {
        // Async MoveNext: 1104 bytes, 64 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Playables.PlayableDirector.set_extrapolationMode x1
        // Generated implementations: 3, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ResetTime()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.set_time);

    B5:
        UnresolvedCall();
    }

    public void RestoreEffects()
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
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if (x20 == 0) goto B32;
        _ = UnityEngine.Object.name;
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B33;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B29:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();
        goto B35;

    B32:
        UnresolvedCall();
        goto B35;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:

    B36:
        UnresolvedCall();
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B30;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(Transform parent, Transform startTransform, GameObject prefab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B7:
        if (x21 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Transform.rotation;
        if (x22 == 0) goto B13;
        UnityEngine.Transform.SetPositionAndRotation(/* … */);

    B10:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.Playables.PlayableDirector.set_extrapolationMode);

    B13:
        UnresolvedCall();
    }

    public void Skip()
    {
        if (x20 == 0) goto B4;
        _ = UnityEngine.Playables.PlayableDirector.duration;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void UpdateIKData()
    {
        return;
    }

    public void UpdateIKDataList(List<TimelineIKData> dataList)
    {
        TailCall(Unresolved);
    }

    public List<string> get_BlackListFixtureNames()
    {
        return Result();
    }

    public GameObject get_CharacterRoot()
    {
        return Result();
    }

    public double get_CurrentTime()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.get_time);

    B5:
        UnresolvedCall();
    }

    public double get_Duration()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Playables.PlayableDirector.get_duration);

    B5:
        UnresolvedCall();
    }

    public Color get_EndFadeColor()
    {
        return Result();
    }

    public int get_HideFixtureDistance()
    {
        return Result();
    }

    public Color get_StartFadeColor()
    {
        return Result();
    }

    public List<string> get_WhiteListFixtureNames()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 4.
}
