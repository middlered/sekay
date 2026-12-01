// Sekai.PlayListWorldsController
namespace Sekai;

class PlayListWorldsController
{
    static PlayListWorldsController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public PlayListWorldsController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CalcCellPosions()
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
        if (x0 == 0) goto B46;
        if (w9 != 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B46;

    B6:

    B7:
        // cmp w20, w8
        if (ArmCondition.GE) goto B48;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.localPosition;
        UnresolvedCall();
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B46;
        UnityEngine.Transform.set_localPosition(/* … */);
        // cmp w26, w23
        if (ArmCondition.LE) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:

    B18:
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B46;
        PlayListWorldCell.SetScale(/* … */);
        if (x0 != 0) goto B7;

    B46:
        UnresolvedCall();

    B48:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B50;
        if (x20 != 0) goto B51;
        goto B25;

    B50:
        UnresolvedCall();
        if (x20 != 0) goto B51;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;

    B31:
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B46;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B31;
        if (ArmCondition.LT) goto B45;
        goto B58;

    B57:
        // cmp w24, w8
        if (ArmCondition.GE) goto B45;

    B58:
        if (x28 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B63;
        if (w8 == 0) goto B64;

    B61:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;
        goto B65;

    B63:
        UnresolvedCall();
        if (w8 != 0) goto B61;

    B64:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;

    B65:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        // cmp w23, w24
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        goto B57;

    B45:
        return;
    }

    private UniTask CalcWorldPositions(int index, float t = 0, CancellationToken cancellationToken)
    {
        // Async MoveNext: 2196 bytes, 138 blocks, 51 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: ImprovedLinq.Count<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.AreaUtility.IsExistAvailableGroupArea x1
        // Async call: Sekai.MasterAreaModel.get_GroupId x1
        // Async call: Sekai.PlayListWorldsController.CalcCellPosions x2
        // Async call: Sekai.PlayListWorldsController.DeactivateAllGroupArea x1
        // Async call: Sekai.PlayListWorldsController.WaitAndActivateAreaGroup x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 2208 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ChangeActiveHereIcon(PlayListWorldCell cell)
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
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B86;

    B75:
        if ((w9 & (1UL << 0)) != 0) goto B86;

    B12:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B7;

    B16:
        UnresolvedCall();
        goto B53;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B55;

    B21:
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B80:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B99;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B93;
        if (x0 == 0) goto B52;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B23;

    B93:
        if (x0 == 0) goto B51;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B23;

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:
        if (x0 == 0) goto B54;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if ((w9 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B95;

    B83:
        if ((w9 & (1UL << 0)) != 0) goto B95;

    B43:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B98;
        if (x0 == 0) goto B98;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B38;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B48:
        return;

    B98:
        UnresolvedCall();
        goto B53;

    B99:
        UnresolvedCall();
        goto B53;

    B51:
        UnresolvedCall();
        goto B53;

    B52:
        UnresolvedCall();

    B53:

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
        goto B74;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B70;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B36;
        UnresolvedCall();

    B68:
        UnresolvedCall();
        goto B74;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B73;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B48;
        UnresolvedCall();

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CheckEnableControl()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        PlayListWorldsController.CheckExitPlayingReleaseAnimation(/* … */);
        return Result();
    }

    public bool CheckExitPlayingReleaseAnimation()
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

    public bool CheckIntoRect(Vector2 clickScreenPosition, RectTransform targetRectTransform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B9;
        UnityEngine.RectTransform.GetWorldCorners(/* … */);
        _ = UnityEngine.Camera.main;
        if (x19 == 0) goto B9;
        if (w8 == 0) goto B10;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.RectTransformUtility.WorldToScreenPoint(/* … */);
        _ = UnityEngine.Camera.main;
        // cmp w8, #2
        if (ArmCondition.LS) goto B10;
        UnityEngine.RectTransformUtility.WorldToScreenPoint(/* … */);
        // fcmp s9, s0
        // fcmp s8, s11
        // fcmp s8, s1
        return Result();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void ClickWorld(PointerEventData e)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B149;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B149:
        if ((w8 & (1UL << 0)) != 0) goto B84;
        PlayListWorldsController.CheckExitPlayingReleaseAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B84;
        if (x20 == 0) goto B188;
        PlayListWorldsController.GetLocalPosition(/* … */);
        if (w8 == 0) goto B169;
        if (x22 != 0) goto B172;
        goto B9;

    B169:
        UnresolvedCall();
        if (x22 != 0) goto B172;

    B9:
        if (w9 != 0) goto B171;
        UnresolvedCall();

    B171:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B172:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B188;
        if (x9 == 0) goto B153;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B153:
        UnresolvedCall();
        goto B173;

    B18:

    B173:
        CallIndirect(x9);

    B174:
        if (x23 == 0) goto B85;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B75;
        if (x23 == 0) goto B86;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if (x0 == 0) goto B88;
        if (x8 == 0) goto B87;
        if ((w9 & (1UL << 0)) == 0) goto B49;
        if (x26 == 0) goto B93;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x0 == 0) goto B92;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        PlayListWorldsController.CheckIntoRect(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        if (x8 == 0) goto B187;
        if (x26 == 0) goto B186;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        if (x0 == 0) goto B97;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        PlayListWorldsController.CheckIntoRect(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B70;

    B49:
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B89;
        _ = MasterAreaModel.IsOutOfRing;
        if ((w0 & (1UL << 0)) == 0) goto B55;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B95;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B94;
        _ = UnityEngine.Transform.localPosition;
        goto B164;

    B55:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B96;
        _ = UnityEngine.Transform.localPosition;

    B164:
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B91;
        _ = UnityEngine.Transform.localScale;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B174;
        if (x8 == 0) goto B75;
        CallIndirect(x9);
        goto B75;

    B66:
        if (x8 == 0) goto B102;
        if (x8 == 0) goto B103;
        if (x8 != 0) goto B73;
        UnresolvedCall();
        goto B107;

    B70:
        if (x8 == 0) goto B104;
        if (x8 == 0) goto B105;
        if (x8 == 0) goto B106;

    B73:
        if (x0 == 0) goto B75;
        UnityEngine.Events.UnityEvent.Invoke(/* … */);

    B75:
        if (x20 == 0) goto B83;

    B76:
        if (x9 == 0) goto B80;

    B78:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B81;
        if (ArmCondition.NE) goto B78;

    B80:
        UnresolvedCall();
        goto B82;

    B81:

    B82:
        CallIndirect(x8);

    B83:
        if (x19 != 0) goto B101;

    B84:
        return;

    B85:
        UnresolvedCall();
        goto B107;

    B86:
        UnresolvedCall();
        goto B107;

    B87:
        UnresolvedCall();
        goto B107;

    B88:
        UnresolvedCall();
        goto B107;

    B89:
        UnresolvedCall();
        goto B107;

    B90:
        UnresolvedCall();
        goto B107;

    B91:
        UnresolvedCall();
        goto B107;

    B92:
        UnresolvedCall();
        goto B107;

    B93:
        UnresolvedCall();
        goto B107;

    B94:
        UnresolvedCall();
        goto B107;

    B95:
        UnresolvedCall();
        goto B107;

    B96:
        UnresolvedCall();
        goto B107;

    B97:
        UnresolvedCall();
        goto B107;

    B186:
        UnresolvedCall();
        goto B107;

    B187:
        UnresolvedCall();
        goto B107;

    B188:
        UnresolvedCall();

    B101:
        UnresolvedCall();

    B102:
        UnresolvedCall();
        goto B107;

    B103:
        UnresolvedCall();
        goto B107;

    B104:
        UnresolvedCall();
        goto B107;

    B105:
        UnresolvedCall();
        goto B107;

    B106:
        UnresolvedCall();

    B107:
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;
        goto B144;

    B144:
        // cmp w1, #1
        if (ArmCondition.NE) goto B148;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B76;
        goto B83;

    B148:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DeactivateAllGroupArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        PlayListWorldCell.SetActiveAreaGroup(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DecideByIndex(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B21;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B20:
        if (x21 != 0) goto B8;
        goto B15;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B22:
        UnresolvedCall();
        if (x21 == 0) goto B15;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B15;

    B23:
        return;

    B14:
        CallIndirect(x8);
        if (w0 == 0) goto B23;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    private UniTask DecideWorld(int index, float t = 0)
    {
        // Async MoveNext: 1396 bytes, 82 blocks, 35 conditional branches.
        // Async call: Sekai.PlayListWorldsController.CheckExitPlayingReleaseAnimation x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Generated implementations: 2, 1408 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void DisableTap()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void Drag(PointerGestureData gestureData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        UnresolvedCall();

    B45:
        // cmp w8, #1
        if (ArmCondition.NE) goto B66;
        if (x20 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (w9 == 0) goto B43;
        PlayListWorldsController.GetLocalPosition(/* … */);
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.up;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        // fcmp s0, s2
        if (ArmCondition.MI) goto B16;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();

    B16:
        // fcmp s8, #0.0
        // fcmp s0, s1
        if (ArmCondition.EQ) goto B48;
        if (w8 == 0) goto B40;

    B48:
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B33;

    B21:
        if (x0 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B62;
        if (w8 == 0) goto B63;

    B59:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;

    B60:
        if (x0 != 0) goto B31;
        goto B42;

    B62:
        UnresolvedCall();
        if (w8 != 0) goto B59;

    B63:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B60;

    B64:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (x0 == 0) goto B42;

    B31:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B42;
        PlayListWorldCell.SetActiveAreaGroup(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w20, w0
        if (ArmCondition.LT) goto B21;

    B33:

    B34:
        // fcmp s1, s3
        // fcmp s1, s2
        // fcmp s0, s1
        if (ArmCondition.LE) goto B36;
        goto B38;

    B36:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B39;

    B38:

    B39:
        PlayListWorldsController.CalcCellPosions(/* … */);

    B40:

    B66:
        return;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
    }

    public void DragEnd()
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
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
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        // fcmp s8, s0
        if (ArmCondition.LS) goto B12;
        if (x0 == 0) goto B24;
        goto B14;

    B12:
        if (x0 == 0) goto B24;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B27;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B27:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void DragStart(PointerEventData gestureData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B20;

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (x20 != 0) goto B8;
        goto B15;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (x20 == 0) goto B15;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B15;
        goto B18;

    B14:
        CallIndirect(x8);
        if (w0 == 0) goto B18;

    B15:
        PlayListWorldsController.CheckExitPlayingReleaseAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x0 == 0) goto B18;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B18:
        return;
    }

    public void EnableTap()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    private Vector2 GetLocalPosition(Vector2 screenPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = UnityEngine.Camera.main;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        return Result();
    }

    public void HideWorlds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        _ = PlayListWorldCell.CachedCanvasGroup;
        if (x0 == 0) goto B15;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void InitializeWorld()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        PlayListWorldsController.DeactivateAllGroupArea(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B8:
        goto B12;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B16;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void Next()
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        PlayListWorldsController.CheckExitPlayingReleaseAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (w8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B29:
        if (x20 != 0) goto B10;
        goto B17;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B31:
        UnresolvedCall();
        if (x20 == 0) goto B17;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B17;

    B32:
        return;

    B16:
        CallIndirect(x8);
        if (w0 == 0) goto B32;

    B17:
        if (ArmCondition.PL) goto B20;
        if (x9 == 0) goto B25;

    B20:
        PlayListWorldsController.DeactivateAllGroupArea(/* … */);
        if (x0 == 0) goto B25;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B25:
        UnresolvedCall();
    }

    private void OnClickWorldCell(PlayListWorldCell cell)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void Prev()
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        PlayListWorldsController.CheckExitPlayingReleaseAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (w8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B29:
        if (x20 != 0) goto B10;
        goto B17;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B31:
        UnresolvedCall();
        if (x20 == 0) goto B17;

    B10:
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B17;

    B32:
        return;

    B16:
        CallIndirect(x8);
        if (w0 == 0) goto B32;

    B17:
        if (x9 == 0) goto B25;
        if (ArmCondition.LT) goto B20;

    B20:
        PlayListWorldsController.DeactivateAllGroupArea(/* … */);
        if (x0 == 0) goto B25;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B25:
        UnresolvedCall();
    }

    private float RotateAngle(float angle)
    {
        // fcmp s0, s1
        if (ArmCondition.LE) goto B2;
        goto B4;

    B2:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B5;

    B4:

    B5:
        return Result();
    }

    public void SelectByAreaId(int areaId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B35;

    B33:
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B34:
        if (x21 != 0) goto B8;
        goto B15;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B36:
        UnresolvedCall();
        if (x21 == 0) goto B15;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B15;

    B37:
        return;

    B14:
        CallIndirect(x8);
        if (w0 == 0) goto B37;

    B15:
        if (x0 == 0) goto B31;

    B38:
        // cmp w21, w8
        if (ArmCondition.GE) goto B24;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        _ = MasterAreaModel.Id;
        // cmp w0, w20
        if (ArmCondition.EQ) goto B40;
        if (x0 != 0) goto B38;

    B31:
        UnresolvedCall();

    B24:

    B40:
        // cmp w8, w21
        if (ArmCondition.EQ) goto B37;
        if (x0 == 0) goto B31;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

    private void SelectByIndex(int index, float time = 0.1, bool invokeDecide = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, w21
        if (ArmCondition.EQ) goto B28;
        if (w8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B24:
        if (x22 != 0) goto B9;
        goto B16;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B26:
        UnresolvedCall();
        if (x22 == 0) goto B16;

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B16;
        goto B28;

    B15:
        CallIndirect(x8);
        if (w0 == 0) goto B28;

    B16:
        if (x0 == 0) goto B21;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        return;

    B21:
        UnresolvedCall();
    }

    public UniTask SelectByIndexAsync(int index, float time = 0.1, bool invokeDecide = true)
    {
        // Async MoveNext: 1328 bytes, 81 blocks, 34 conditional branches.
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask SelectWorld(int index, CancellationToken ct, float t = 0, bool invokeDecide = true)
    {
        // Async MoveNext: 1320 bytes, 76 blocks, 33 conditional branches.
        // Async call: Sekai.PlayListWorldsController.CheckExitPlayingReleaseAnimation x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Generated implementations: 2, 1332 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(int currentAreaId, Action<PlayListWorldCell> onClickCell, Action<PlayListWorldCell> onSelectedCell, Action<PlayListWorldCell, int> onSelectGroupArea, RectTransform rect, AreaTimeType areaTimeType)
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B469;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B469:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B236;
        if (w8 != 0) goto B470;
        UnresolvedCall();

    B470:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B236;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B528;
        UnresolvedCall();

    B528:
        AreaUtility.GetAvailableAreaOf(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B237;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B471;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B471:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MasterAreaModel>(/* … */);
        if (x22 == 0) goto B209;
        _ = MasterAreaModel.IsCenterOfRing;
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if (x25 == 0) goto B219;
        UnresolvedCall();
        goto B8;

    B18:
        _ = MasterAreaModel.IsOutOfRing;
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if (x0 == 0) goto B224;
        UnresolvedCall();
        goto B8;

    B21:
        if (x21 == 0) goto B225;
        UnresolvedCall();
        goto B8;

    B23:

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B238;
        // cmp w19, #6
        if (ArmCondition.EQ) goto B27;
        if (w19 != 0) goto B208;

    B27:
        if (x8 != 0) goto B507;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B507:
        if (x8 != 0) goto B31;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        if (x8 != 0) goto B472;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B472:
        if (x0 == 0) goto B239;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B240;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B241;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w19, w0
        if (ArmCondition.GE) goto B37;
        if (x8 == 0) goto B255;
        if (x9 == 0) goto B256;
        // cmp w19, w8
        if (ArmCondition.GE) goto B37;

    B476:
        if (x20 == 0) goto B228;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B229;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x28 == 0) goto B227;
        UnresolvedCall();
        // cmp w19, w8
        if (ArmCondition.LT) goto B476;

    B37:
        if (x8 == 0) goto B242;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w19, w0
        if (ArmCondition.GE) goto B481;
        if (x0 == 0) goto B501;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B479;
        UnresolvedCall();

    B479:
        UnresolvedCall();
        if (x20 == 0) goto B221;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B222;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x28 == 0) goto B220;
        UnresolvedCall();
        goto B51;

    B62:

    B480:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B258;
        // cmp w19, #0xd
        if (ArmCondition.EQ) goto B481;
        if (w19 != 0) goto B208;

    B481:
        if (x0 == 0) goto B243;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B244;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B245;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w19, w0
        if (ArmCondition.GE) goto B484;
        if (x8 == 0) goto B259;
        if (x25 == 0) goto B260;
        // cmp w19, w8
        if (ArmCondition.GE) goto B484;

    B482:
        if (x20 == 0) goto B232;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B234;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B231;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B233;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B230;
        _ = UnityEngine.Transform.localScale;
        if (w8 != 0) goto B512;
        UnresolvedCall();

    B512:
        PlayListWorldCell.SetScale(/* … */);
        if (x0 == 0) goto B235;
        UnresolvedCall();
        // cmp w19, w8
        if (ArmCondition.LT) goto B482;

    B484:
        if (x0 == 0) goto B246;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B247;
        UnityEngine.GameObject.SetActive(/* … */);
        PlayListWorldsController.SetupAreas(/* … */);
        PlayListWorldsController.SetupAreas(/* … */);
        PlayListWorldsController.SetupAreas(/* … */);
        if (x21 == 0) goto B248;

    B89:
        if (x0 == 0) goto B210;
        // cmp w9, w8
        if (ArmCondition.GE) goto B513;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B213;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B94;
        UnresolvedCall();

    B94:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B214;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B89;

    B513:
        if (x26 == 0) goto B249;

    B97:
        if (x0 == 0) goto B211;
        // cmp w9, w8
        if (ArmCondition.GE) goto B104;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B215;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B102;
        UnresolvedCall();

    B102:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B216;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B97;

    B104:
        if (x25 == 0) goto B250;

    B105:
        if (x0 == 0) goto B212;
        // cmp w9, w8
        if (ArmCondition.GE) goto B112;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B217;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B110;
        UnresolvedCall();

    B110:
        UnityEngine.Object.Destroy(/* … */);
        if (x0 == 0) goto B218;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        goto B105;

    B112:
        if (x19 != 0) goto B114;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B263;

    B114:
        UnresolvedCall();
        if (w0 == 0) goto B117;
        // cmp w2, #1
        if (ArmCondition.LT) goto B118;
        System.Array.Clear(/* … */);
        goto B118;

    B117:

    B118:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B251;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x25 == 0) goto B516;

    B121:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B515;
        if ((w9 & (1UL << 0)) != 0) goto B489;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B126;
        goto B127;

    B489:
        if ((w9 & (1UL << 0)) != 0) goto B127;

    B126:
        UnresolvedCall();

    B127:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B121;

    B515:
        goto B131;

    B516:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B264;

    B131:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B252;
        // cmp w19, #0x1c
        if (ArmCondition.EQ) goto B478;
        if (w19 != 0) goto B208;

    B478:
        if (x0 == 0) goto B253;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x25 == 0) goto B145;

    B137:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B144;
        if ((w9 & (1UL << 0)) != 0) goto B493;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B142;
        goto B143;

    B493:
        if ((w9 & (1UL << 0)) != 0) goto B143;

    B142:
        UnresolvedCall();

    B143:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B137;

    B144:
        goto B147;

    B145:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B272;

    B147:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B254;
        // cmp w19, #0x1f
        if (ArmCondition.EQ) goto B150;
        if (w19 != 0) goto B208;

    B150:
        if (x0 == 0) goto B261;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x25 == 0) goto B161;

    B153:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B160;
        if ((w9 & (1UL << 0)) != 0) goto B494;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B158;
        goto B159;

    B494:
        if ((w9 & (1UL << 0)) != 0) goto B159;

    B158:
        UnresolvedCall();

    B159:
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B153;

    B160:
        goto B163;

    B161:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B279;

    B163:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B262;
        // cmp w19, #0x22
        if (ArmCondition.EQ) goto B166;
        if (w19 != 0) goto B208;

    B166:
        if (x0 == 0) goto B269;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B270;
        if (w9 == 0) goto B170;
        // cmp w20, w9
        goto B171;

    B170:
        UnresolvedCall();
        // cmp w20, w9
        if (x0 == 0) goto B285;

    B171:
        if (w10 == 0) goto B173;
        // cmp w20, w9
        goto B174;

    B173:
        UnresolvedCall();
        // cmp w20, w8
        if (x0 == 0) goto B286;

    B174:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B175:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B184;
        if ((w9 & (1UL << 0)) != 0) goto B495;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B180;
        goto B181;

    B495:
        if ((w9 & (1UL << 0)) != 0) goto B181;

    B180:
        UnresolvedCall();

    B181:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B223;
        if (x24 == 0) goto B223;
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        PlayListWorldCell.AdjustHereIconHeight(/* … */);
        goto B175;

    B184:

    B185:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B271;
        // cmp w19, #0x29
        if (ArmCondition.EQ) goto B188;
        if (w19 != 0) goto B208;

    B188:
        if (x0 == 0) goto B277;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B190:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B199;
        if ((w9 & (1UL << 0)) != 0) goto B497;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B195;
        goto B196;

    B497:
        if ((w9 & (1UL << 0)) != 0) goto B196;

    B195:
        UnresolvedCall();

    B196:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B226;
        if (x23 == 0) goto B226;
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        PlayListWorldCell.AdjustHereIconHeight(/* … */);
        goto B190;

    B199:

    B200:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B278;
        // cmp w19, #0x2c
        if (ArmCondition.EQ) goto B522;
        if (w19 != 0) goto B208;

    B522:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x8 == 0) goto B284;
        // cmp w8, w0
        // ccmn w0, #1, #4, gt
        if ((w8 & (1UL << 0)) != 0) goto B500;
        UnresolvedCall();

    B500:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B207:
        PlayListWorldsController.InitializeWorld(/* … */);

    B208:
        return;

    B209:
        UnresolvedCall();
        goto B467;

    B210:
        UnresolvedCall();
        goto B467;

    B211:
        UnresolvedCall();
        goto B467;

    B212:
        UnresolvedCall();
        goto B467;

    B213:
        UnresolvedCall();
        goto B467;

    B214:
        UnresolvedCall();
        goto B467;

    B215:
        UnresolvedCall();
        goto B467;

    B216:
        UnresolvedCall();
        goto B467;

    B217:
        UnresolvedCall();
        goto B467;

    B218:
        UnresolvedCall();
        goto B467;

    B219:
        UnresolvedCall();
        goto B467;

    B220:
        UnresolvedCall();
        goto B467;

    B221:
        UnresolvedCall();
        goto B467;

    B222:
        UnresolvedCall();
        goto B467;

    B223:
        UnresolvedCall();
        goto B467;

    B224:
        UnresolvedCall();
        goto B467;

    B225:
        UnresolvedCall();
        goto B467;

    B226:
        UnresolvedCall();
        goto B467;

    B227:
        UnresolvedCall();
        goto B467;

    B228:
        UnresolvedCall();
        goto B467;

    B229:
        UnresolvedCall();
        goto B467;

    B230:
        UnresolvedCall();
        goto B467;

    B231:
        UnresolvedCall();
        goto B467;

    B232:
        UnresolvedCall();
        goto B467;

    B233:
        UnresolvedCall();
        goto B467;

    B234:
        UnresolvedCall();
        goto B467;

    B235:
        UnresolvedCall();
        goto B467;

    B236:
        UnresolvedCall();

    B237:
        UnresolvedCall();
        goto B467;

    B238:
        UnresolvedCall();
        goto B467;

    B239:
        UnresolvedCall();
        goto B467;

    B240:
        UnresolvedCall();
        goto B467;

    B241:
        UnresolvedCall();
        goto B467;

    B242:
        UnresolvedCall();
        goto B467;

    B243:
        UnresolvedCall();
        goto B467;

    B244:
        UnresolvedCall();
        goto B467;

    B245:
        UnresolvedCall();
        goto B467;

    B246:
        UnresolvedCall();
        goto B467;

    B247:
        UnresolvedCall();
        goto B467;

    B248:
        UnresolvedCall();
        goto B467;

    B249:
        UnresolvedCall();
        goto B467;

    B250:
        UnresolvedCall();
        goto B467;

    B251:
        UnresolvedCall();
        goto B467;

    B252:
        UnresolvedCall();
        goto B467;

    B253:
        UnresolvedCall();
        goto B467;

    B254:
        UnresolvedCall();
        goto B467;

    B255:
        UnresolvedCall();
        goto B467;

    B256:
        UnresolvedCall();
        goto B467;

    B501:
        UnresolvedCall();
        goto B467;

    B258:
        UnresolvedCall();
        goto B467;

    B259:
        UnresolvedCall();
        goto B467;

    B260:
        UnresolvedCall();
        goto B467;

    B261:
        UnresolvedCall();
        goto B467;

    B262:
        UnresolvedCall();
        goto B467;

    B263:
        UnresolvedCall();
        goto B467;

    B264:
        if ((w8 & (1UL << 0)) != 0) goto B266;
        UnresolvedCall();

    B266:
        if ((w8 & (1UL << 0)) != 0) goto B268;
        UnresolvedCall();

    B268:
        UnresolvedCall();
        UnresolvedCall();
        goto B467;

    B269:
        UnresolvedCall();
        goto B467;

    B270:
        UnresolvedCall();
        goto B467;

    B271:
        UnresolvedCall();
        goto B467;

    B272:
        if ((w8 & (1UL << 0)) != 0) goto B274;
        UnresolvedCall();

    B274:
        if ((w8 & (1UL << 0)) != 0) goto B276;
        UnresolvedCall();

    B276:
        UnresolvedCall();
        UnresolvedCall();
        goto B467;

    B277:
        UnresolvedCall();
        goto B467;

    B278:
        UnresolvedCall();
        goto B467;

    B279:
        if ((w8 & (1UL << 0)) != 0) goto B281;
        UnresolvedCall();

    B281:
        if ((w8 & (1UL << 0)) != 0) goto B283;
        UnresolvedCall();

    B283:
        UnresolvedCall();
        UnresolvedCall();
        goto B467;

    B284:
        UnresolvedCall();
        goto B467;

    B285:
        UnresolvedCall();
        goto B467;

    B286:
        UnresolvedCall();
        goto B467;
        goto B399;
        goto B418;
        goto B445;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B399;
        goto B454;
        goto B454;
        goto B454;
        goto B399;
        goto B418;
        goto B454;
        goto B454;
        goto B418;
        goto B454;
        goto B445;
        goto B454;
        goto B454;
        goto B445;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B503;

    B503:
        goto B461;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B387;
        goto B387;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B399;
        goto B399;
        goto B405;
        goto B405;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B387;
        goto B387;

    B387:
        // cmp w28, #1
        if (ArmCondition.NE) goto B390;
        UnresolvedCall();
        UnresolvedCall();
        goto B200;

    B390:
        UnresolvedCall();
        goto B461;
        goto B418;
        goto B454;
        goto B418;
        goto B450;
        goto B450;
        goto B456;
        goto B456;
        goto B454;

    B399:
        // cmp w28, #1
        if (ArmCondition.NE) goto B402;
        UnresolvedCall();
        UnresolvedCall();
        goto B163;

    B402:
        UnresolvedCall();
        goto B461;
        goto B405;
        goto B405;

    B405:
        // cmp w28, #1
        if (ArmCondition.NE) goto B408;
        UnresolvedCall();
        UnresolvedCall();
        goto B185;

    B408:
        UnresolvedCall();
        goto B461;
        goto B441;
        goto B441;
        goto B441;
        goto B441;
        goto B441;
        goto B454;
        goto B445;
        goto B445;
        goto B441;

    B418:
        // cmp w28, #1
        if (ArmCondition.NE) goto B421;
        UnresolvedCall();
        UnresolvedCall();
        goto B147;

    B421:
        UnresolvedCall();
        goto B461;
        goto B456;
        goto B450;
        goto B456;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B454;
        goto B441;

    B441:
        // cmp w28, #1
        if (ArmCondition.NE) goto B504;
        UnresolvedCall();
        UnresolvedCall();
        goto B480;

    B504:
        UnresolvedCall();
        goto B461;

    B445:
        // cmp w28, #1
        if (ArmCondition.NE) goto B448;
        UnresolvedCall();
        UnresolvedCall();
        goto B131;

    B448:
        UnresolvedCall();
        goto B461;
        goto B456;

    B450:
        goto B457;
        goto B456;
        goto B454;
        goto B454;

    B454:
        goto B461;
        goto B456;

    B456:

    B457:
        // cmp w28, #1
        if (ArmCondition.NE) goto B460;
        UnresolvedCall();
        UnresolvedCall();
        goto B24;

    B460:
        UnresolvedCall();

    B461:
        // cmp w28, #1
        if (ArmCondition.NE) goto B468;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B466;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B465;
        UnresolvedCall();

    B465:
        CP.LogUtility.LogException(/* … */);
        goto B207;

    B466:
        UnresolvedCall();
        UnresolvedCall();

    B467:
        UnresolvedCall();

    B468:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupAreaName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        PlayListWorldCell.SetupAreaName(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupAreas(int currentAreaId, Action<PlayListWorldCell> onClickCell, List<MasterAreaModel> areas, List<PlayListWorldCell> targetCellList)
    {
        // Generated implementations: 3, 212 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B66;
        UnresolvedCall();
        if (x22 == 0) goto B66;
        // cmp w8, #1
        if (x23 == 0) goto B62;
        if (ArmCondition.LT) goto B63;
        goto B68;

    B7:
        // cmp w24, w8
        if (ArmCondition.GE) goto B63;

    B68:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x28 == 0) goto B66;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B66;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B66;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B66;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B66;
        UnityEngine.GameObject.SetActive(/* … */);

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B66;
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        _ = MasterAreaModel.Id;
        if (x21 == 0) goto B66;
        MasterDataManager.GetMasterAreaPlaylistByAreaId(/* … */);
        if (x20 == 0) goto B66;
        if (x21 == 0) goto B66;
        _ = MasterAreaModel.Id;
        if (x20 == 0) goto B66;
        AreaController.GetUserArea(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        _ = MasterAreaModel.ReleaseConditionId;
        if (x22 == 0) goto B66;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        UnresolvedCall();
        CallConstructor<PlayListWorldCell.Data>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B66;
        PlayListWorldCell.Setup(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B66;
        _ = MasterAreaModel.IsOutOfRing;
        if (w0 == 0) goto B74;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);

    B74:
        if (x20 == 0) goto B66;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x25 == 0) goto B66;
        if (x21 != 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        if (x20 == 0) goto B66;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B66;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        _ = MasterAreaModel.IsOutOfRing;
        if (w0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B66;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B66;
        UnityEngine.Transform.set_parent(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B66;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        if (x0 == 0) goto B66;
        UnityEngine.Transform.set_localPosition(/* … */);

    B45:
        if (x0 == 0) goto B66;
        _ = MasterAreaModel.Id;
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        _ = MasterAreaModel.Id;
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
        AreaUtility.GetGroupAreas(/* … */);
        if (x20 == 0) goto B66;
        if (x21 != 0) goto B83;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B83:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B66;
        // cmp w28, w19
        _ = MasterAreaModel.IsOutOfRing;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B66;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B66;
        _ = MasterAreaModel.IsCollaborationRealityWorld;
        if (w0 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B66;
        PlayListWorldCell.SetHereIconRealityCollaboWorld(/* … */);

    B58:
        if (x0 == 0) goto B66;
        _ = MasterAreaModel.Id;
        if (x8 == 0) goto B66;
        // cmp w0, w8
        if (ArmCondition.NE) goto B7;
        goto B7;

    B62:
        if (ArmCondition.GE) goto B64;

    B63:
        return;

    B64:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B66;
        UnresolvedCall();

    B66:
        UnresolvedCall();
    }

    public void ShowWorlds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B14;
        PlayListWorldCell.SetupAreaName(/* … */);
        PlayListWorldCell.Show(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SwitchBalloonWorldCells()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LT) goto B55;
        if (x20 == 0) goto B11;
        if (x1 == 0) goto B17;

    B5:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;

    B77:
        if (x9 == 0) goto B78;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B8;

    B78:
        UnresolvedCall();
        goto B79;

    B11:
        if (x8 == 0) goto B56;
        if ((w8 & (1UL << 0)) == 0) goto B57;

    B13:
        if (w8 == 0) goto B58;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (x1 != 0) goto B5;

    B17:
        if (x8 == 0) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B19:
        if (w8 == 0) goto B62;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B77;

    B23:
        UnresolvedCall();

    B24:

    B79:
        CallIndirect(x9);

    B26:
        if (x20 == 0) goto B64;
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
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x20 == 0) goto B65;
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
        if (x0 == 0) goto B66;
        PlayListWorldCell.SwitchBalloon(/* … */);
        goto B26;

    B43:
        if (x21 == 0) goto B51;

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
        if (x20 != 0) goto B68;
        // cmp w22, #7
        if (ArmCondition.EQ) goto B54;
        if (w22 != 0) goto B55;

    B54:

    B55:
        return;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B57:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B58:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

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
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B44;
        goto B51;

    B76:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private float Trans360(float origin)
    {
        // fcmp s0, s2
        // fcmp s0, #0.0
        return Result();
    }

    public void Transition(int areaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B40:
        PlayListWorldCell.Hide(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B19;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B18;
        _ = MasterAreaModel.Id;
        // cmp w0, w19
        if (ArmCondition.NE) goto B40;
        PlayListWorldCell.Hide(/* … */);
        goto B5;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
        goto B21;

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Update()
    {
        if (x8 == 0) goto B8;
        // cmp w8, #4
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.PlayListWorldsController.SwitchBalloonWorldCells);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private UniTask WaitAndActivateAreaGroup(PlayListWorldCell cell, CancellationToken ct)
    {
        // Async MoveNext: 1500 bytes, 100 blocks, 38 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AreaUtility.IsExistAvailableGroupArea x1
        // Async call: Sekai.MasterAreaModel.get_GroupId x1
        // Async call: Sekai.PlayListWorldCell.SetActiveAreaGroup x1
        // Async call: Sekai.PlayListWorldsController.<>c__DisplayClass63_0..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 1712 bytes total.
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

    public int get_CurrentIndex()
    {
        return Result();
    }

    public Transform get_OutOfRingAreaTransform()
    {
        return Result();
    }

}
