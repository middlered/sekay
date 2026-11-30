// Sekai.AreaObjectCharacter
namespace Sekai;

class AreaObjectCharacter
{
    static AreaObjectCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public AreaObjectCharacter()
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.AreaObjectDynamic..ctor);
    }

    private void AdjustShadowFactor()
    {
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.GE) goto B6;
        if (ArmCondition.HS) goto B8;
        if (x8 == 0) goto B6;

    B6:
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void AttachActionSetDetail(ActionSetDetailPlayer actionSetDetailPlayer, Action<ActionSetDetailPlayer> onFinishActionSetPlayer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;

    B4:
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void AttachModelShader(AreaObjectCharacter.ModelShaderType shaderType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B15;
        if (w20 != 0) goto B28;
        UnityEngine.Shader.Find(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B35;
        if (w9 == 0) goto B37;
        if (x0 == 0) goto B39;
        // cmp w10, w9
        if (ArmCondition.LO) goto B29;
        // cmp x8, x1
        if (ArmCondition.NE) goto B29;
        if (x8 == 0) goto B41;
        if (w9 == 0) goto B43;
        if (x0 == 0) goto B45;
        UnityEngine.Material.set_shader(/* … */);
        goto B28;

    B15:
        UnityEngine.Shader.Find(/* … */);
        if (x8 == 0) goto B32;
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B36;
        if (w9 == 0) goto B38;
        if (x0 == 0) goto B40;
        // cmp w10, w9
        if (ArmCondition.LO) goto B30;
        // cmp x8, x1
        if (ArmCondition.NE) goto B30;
        if (x8 == 0) goto B42;
        if (w9 == 0) goto B44;
        if (x19 == 0) goto B46;
        UnityEngine.Material.set_shader(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Material.SetColor(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
        goto B69;

    B30:
        UnresolvedCall();
        goto B69;

    B31:
        UnresolvedCall();
        goto B69;

    B32:
        UnresolvedCall();
        goto B69;

    B33:
        UnresolvedCall();
        goto B69;

    B34:
        UnresolvedCall();
        goto B69;

    B35:
        UnresolvedCall();
        goto B69;

    B36:
        UnresolvedCall();
        goto B69;

    B37:
        UnresolvedCall();
        goto B69;

    B38:
        UnresolvedCall();
        goto B69;

    B39:
        UnresolvedCall();
        goto B69;

    B40:
        UnresolvedCall();
        goto B69;

    B41:
        UnresolvedCall();
        goto B69;

    B42:
        UnresolvedCall();
        goto B69;

    B43:
        UnresolvedCall();
        goto B69;

    B44:
        UnresolvedCall();
        goto B69;

    B45:
        UnresolvedCall();
        goto B69;

    B46:
        UnresolvedCall();
        goto B69;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        TailCall(CP.LogUtility.LogException);

    B68:
        UnresolvedCall();
        UnresolvedCall();

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void Awake()
    {
        return;
    }

    private void AwakeProcess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AreaObjectDynamic.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<AreaObjectCharacter.WalkPathPlayData>(/* … */);
        TailCall(Unresolved);
    }

    public void BlendActionSet()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;

    B3:
        return;

    B4:
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B14;
        if (x9 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w10
        if (ArmCondition.GE) goto B13;
        if (ArmCondition.HS) goto B15;
        if (x8 == 0) goto B13;

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void BlendingActionSetPath(ActionSetDetailPlayer player, ActionSetPath currentPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        goto B28;

    B5:
        if (x21 == 0) goto B29;
        if (x20 == 0) goto B29;
        AreaObjectCharacter.CalcBlendMoveCell(/* … */);
        AreaObjectBase.ConvertCellToCalcPosition(/* … */);
        AreaObjectBase.ConvertCellToCalcPosition(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B29;
        AreaObjectCharacter.UpdateDirection(/* … */);
        AreaObjectCharacter.WalkAnimation(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;

    B11:
        if (x20 == 0) goto B29;
        AreaClock.TickToTime(/* … */);
        if (x21 == 0) goto B29;
        // fcmp s1, s2
        // fcmp s1, #0.0
        if (x8 == 0) goto B29;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B29;
        // fcmp s2, s8
        if (ArmCondition.LT) goto B28;
        // fcmp s1, s2
        // cmp w9, w10
        if (ArmCondition.NE) goto B27;
        // fcmp s1, s2
        // cmp w8, w9
        if (ArmCondition.NE) goto B27;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B29;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        CallIndirect(x9);
        goto B28;

    B27:

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public GameObject BuildSpineModel(CharacterCacheData charaAsset)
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
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x8 == 0) goto B23;
        UnresolvedCall();

    B8:
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B23;
        UnityEngine.Transform.set_parent(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x22 == 0) goto B23;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x22 == 0) goto B23;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B23;
        SpineModelCharacter.BuildFromCharacterCacheData(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x21 == 0) goto B23;
        UnityEngine.Transform.set_localScale(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        SpineModel.set_SortingLayerName(/* … */);
        if (x0 == 0) goto B23;
        SpineModel.set_PixcelSize(/* … */);
        return Result();

    B23:
        UnresolvedCall();
    }

    private Vector2 CalcBlendMoveCell(Vector2 targetCell)
    {
        // fcmp s3, #0.0
        if (ArmCondition.LE) goto B7;
        if (x10 == 0) goto B30;
        if (ArmCondition.MI) goto B14;
        // cmp w12, w11
        if (ArmCondition.LE) goto B14;
        if ((w11 & (1UL << 31)) != 0) goto B14;
        // cmp w10, w11
        if (ArmCondition.LE) goto B14;
        return Result();

    B7:
        if (ArmCondition.PL) goto B14;
        if (x10 == 0) goto B30;
        if (ArmCondition.MI) goto B14;
        // cmp w12, w11
        if (ArmCondition.LE) goto B14;
        if ((w11 & (1UL << 31)) != 0) goto B14;
        // cmp w10, w11
        if (ArmCondition.LE) goto B14;
        return Result();

    B14:
        // fcmp s2, #0.0
        if (ArmCondition.LE) goto B21;
        if (x9 == 0) goto B30;
        if ((w10 & (1UL << 31)) != 0) goto B29;
        // cmp w11, w10
        if (ArmCondition.LE) goto B29;
        if ((w10 & (1UL << 31)) != 0) goto B29;
        // cmp w9, w10
        if (ArmCondition.LE) goto B29;
        goto B28;

    B21:
        if (ArmCondition.PL) goto B29;
        if (x9 == 0) goto B30;
        if ((w10 & (1UL << 31)) != 0) goto B29;
        // cmp w11, w10
        if (ArmCondition.LE) goto B29;
        if ((w10 & (1UL << 31)) != 0) goto B29;
        // cmp w9, w10
        if (ArmCondition.LE) goto B29;

    B28:

    B29:
        return Result();

    B30:
        UnresolvedCall();
    }

    private void CalcShadowFactor()
    {
        if (x9 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w9, w10
        if (ArmCondition.GE) goto B6;
        if (ArmCondition.HS) goto B13;
        if (x8 == 0) goto B6;

    B6:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B8;
        // fcmp s1, s0
        goto B10;

    B8:
        if (ArmCondition.PL) goto B11;
        // fcmp s1, s0

    B10:

    B11:
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public void CancelAttachedDetailPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B6;
        if (x8 == 0) goto B6;
        CallIndirect(x9);
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
    }

    public void ChangeMotion(int trackIndex, string motionName, float normalizedStartTime, float blendDuration = 0.2)
    {
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        Spine.AnimationState.GetCurrent(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B12;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B13;
        SpineModel.ChangeAnimation(/* … */);
        if (x0 != 0) goto B10;
        goto B11;

    B8:
        if (x0 == 0) goto B12;
        SpineModel.ChangeAnimation(/* … */);
        if (x0 == 0) goto B11;

    B10:

    B11:
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        goto B21;
        goto B15;

    B15:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(CP.LogUtility.LogException);

    B20:
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CheckAndShowBalloon(ActionSetDetailPlayer player, ActionSetPath currentPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B26;
        if ((w8 & (1UL << 31)) != 0) goto B25;
        if (x19 == 0) goto B26;
        if (x9 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B26;
        AreaClock.TickToTime(/* … */);
        AreaClock.TickToTime(/* … */);
        // fcmp s1, s8
        if (ArmCondition.PL) goto B25;
        if (w8 != 0) goto B25;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        ActionSetDetailPlayer.GetShowNewIcon(/* … */);
        if (x21 == 0) goto B26;
        AreaTalkBalloonController.ShowDependAreaClock(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        goto B24;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B20:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();

    B24:

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private void CheckAndShowEmoticon(ActionSetDetailPlayer player, ActionSetPath currentPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if ((w8 & (1UL << 31)) != 0) goto B9;
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B10;
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B10;
        AreaClock.TickToTime(/* … */);
        AreaClock.TickToTime(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void CheckReproductionBalloon(ActionSetDetailPlayer player, ActionSetPath currentPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B26;
        if ((w8 & (1UL << 31)) != 0) goto B25;
        if (x19 == 0) goto B26;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B25;
        if (x9 == 0) goto B26;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B26;
        AreaClock.TickToTime(/* … */);
        AreaClock.TickToTime(/* … */);
        // fcmp s1, s8
        if (ArmCondition.PL) goto B25;
        AreaClock.TimeToTick(/* … */);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B26;
        ActionSetDetailPlayer.GetShowNewIcon(/* … */);
        if (x21 == 0) goto B26;
        AreaTalkBalloonController.ShowDependAreaClock(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        goto B24;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B20:
        if (x0 == 0) goto B26;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();

    B24:

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private void CheckReproductionEmoticon(ActionSetDetailPlayer player, ActionSetPath currentPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if ((w8 & (1UL << 31)) != 0) goto B11;
        if (x19 == 0) goto B12;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B11;
        if (x9 == 0) goto B12;
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B12;
        AreaClock.TickToTime(/* … */);
        AreaClock.TickToTime(/* … */);
        // fcmp s1, s8
        if (ArmCondition.PL) goto B11;
        AreaClock.TimeToTick(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void CreateViewObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B10;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B18;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x8 == 0) goto B25;
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B11:
        if (x8 == 0) goto B25;
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B18;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B16:
        if (x8 == 0) goto B25;
        AreaObjectBase.CreateViewMatrix(/* … */);

    B18:
        CP.GameObjectUtility.Instantiate(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x20 == 0) goto B25;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B25;
        UnityEngine.Transform.Find(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        AreaObjectCharacterView.Initialize(/* … */);
        return;

    B25:
        UnresolvedCall();
    }

    public void DisableCollider()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B8:
        if (x0 == 0) goto B10;
        TailCall(Sekai.AreaObjectCharacterView.DisableColliders);

    B10:
        UnresolvedCall();
    }

    private GameObject DuplicateBuildSpineModel(CharacterCacheData charaAsset, SpineModelCharacter model, bool isChangeTexture = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B32;
        UnityEngine.Transform.set_parent(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x23 == 0) goto B33;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x23 == 0) goto B34;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w22 & (1UL << 0)) == 0) goto B19;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x22 == 0) goto B38;
        SpineModelCharacter.BuildTextureFromCharacterCacheData(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        UnityEngine.Transform.set_localScale(/* … */);
        goto B24;

    B19:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B37;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x21 == 0) goto B39;
        UnityEngine.Transform.set_localScale(/* … */);

    B24:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B35;
        SpineModel.set_SortingLayerName(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x0 == 0) goto B36;
        SpineModel.set_PixcelSize(/* … */);
        UnityEngine.GameObject.SetActive(/* … */);

    B29:
        return Result();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        goto B67;

    B32:
        UnresolvedCall();
        goto B67;

    B33:
        UnresolvedCall();
        goto B67;

    B34:
        UnresolvedCall();
        goto B67;

    B35:
        UnresolvedCall();
        goto B67;

    B36:
        UnresolvedCall();
        goto B67;

    B37:
        UnresolvedCall();
        goto B67;

    B38:
        UnresolvedCall();
        goto B67;

    B39:
        UnresolvedCall();
        goto B67;

    B40:
        UnresolvedCall();
        goto B67;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;
        goto B61;

    B61:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        CP.LogUtility.LogException(/* … */);
        goto B29;

    B66:
        UnresolvedCall();
        UnresolvedCall();

    B67:
        UnresolvedCall();

    B68:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool DuplicateSetup(int areaCharacterId, SpineModelCharacter baseModel, CharacterCacheData charaAsset, AreaController areaController, AreaDataController areaDataController, AreaClock areaClock)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AreaObjectCharacter.AwakeProcess(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        AreaObjectCharacter.CreateViewObject(/* … */);
        AreaObjectCharacter.DuplicateBuildSpineModel(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B10:
        AreaObjectCharacter.AttachModelShader(/* … */);
        AreaObjectBase.AddTapEvent(/* … */);
        AreaObjectCharacter.InitActionSetMethods(/* … */);
        AreaObjectCharacter.InitializeColorFader(/* … */);
        if (x0 == 0) goto B13;
        SpineModel.ChangeAnimation(/* … */);

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public void DuplicateWalkPathMobSetup(SpineModelCharacter baseModel, CharacterCacheData charaAsset, AreaClock areaClock, bool isChangeTexture, AreaDataController areaDataController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        AreaObjectCharacter.AwakeProcess(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B8;
        AreaObjectCharacter.CreateViewObject(/* … */);
        AreaObjectCharacter.DuplicateBuildSpineModel(/* … */);
        // cmp w1, #1
        if (ArmCondition.HI) goto B6;
        AreaObjectCharacter.AttachModelShader(/* … */);

    B6:
        AreaObjectCharacter.InitActionSetMethods(/* … */);
        AreaObjectCharacter.InitializeColorFader(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.SpineModel.ChangeAnimation);

    B8:
        UnresolvedCall();
    }

    public void FadeAlpha(float target, float delay, float duration, bool withViewComponent, Action onFinish)
    {
        if (x0 == 0) goto B5;
        ColorFader.PlayAlpha(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B4;
        if (x0 == 0) goto B6;
        AreaObjectCharacterView.FadeAlpha(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
        goto B14;

    B6:
        UnresolvedCall();
        goto B14;
        goto B8;

    B8:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogException);

    B13:
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void FadeColor(Color target, float delay, float duration, bool withViewComponent, Action onFinish)
    {
        if (x0 == 0) goto B5;
        ColorFader.Play(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B4;
        if (x0 == 0) goto B6;
        AreaObjectCharacterView.FadeColor(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
        goto B14;

    B6:
        UnresolvedCall();
        goto B14;
        goto B8;

    B8:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogException);

    B13:
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ForceColorFadeComplete()
    {
        if (x0 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.ColorFader.Set);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private string GetStayMotion(ActionSetPath currentPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B5;
        // tst w8, #0xfffffffd

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private void InitActionSetMethods()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<AreaObjectCharacter.InitActionTypeHandler>(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<AreaObjectCharacter.MoveActionTypeHandler>(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<AreaObjectCharacter.InitActionTypeHandler>(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<AreaObjectCharacter.MoveActionTypeHandler>(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<AreaObjectCharacter.InitActionTypeHandler>(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<AreaObjectCharacter.MoveActionTypeHandler>(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<AreaObjectCharacter.InitActionTypeHandler>(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<AreaObjectCharacter.MoveActionTypeHandler>(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<AreaObjectCharacter.InitActionTypeHandler>(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<AreaObjectCharacter.MoveActionTypeHandler>(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void InitActionSetPathCommon(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath, string motionName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B8;
        goto B39;

    B4:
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
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AreaObjectCharacter.FadeColor(/* … */);
        if (x20 == 0) goto B39;

    B8:
        AreaObjectCharacter.CheckReproductionBalloon(/* … */);
        AreaObjectCharacter.CheckReproductionEmoticon(/* … */);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B39;
        SpineModel.GetCurrentAnimation(/* … */);
        if (x0 == 0) goto B12;

    B12:
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        goto B14;

    B13:

    B14:
        AreaClock.TimeToTick(/* … */);
        if (x21 == 0) goto B39;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        AreaObjectCharacter.ChangeMotion(/* … */);

    B17:
        if ((w8 & (1UL << 31)) != 0) goto B38;
        if (x9 == 0) goto B39;
        if (x0 == 0) goto B39;
        // cmp w8, w1
        if (ArmCondition.LE) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B39;
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B38;
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B38;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B29:
        if (x19 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B34;
        if (w8 == 0) goto B35;

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        goto B38;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B38;

    B36:
        if (x0 == 0) goto B39;
        // cmp w22, #0
        AreaObjectAreaItemView.PlayAnimation(/* … */);

    B38:
        return;

    B39:
        UnresolvedCall();
    }

    private void InitActionSetPathEnter(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.AreaObjectCharacter.InitActionSetPathCommon);
    }

    private void InitActionSetPathExit(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        AreaObjectCharacter.SetActionSetPathDirection(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B2:
        if (x20 == 0) goto B10;

    B3:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B5;
        // tst w8, #0xfffffffd

    B5:
        AreaObjectCharacter.InitActionSetPathCommon(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.AreaObjectCharacter.FadeColor);

    B8:
        UnresolvedCall();
        AreaObjectCharacter.SetActionSetPathDirection(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B10:
        UnresolvedCall();
    }

    private void InitActionSetPathHideStay(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        AreaObjectCharacter.SetActionSetPathDirection(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B2:
        if (x20 == 0) goto B10;

    B3:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B5;
        // tst w8, #0xfffffffd

    B5:
        AreaObjectCharacter.InitActionSetPathCommon(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(Sekai.AreaObjectCharacter.FadeColor);

    B8:
        UnresolvedCall();
        AreaObjectCharacter.SetActionSetPathDirection(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B10:
        UnresolvedCall();
    }

    private void InitActionSetPathMove(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        AreaObjectCharacter.SetActionSetPathDirection(/* … */);
        if (x20 == 0) goto B10;
        System.String.IsNullOrEmpty(/* … */);
        AreaObjectCharacter.InitActionSetPathCommon(/* … */);
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        // cmp w1, w9
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B8:
        AreaObjectBase.ConvertCellToCalcPosition(/* … */);
        if (x21 == 0) goto B10;
        AreaObjectBase.ConvertCellToCalcPosition(/* … */);
        AreaObjectCharacter.UpdateDirection(/* … */);
        UnityEngine.Random.Range(/* … */);
        AreaObjectCharacter.WalkAnimation(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    private void InitActionSetPathStay(ActionSetDetailPlayer player, float progressTime, ActionSetPath currentPath)
    {
        AreaObjectCharacter.SetActionSetPathDirection(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B5;
        // tst w8, #0xfffffffd

    B5:
        TailCall(Sekai.AreaObjectCharacter.InitActionSetPathCommon);

    B6:
        UnresolvedCall();
    }

    private void InitializeColorFader()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        ColorFader.FindFadeTarget(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B9;
        ColorFader.Set(/* … */);
        if (x0 == 0) goto B9;
        ColorFader.Set(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private bool IsInCellRange(Vector2Int cellPos)
    {
        if ((w1 & (1UL << 31)) != 0) goto B6;
        if (x8 == 0) goto B7;
        if ((x1 & (1UL << 63)) != 0) goto B5;
        // cmp w9, w1
        if (ArmCondition.LE) goto B5;
        // cmp w8, w9

    B5:
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool IsMovableCell(int cellX, int cellY)
    {
        if (x8 == 0) goto B5;
        if ((w1 & (1UL << 31)) != 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LE) goto B4;
        // cmp w2, #0
        // ccmp w8, w2, #4, ge

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsPassSyncPath(ActionSetDetailPlayer player, ActionSetPath currentPath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if ((w8 & (1UL << 31)) != 0) goto B11;
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B12;
        ActionSetController.GetSyncTargetPathNumber(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B11;
        // cmp w0, w8
        if (ArmCondition.GE) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AreaObjectCharacter.FadeColor(/* … */);
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    protected override void LateUpdate()
    {
        AreaObjectDynamic.LateUpdate(/* … */);
        TailCall(Sekai.AreaObjectBase.UpdateViewObjectPosition);
    }

    private bool MoveActionSetPathEnter(ActionSetDetailPlayer player, ActionSetPath currentPath)
    {
        TailCall(Sekai.AreaObjectCharacter.IsPassSyncPath);
    }

    private bool MoveActionSetPathExit(ActionSetDetailPlayer player, ActionSetPath currentPath)
    {
        AreaObjectCharacter.IsPassSyncPath(/* … */);
        if (w0 == 0) goto B6;
        if (x21 == 0) goto B8;
        if (x8 == 0) goto B8;
        AreaObjectCharacter.CheckAndShowBalloon(/* … */);
        AreaObjectCharacter.CheckAndShowEmoticon(/* … */);
        if (x20 == 0) goto B8;
        // fcmp s0, s1
        AreaClock.TickToTime(/* … */);
        // fcmp s8, s0
        if (ArmCondition.MI) goto B7;

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool MoveActionSetPathHideStay(ActionSetDetailPlayer player, ActionSetPath currentPath)
    {
        AreaObjectCharacter.IsPassSyncPath(/* … */);
        if (w0 == 0) goto B6;
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B8;
        AreaObjectCharacter.CheckAndShowBalloon(/* … */);
        AreaObjectCharacter.CheckAndShowEmoticon(/* … */);
        if (x19 == 0) goto B8;
        AreaClock.TickToTime(/* … */);
        // fcmp s8, s0
        if (ArmCondition.PL) goto B7;

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool MoveActionSetPathMove(ActionSetDetailPlayer player, ActionSetPath currentPath)
    {
        AreaObjectCharacter.IsPassSyncPath(/* … */);
        if (w0 == 0) goto B8;
        AreaObjectCharacter.UpdateDirection(/* … */);
        if (x21 == 0) goto B11;
        AreaObjectCharacter.WalkAnimation(/* … */);
        AreaClock.TickToTime(/* … */);
        if (x20 == 0) goto B11;
        // fcmp s1, s2
        // fcmp s1, #0.0
        if (x8 == 0) goto B11;
        AreaObjectCharacter.CheckAndShowBalloon(/* … */);
        AreaObjectCharacter.CheckAndShowEmoticon(/* … */);
        // fcmp s0, s8
        if (ArmCondition.GE) goto B9;
        if (w8 == 0) goto B10;

    B6:
        if (x8 == 0) goto B11;

    B7:
        return Result();

    B8:
        return Result();

    B9:
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        if (x8 != 0) goto B7;

    B11:
        UnresolvedCall();
    }

    private bool MoveActionSetPathStay(ActionSetDetailPlayer player, ActionSetPath currentPath)
    {
        AreaObjectCharacter.IsPassSyncPath(/* … */);
        if (w0 == 0) goto B6;
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B8;
        AreaObjectCharacter.CheckAndShowBalloon(/* … */);
        AreaObjectCharacter.CheckAndShowEmoticon(/* … */);
        if (x19 == 0) goto B8;
        AreaClock.TickToTime(/* … */);
        // fcmp s8, s0
        if (ArmCondition.PL) goto B7;

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void OnClickBalloon(AreaTalkBalloon balloon)
    {
        TailJumpIndirect(x2);
    }

    protected override void OnClickObject()
    {
        if (w8 == 0) goto B2;
        return;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        TailCall(DG.Tweening.ShortcutExtensions.DOScale);

    B8:
        UnresolvedCall();
    }

    private void OnClickShopIcon(IAreaObject obj)
    {
        TailJumpIndirect(x2);
    }

    private void OnFinishHideForScenarioStart()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void PauseAnimation()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.SpineModel.PauseAnimation);

    B2:
        UnresolvedCall();
    }

    public void PlayActionSet(float progressTime)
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
        if (x8 == 0) goto B4;

    B3:
        return;

    B4:
        if (x0 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B3;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        UnresolvedCall();
        AreaObjectCharacter.ReferenceUnionAreaItems(/* … */);
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B34;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B34;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B34;
        CallIndirect(x9);
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B19;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B23;
        if (w8 != 0) goto B27;
        AreaObjectBase.RemoveTapEvent(/* … */);
        if (x0 == 0) goto B34;
        AreaObjectCharacterView.DestroyShopIcon(/* … */);
        UnresolvedCall();
        goto B27;

    B19:
        AreaObjectBase.AddTapEvent(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        System.Int32.TryParse(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B34;
        AreaObjectCharacterView.CreateShopIcon(/* … */);
        goto B27;

    B23:
        AreaObjectBase.AddTapEvent(/* … */);
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        AreaObjectCharacterView.DestroyShopIcon(/* … */);

    B27:
        if (x9 == 0) goto B34;
        if (x8 == 0) goto B34;
        // cmp w9, w10
        if (ArmCondition.GE) goto B33;
        if (ArmCondition.HS) goto B35;
        if (x8 == 0) goto B33;

    B33:
        return;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    public void PlayMob(Transform objParent, Transform viewParent, PanoramaAreaWalkPathData walkPathData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B35;
        _ = PanoramaAreaWalkPathData.Snippets;
        if (x0 == 0) goto B35;
        // cmp w8, #1
        if (ArmCondition.LE) goto B34;
        AreaObjectCharacter.set_Enabled(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        UnityEngine.Transform.set_parent(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        UnityEngine.Transform.set_parent(/* … */);
        AreaObjectCharacter.FadeAlpha(/* … */);
        if (x0 == 0) goto B35;
        UnresolvedCall();
        if (x20 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = PanoramaAreaWalkPathData.Snippets;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B35;
        UnityEngine.Transform.set_localPosition(/* … */);
        AreaObjectBase.ViewToCalcPosition(/* … */);
        CallIndirect(x9);
        if (x9 == 0) goto B35;
        if (x8 == 0) goto B35;
        // cmp w9, w10
        if (ArmCondition.GE) goto B23;
        if (ArmCondition.HS) goto B36;
        if (x8 == 0) goto B23;

    B23:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = PanoramaAreaWalkPathData.Snippets;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        AreaObjectCharacter.WalkSnippetToCalcPosition(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = PanoramaAreaWalkPathData.Snippets;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        AreaObjectCharacter.WalkSnippetToCalcPosition(/* … */);
        if (x8 == 0) goto B35;
        if (x9 == 0) goto B35;
        AreaObjectCharacter.FadeAlpha(/* … */);
        return;

    B34:
        TailCall(Sekai.AreaObjectCharacter.set_Enabled);

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    public void PrewarmMob(Transform objParent, Transform viewParent, PanoramaAreaWalkPathData walkPathData, int snippetIndex, float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B30;
        _ = PanoramaAreaWalkPathData.Snippets;
        if (x0 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.GT) goto B6;
        AreaObjectCharacter.set_Enabled(/* … */);

    B6:
        AreaObjectCharacter.set_Enabled(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        UnityEngine.Transform.set_parent(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        UnityEngine.Transform.set_parent(/* … */);
        AreaObjectCharacter.FadeAlpha(/* … */);
        if (x0 == 0) goto B30;
        UnresolvedCall();
        _ = PanoramaAreaWalkPathData.Snippets;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        UnityEngine.Transform.set_localPosition(/* … */);
        AreaObjectBase.ViewToCalcPosition(/* … */);
        _ = PanoramaAreaWalkPathData.Snippets;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        AreaObjectCharacter.WalkSnippetToCalcPosition(/* … */);
        _ = PanoramaAreaWalkPathData.Snippets;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        AreaObjectCharacter.WalkSnippetToCalcPosition(/* … */);
        if (x8 == 0) goto B30;
        if (x9 == 0) goto B30;
        CallIndirect(x9);
        if (x9 == 0) goto B30;
        if (x8 == 0) goto B30;
        // cmp w9, w10
        if (ArmCondition.GE) goto B29;
        if (ArmCondition.HS) goto B31;
        if (x8 == 0) goto B29;

    B29:
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    private void ReferenceUnionAreaItems()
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
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B25;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B28;
        AreaDataController.FindAreaItem(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        goto B30;

    B26:
        UnresolvedCall();
        goto B30;

    B27:
        UnresolvedCall();
        goto B30;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RegistAreaData(AreaClock areaClock, AreaDataController areaDataController)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B3;
        UnresolvedCall();
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void ReleaseSelect()
    {
        return;
    }

    public void RestartActionSet()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B14;
        // fcmp s0, s1
        // cmp w10, w9
        if (ArmCondition.NE) goto B8;
        // fcmp s0, s1
        // cmp w8, w10
        if (ArmCondition.EQ) goto B11;

    B8:
        if (w8 == 0) goto B11;
        if (x8 == 0) goto B14;
        return;

    B11:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        CallIndirect(x9);
        return;

    B14:
        UnresolvedCall();
    }

    public void ResumeAnimation()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.SpineModel.ResumeAnimation);

    B2:
        UnresolvedCall();
    }

    public void Select()
    {
        return;
    }

    private void SetActionSetPathDirection(ActionSetPath currentPath)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B6:
        if (x20 == 0) goto B18;
        if (w8 == 0) goto B19;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B13;
        if (w9 != 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.HI) goto B20;
        if (x0 == 0) goto B18;
        TailCall(Sekai.SpineModel.set_FlipX);

    B13:
        // cmp w8, #4
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B18;
        SpineModel.set_FlipX(/* … */);

    B16:
        // cmp w8, #3
        if (ArmCondition.NE) goto B19;
        if (x0 != 0) goto B21;

    B18:
        UnresolvedCall();

    B19:
        return;

    B20:
        if (x0 == 0) goto B18;

    B21:
        TailCall(Sekai.SpineModel.set_FlipX);
    }

    public void SetCellPosition(float x, float y)
    {
        AreaObjectBase.ConvertCellToCalcPosition(/* … */);
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localPosition);

    B5:
        UnresolvedCall();
    }

    public void SetPanoramaPosition(Vector3 position)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        UnityEngine.Transform.set_localPosition(/* … */);
        TailCall(Sekai.AreaObjectBase.ViewToCalcPosition);

    B2:
        UnresolvedCall();
    }

    public void SetPosition(Vector3 position)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        UnityEngine.Transform.set_localPosition(/* … */);
        AreaObjectBase.ViewToCalcPosition(/* … */);
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B5;
        TailCall(Sekai.AreaObjectBase.AdjustCellPosition);

    B5:
        UnresolvedCall();
    }

    public override void SetTapEvent(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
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
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (w21 != 0) goto B15;
        if (w8 == 0) goto B15;

    B14:
        return;

    B15:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B19:
        if (x0 == 0) goto B21;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    public void Setup(int areaCharacterId, CharacterCacheData charaAsset, AreaController areaController, AreaDataController areaDataController, AreaClock areaClock)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        AreaObjectDynamic.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<AreaObjectCharacter.WalkPathPlayData>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterCharacter2D(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        AreaObjectCharacter.CreateViewObject(/* … */);
        AreaObjectCharacter.BuildSpineModel(/* … */);
        AreaObjectCharacter.AttachModelShader(/* … */);
        AreaObjectBase.AddTapEvent(/* … */);
        AreaObjectCharacter.InitActionSetMethods(/* … */);
        AreaObjectCharacter.InitializeColorFader(/* … */);
        if (x0 == 0) goto B14;
        SpineModel.ChangeAnimation(/* … */);
        return;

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

    B14:
        UnresolvedCall();
        goto B34;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        TailCall(CP.LogUtility.LogException);

    B33:
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupCollider()
    {
        TailCall(Sekai.AreaObjectBase.AddTapEvent);
    }

    public static void SetupEnvironment(AreaViewType viewType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B6;
        if (w19 != 0) goto B9;
        if (w8 != 0) goto B8;
        goto B7;

    B6:
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:

    B9:
        return;
    }

    protected override void Start()
    {
        TailCall(Sekai.AreaObjectDynamic.Start);
    }

    public void StopMob(Transform backyard)
    {
        if (x8 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        UnityEngine.Transform.set_parent(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        UnityEngine.Transform.set_parent(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.AreaObjectCharacter.set_Enabled);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void TutorialHighlight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        AreaObjectCharacter.UpdateDrawOrder(/* … */);
        if (x0 == 0) goto B6;
        SpineModel.set_SortingLayerName(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AreaObjectCharacterView.TutorialHighlight);

    B6:
        UnresolvedCall();
    }

    public void TutorialLowlight()
    {
        TailCall(Sekai.AreaObjectCharacter.DisableCollider);
    }

    public void Unload()
    {
        if (x0 == 0) goto B2;
        SpineModel.Unload(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    protected override void Update()
    {
        AreaObjectCharacter.UpdateDrawOrder(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.AreaObjectCharacter.UpdateActionSetDetail);

    B3:
        TailCall(Sekai.AreaObjectCharacter.UpdateWalkPath);

    B4:
        return;
    }

    private void UpdateActionSetDetail()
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
        if (w8 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x9 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x21 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if (x1 == 0) goto B52;
        if (x9 == 0) goto B52;
        if (x0 == 0) goto B52;
        // cmp w8, w10
        if (ArmCondition.GE) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        CallIndirect(x9);
        goto B21;

    B20:
        AreaObjectCharacter.BlendingActionSetPath(/* … */);

    B21:
        if (x9 == 0) goto B52;
        if (x8 == 0) goto B52;
        // cmp w9, w10
        if (ArmCondition.GE) goto B27;
        if (ArmCondition.HS) goto B53;
        if (x8 == 0) goto B27;

    B27:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B29;
        // fcmp s0, s1
        goto B31;

    B29:
        if (ArmCondition.PL) goto B32;
        // fcmp s0, s1

    B31:

    B32:
        if (w8 == 0) goto B35;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;

    B34:
        return;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B36:
        if (x0 == 0) goto B52;
        SpineModel.set_MultiplicationColor(/* … */);
        return;

    B38:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B50;
        if (w8 != 0) goto B21;
        if (x8 == 0) goto B52;
        CallIndirect(x9);
        UnresolvedCall();
        if (x0 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Peek(/* … */);
        if (x8 == 0) goto B52;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B52;
        // fcmp s0, s1
        // cmp w11, w10
        if (ArmCondition.NE) goto B51;
        // fcmp s0, s1
        // cmp w8, w10
        if (ArmCondition.NE) goto B51;
        AreaObjectCharacter.PlayActionSet(/* … */);
        goto B21;

    B50:
        AreaObjectCharacter.RestartActionSet(/* … */);
        goto B21;

    B51:
        AreaObjectCharacter.BlendActionSet(/* … */);
        goto B21;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
    }

    public void UpdateAreaData(AreaClock areaClock, AreaDataController areaDataController)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B3;
        UnresolvedCall();
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void UpdateDirection(Vector3 vec, AreaObjectCharacter.CharacterDirection vertical = (AreaObjectCharacter.CharacterDirection)0, AreaObjectCharacter.CharacterDirection holizonal = (AreaObjectCharacter.CharacterDirection)0)
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B5;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B6;
        goto B8;

    B4:
        TailCall(Sekai.AreaObjectCharacter.UpdateDirectionSideView);

    B5:
        return;

    B6:
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B11;

    B8:

    B9:
        if (x0 == 0) goto B20;
        TailCall(Sekai.SpineModel.set_FlipX);

    B11:
        // fcmp s2, #0.0
        if (ArmCondition.LE) goto B13;
        goto B15;

    B13:
        if (ArmCondition.PL) goto B18;

    B15:

    B16:
        if (x0 == 0) goto B20;
        TailCall(Sekai.SpineModel.set_FlipX);

    B18:
        // cmp w8, #2
        if (ArmCondition.LO) goto B9;
        goto B16;

    B20:
        UnresolvedCall();
    }

    public void UpdateDirectionQuaterView(Vector3 vec)
    {
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B2;
        goto B4;

    B2:
        if (ArmCondition.PL) goto B7;

    B4:

    B5:
        if (x0 == 0) goto B16;
        TailCall(Sekai.SpineModel.set_FlipX);

    B7:
        // fcmp s2, #0.0
        if (ArmCondition.LE) goto B9;
        goto B11;

    B9:
        if (ArmCondition.PL) goto B14;

    B11:

    B12:
        if (x0 == 0) goto B16;
        TailCall(Sekai.SpineModel.set_FlipX);

    B14:
        // cmp w8, #2
        if (ArmCondition.LO) goto B5;
        goto B12;

    B16:
        UnresolvedCall();
    }

    public void UpdateDirectionSideView(Vector3 vec, AreaObjectCharacter.CharacterDirection vertical = (AreaObjectCharacter.CharacterDirection)0, AreaObjectCharacter.CharacterDirection horizontal = (AreaObjectCharacter.CharacterDirection)0)
    {
        if (w2 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.EQ) goto B10;
        // cmp w2, #4
        if (ArmCondition.NE) goto B18;
        if (x0 == 0) goto B19;
        SpineModel.set_FlipX(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B16;
        goto B18;

    B6:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B13;
        if (x0 == 0) goto B19;
        SpineModel.set_FlipX(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.GT) goto B16;
        goto B18;

    B10:
        if (x0 == 0) goto B19;
        SpineModel.set_FlipX(/* … */);
        // cmp w20, #2
        if (ArmCondition.EQ) goto B16;
        goto B18;

    B13:
        if (ArmCondition.PL) goto B18;
        if (x0 == 0) goto B19;
        SpineModel.set_FlipX(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B18;

    B16:
        if (x19 == 0) goto B19;
        _ = SpineModel.FlipX;
        TailCall(Sekai.SpineModel.set_FlipX);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void UpdateDrawOrder()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B14;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B10:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        if (w8 != 0) goto B14;
        if (x0 == 0) goto B21;
        // fcmp s0, s1
        TailCall(Sekai.SpineModel.set_SortingOrder);

    B14:
        return;

    B15:
        if (x0 == 0) goto B21;
        // fcmp s0, s1
        SpineModel.set_SortingOrder(/* … */);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.Transform.set_localScale);

    B21:
        UnresolvedCall();
    }

    private void UpdateViewType()
    {
        // cmp w1, #1
        if (ArmCondition.HI) goto B2;
        TailCall(Sekai.AreaObjectCharacter.AttachModelShader);

    B2:
        return;
    }

    private void UpdateWalkPath()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B49;
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        AreaObjectCharacter.UpdateDirection(/* … */);
        if (x8 == 0) goto B50;
        AreaObjectCharacter.WalkAnimationPanorama(/* … */);
        if (x20 == 0) goto B50;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B12;
        _ = UnityEngine.Time.deltaTime;
        if (x9 == 0) goto B50;
        // fcmp s1, s0
        if (ArmCondition.GE) goto B14;
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (w8 != 0) goto B32;
        goto B31;

    B12:
        if (x8 != 0) goto B34;
        goto B50;

    B14:
        if (x0 == 0) goto B50;
        _ = PanoramaAreaWalkPathData.Snippets;
        if (x0 == 0) goto B50;
        // cmp w9, w8
        if (ArmCondition.GE) goto B30;
        if (x20 == 0) goto B50;
        if (x0 == 0) goto B50;
        _ = PanoramaAreaWalkPathData.Snippets;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B50;
        AreaObjectCharacter.WalkSnippetToCalcPosition(/* … */);
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        _ = PanoramaAreaWalkPathData.Snippets;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        AreaObjectCharacter.WalkSnippetToCalcPosition(/* … */);
        if (x8 == 0) goto B50;
        if (x9 == 0) goto B50;
        if (w8 != 0) goto B32;
        goto B31;

    B30:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        AreaObjectCharacter.FadeAlpha(/* … */);
        if (w8 != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        if (x8 == 0) goto B50;

    B34:
        if (x9 == 0) goto B50;
        // cmp w8, w10
        if (ArmCondition.GE) goto B39;
        if (ArmCondition.HS) goto B51;
        if (x8 == 0) goto B39;

    B39:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B41;
        // fcmp s1, s0
        goto B43;

    B41:
        if (ArmCondition.PL) goto B44;
        // fcmp s1, s0

    B43:

    B44:
        if (x0 == 0) goto B50;
        _ = ColorFader.CurrentColor;
        if (x8 == 0) goto B50;
        if (x8 == 0) goto B50;
        if (x0 == 0) goto B50;
        // fcmp s0, s4
        // fcmp s0, s5
        SpineModel.set_BaseColor(/* … */);

    B49:
        return;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
    }

    public void ViewFadeInAll(float duration = 0.125, float delay = 0.125)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        AreaObjectCharacter.FadeAlpha(/* … */);
        if (x0 == 0) goto B27;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x19 == 0) goto B22;
        ColorFader.Play(/* … */);
        goto B7;

    B19:

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B29;

    B21:
        return;

    B22:
        UnresolvedCall();
        goto B52;

    B23:
        UnresolvedCall();
        goto B52;

    B24:
        UnresolvedCall();
        goto B52;

    B25:
        UnresolvedCall();
        goto B52;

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
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        goto B46;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        goto B20;

    B45:
        UnresolvedCall();

    B46:
        // cmp w19, #1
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
        goto B21;

    B51:
        UnresolvedCall();
        UnresolvedCall();

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ViewFadeOutAll(float duration = 0.125, float delay = 0.125)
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
        if (x0 == 0) goto B29;
        _ = ColorFader.IsPlayFading;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B33;
        goto B8;

    B6:
        if (x0 == 0) goto B34;
        _ = ColorFader.CurrentColor;

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        AreaObjectCharacter.FadeAlpha(/* … */);
        if (x0 == 0) goto B30;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B28;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x19 == 0) goto B26;
        ColorFader.Play(/* … */);
        goto B11;

    B23:

    B24:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B32;

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B60;

    B27:
        UnresolvedCall();
        goto B60;

    B28:
        UnresolvedCall();
        goto B60;

    B29:
        UnresolvedCall();
        goto B60;

    B30:
        UnresolvedCall();
        goto B60;

    B31:
        UnresolvedCall();
        goto B60;

    B32:
        UnresolvedCall();
        goto B60;

    B33:
        UnresolvedCall();
        goto B60;

    B34:
        UnresolvedCall();
        goto B60;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        goto B54;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        goto B24;

    B53:
        UnresolvedCall();

    B54:
        // cmp w19, #1
        if (ArmCondition.NE) goto B61;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        CP.LogUtility.LogException(/* … */);
        goto B25;

    B59:
        UnresolvedCall();
        UnresolvedCall();

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void WalkAnimation(string overwriteMotionName, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        SpineModel.GetCurrentAnimation(/* … */);
        // cmp x0, #0
        System.String.IsNullOrEmpty(/* … */);
        // fcmp s11, #0.0
        if (ArmCondition.MI) goto B8;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B8;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B7:
        goto B13;

    B8:
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        System.String.op_Inequality(/* … */);
        // cmp w0, #0
        goto B13;

    B10:
        goto B12;

    B11:

    B12:

    B13:
        // cmp w21, #0
        System.String.IsNullOrEmpty(/* … */);
        // cmp w0, #0
        TailCall(Sekai.AreaObjectCharacter.ChangeMotion);

    B14:
        UnresolvedCall();
    }

    private void WalkAnimationPanorama(PanoramaAreaWalkPathSnippet snippet, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        SpineModel.GetCurrentAnimation(/* … */);
        // cmp x0, #0
        if (x21 == 0) goto B27;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B6:
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.VS) goto B11;
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B14;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B21;
        System.String.op_Inequality(/* … */);
        // cmp w0, #0
        goto B22;

    B11:
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B17;
        System.String.op_Inequality(/* … */);
        // cmp w0, #0
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B18;
        goto B19;

    B14:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B16:
        goto B24;

    B17:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B19;

    B18:
        // cmp w8, #1
        // cmp w8, #2

    B19:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;

    B20:
        return;

    B21:

    B22:
        System.String.IsNullOrEmpty(/* … */);
        goto B25;

    B23:

    B24:
        System.String.IsNullOrEmpty(/* … */);

    B25:
        // cmp w0, #0
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B26:
        TailCall(Sekai.AreaObjectCharacter.ChangeMotion);

    B27:
        UnresolvedCall();
    }

    private Vector3 WalkSnippetToCalcPosition(PanoramaAreaWalkPathSnippet snippet)
    {
        if (x1 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.localPosition;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_ActionSetDetailPlayerQueueCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public AreaObjectCharacter.ActionSetPlayState get_ActionSetState()
    {
        return Result();
    }

    public int get_CharacterId()
    {
        return Result();
    }

    public ActionSetDetailPlayer get_CurrentActionSetDetailPlayer()
    {
        return Result();
    }

    public AreaObjectCharacter.State get_CurrentState()
    {
        return Result();
    }

    public bool get_Enabled()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public SpineModelCharacter get_Model()
    {
        return Result();
    }

    public Action<AreaObjectCharacter> get_OnFinishWalkPath()
    {
        return Result();
    }

    public string get_ScenarioId()
    {
        return Result();
    }

    public override Vector2 get_Size()
    {
        return Result();
    }

    public Vector3 get_SpineParentScale()
    {
        return Result();
    }

    public AreaObjectCharacterView get_ViewComponent()
    {
        return Result();
    }

    public Transform get_ViewObjectParent()
    {
        return Result();
    }

    public void set_ActionSetState(AreaObjectCharacter.ActionSetPlayState value)
    {
        return;
    }

    public void set_Enabled(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B5:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void set_OnFinishWalkPath(Action<AreaObjectCharacter> value)
    {
        TailCall(Unresolved);
    }

    public void set_ViewObjectParent(Transform value)
    {
        TailCall(Unresolved);
    }

}
