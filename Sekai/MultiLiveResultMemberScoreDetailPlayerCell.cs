// Sekai.MultiLiveResultMemberScoreDetailPlayerCell
namespace Sekai;

class MultiLiveResultMemberScoreDetailPlayerCell
{
    public MultiLiveResultMemberScoreDetailPlayerCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool CheckHighLight()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        // cmp w8, #0
        return Result();

    B3:
        return Result();
    }

    private void FriendButtonProcessAsync(long targetUserId)
    {
        // Async MoveNext: 1012 bytes, 67 blocks, 27 conditional branches.
        // Async call: Sekai.FriendButtonForEachStatus.Refresh x1
        // Async call: Sekai.FriendButtonForEachStatus.set_Enable x1
        // Async call: Sekai.FriendUtility.ExecuteForApprovalStatus x1
        // Async call: Sekai.FriendUtility.GetApprovalStatusTypeOf x2
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 2, 1024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public Vector2 GetPosition()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_position);

    B3:
        UnresolvedCall();
    }

    public MultiLiveResultMemberScoreDetailPlayerCell.ViewData GetViewData()
    {
        return Result();
    }

    public UniTask PlayHighlight(CancellationToken token)
    {
        // Async MoveNext: 1008 bytes, 52 blocks, 16 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOSizeDelta x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnUpdate<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x2
        // Async call: UnityEngine.Transform.get_parent x2
        // Generated implementations: 3, 1140 bytes total.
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

    public void PlayMemorialAnimation()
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
        if (x0 == 0) goto B31;
        _ = MultiLivePlayerDeckCardView.ShouldPlayMemorialAnimation;
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B31;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B16;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B9:
        if (x8 == 0) goto B16;
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B31;
        CriMoviePlayer.Deactivate(/* … */);
        if (x0 == 0) goto B31;
        CardMemorialImageCoverMoviePlayer.SetMoviePlayer(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x19 == 0) goto B31;
        CardMemorialImageCoverMoviePlayer.PlayAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        // cmp x8, #0
        UnresolvedCall();
        System.String.Format(/* … */);
        // cmp x20, #0
        UnresolvedCall();
        System.String.Format(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B20:
        if (w8 == 0) goto B29;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B31:
        UnresolvedCall();
    }

    protected void SetUpFrame(int playerFrameId, List<PlayerFramePartsLayoutItem> partsLayout)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<PlayerFrameModel>(/* … */);
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B7;
        _ = PlayerFrameModel.ExistPlayerFrame;
        if (x21 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.PlayerFrameCell.Setup);

    B7:
        UnresolvedCall();
    }

    public void Setup(MultiLiveResultMemberScoreDetailPlayerCell.ViewData data, bool disconnected, Action<long> onPushedOpenProfileButton)
    {
        // Generated implementations: 4, 900 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B217;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B217:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B80;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B6:
        // cmp x8, #0

    B7:
        if (x0 == 0) goto B81;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B82;
        MultiLivePlayerCellCommonInfo.Setup(/* … */);
        MultiLiveResultMemberScoreDetailPlayerCell.SetUpFrame(/* … */);
        if ((w22 & (1UL << 0)) == 0) goto B19;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        if (x0 == 0) goto B98;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B100;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B102;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B125;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B126;
        if ((w9 & (1UL << 0)) == 0) goto B221;
        // cmp w8, #0
        goto B222;

    B19:
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x0 == 0) goto B97;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B99;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B101;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B103;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B104;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B105;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B107;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B109;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B111;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B113;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B115;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B45;

    B31:
        if (x0 == 0) goto B127;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B128;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B36;

    B221:

    B222:
        if (x0 == 0) goto B235;
        UnityEngine.GameObject.SetActive(/* … */);

    B36:
        if (x0 == 0) goto B106;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B108;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B110;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B112;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B114;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B116;
        FillNumber.Setup(/* … */);
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B235;

    B44:
        FillNumber.SetNumber(/* … */);

    B45:
        if (x0 == 0) goto B83;
        MultiLivePlayerDeckCardView.Setup(/* … */);
        if (x8 != 0) goto B234;
        if (x8 == 0) goto B124;
        UnresolvedCall();
        CallConstructor<CardMemorialImageCoverMoviePlayer>(/* … */);
        UnresolvedCall();

    B234:
        if (x0 == 0) goto B84;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B85;
        if (x8 == 0) goto B86;
        if (x8 == 0) goto B87;
        if ((w22 & (1UL << 0)) == 0) goto B53;
        if (x8 == 0) goto B117;
        System.Int64.Parse(/* … */);
        goto B54;

    B53:

    B54:
        // cmp x23, x0
        if (x0 == 0) goto B88;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B89;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B91;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B92;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B93;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B69;
        FriendUtility.GetApprovalStatusTypeOf(/* … */);
        if (x0 == 0) goto B96;
        FriendButtonForEachStatus.Refresh(/* … */);
        if (w21 != 0) goto B66;
        if (x8 == 0) goto B96;
        if (x0 == 0) goto B96;
        // cmp w8, #0
        FriendButtonForEachStatus.set_Enable(/* … */);

    B66:
        if (x0 == 0) goto B118;
        _ = FriendButtonForEachStatus.OnClick;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B119;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);

    B69:
        if (x0 == 0) goto B94;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B95;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B77;
        if (x8 == 0) goto B120;
        if (x0 == 0) goto B121;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B122;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B123;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);

    B77:
        return;

    B78:
        if (x0 != 0) goto B44;

    B235:
        UnresolvedCall();
        goto B214;

    B79:
        UnresolvedCall();
        goto B214;

    B80:
        UnresolvedCall();
        goto B214;

    B81:
        UnresolvedCall();
        goto B214;

    B82:
        UnresolvedCall();
        goto B214;

    B83:
        UnresolvedCall();
        goto B214;

    B84:
        UnresolvedCall();
        goto B214;

    B85:
        UnresolvedCall();
        goto B214;

    B86:
        UnresolvedCall();
        goto B214;

    B87:
        UnresolvedCall();
        goto B214;

    B88:
        UnresolvedCall();
        goto B214;

    B89:
        UnresolvedCall();
        goto B214;

    B90:
        UnresolvedCall();
        goto B214;

    B91:
        UnresolvedCall();
        goto B214;

    B92:
        UnresolvedCall();
        goto B214;

    B93:
        UnresolvedCall();
        goto B214;

    B94:
        UnresolvedCall();
        goto B214;

    B95:
        UnresolvedCall();
        goto B214;

    B96:
        UnresolvedCall();
        goto B214;

    B97:
        UnresolvedCall();
        goto B214;

    B98:
        UnresolvedCall();
        goto B214;

    B99:
        UnresolvedCall();
        goto B214;

    B100:
        UnresolvedCall();
        goto B214;

    B101:
        UnresolvedCall();
        goto B214;

    B102:
        UnresolvedCall();
        goto B214;

    B103:
        UnresolvedCall();
        goto B214;

    B104:
        UnresolvedCall();
        goto B214;

    B105:
        UnresolvedCall();
        goto B214;

    B106:
        UnresolvedCall();
        goto B214;

    B107:
        UnresolvedCall();
        goto B214;

    B108:
        UnresolvedCall();
        goto B214;

    B109:
        UnresolvedCall();
        goto B214;

    B110:
        UnresolvedCall();
        goto B214;

    B111:
        UnresolvedCall();
        goto B214;

    B112:
        UnresolvedCall();
        goto B214;

    B113:
        UnresolvedCall();
        goto B214;

    B114:
        UnresolvedCall();
        goto B214;

    B115:
        UnresolvedCall();
        goto B214;

    B116:
        UnresolvedCall();
        goto B214;

    B117:
        UnresolvedCall();
        goto B214;

    B118:
        UnresolvedCall();
        goto B214;

    B119:
        UnresolvedCall();
        goto B214;

    B120:
        UnresolvedCall();
        goto B214;

    B121:
        UnresolvedCall();
        goto B214;

    B122:
        UnresolvedCall();
        goto B214;

    B123:
        UnresolvedCall();
        goto B214;

    B124:
        UnresolvedCall();
        goto B214;

    B125:
        UnresolvedCall();
        goto B214;

    B126:
        UnresolvedCall();
        goto B214;

    B127:
        UnresolvedCall();
        goto B214;

    B128:
        UnresolvedCall();
        goto B214;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;
        goto B192;

    B192:
        // cmp w1, #1
        if (ArmCondition.NE) goto B215;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B213;
        UnresolvedCall();
        if (x20 == 0) goto B212;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B197;
        UnresolvedCall();

    B197:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B212;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B212;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B212;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B212;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B212;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B212;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B212;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B212;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B212;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B212;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B212;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B212;
        UnityEngine.GameObject.SetActive(/* … */);
        CardDeckCutOutViewDataBase.CreateEmptyCardData(/* … */);
        if (x0 == 0) goto B212;
        MultiLivePlayerDeckCardView.Setup(/* … */);
        if (x0 == 0) goto B212;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        goto B77;

    B212:
        UnresolvedCall();

    B213:
        UnresolvedCall();
        UnresolvedCall();

    B214:
        UnresolvedCall();

    B215:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupEmpty(int index)
    {
        if (x0 == 0) goto B9;
        MultiLivePlayerCellCommonInfo.Empty(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
    }

    public void ShowEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B76;

    B75:
        if ((w9 & (1UL << 0)) != 0) goto B76;

    B17:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
        if (x9 == 0) goto B81;
        // cmp w10, #1
        if (ArmCondition.NE) goto B55;
        if (w9 != 0) goto B81;
        if ((w22 & (1UL << 0)) != 0) goto B28;
        if (w8 == 0) goto B35;

    B28:
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        PlayerFrameCell.HideTopCenterImage(/* … */);
        if (x0 == 0) goto B73;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B45;
        if (x0 != 0) goto B98;
        goto B73;

    B55:
        if (w9 == 0) goto B35;

    B81:
        if (x0 == 0) goto B73;
        PlayerFrameCell.HideTopCenterImage(/* … */);
        if (x8 == 0) goto B45;
        // cmp w8, #2
        if (ArmCondition.LE) goto B88;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B46;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B48;
        // cmp w8, #5
        if (ArmCondition.NE) goto B45;
        if (x0 != 0) goto B53;
        goto B73;

    B88:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B52;
        // cmp w8, #2
        if (ArmCondition.NE) goto B45;
        if (x0 != 0) goto B53;
        goto B73;

    B35:
        if (w22 == 0) goto B99;
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        PlayerFrameCell.HideTopCenterImage(/* … */);
        if (x0 == 0) goto B73;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B45;
        if (x0 == 0) goto B73;

    B98:
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        goto B44;

    B99:
        if (w8 == 0) goto B64;
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        PlayerFrameCell.HideTopCenterImage(/* … */);
        if (x0 == 0) goto B73;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B45;
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;

    B44:
        SoundManager.PlaySEOneShot(/* … */);

    B45:
        return;

    B46:
        if (x0 != 0) goto B53;
        goto B73;

    B48:
        if (x0 != 0) goto B53;
        goto B73;

    B52:
        if (x0 == 0) goto B73;

    B53:

    B54:
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B64:
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B73;
        goto B54;

    B73:
        UnresolvedCall();
    }

    public UniTask StopMemorialAnimationAsync()
    {
        // Async MoveNext: 1072 bytes, 69 blocks, 29 conditional branches.
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.Detach x1
        // Async call: Sekai.CriMoviePlayer.DisposeAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1084 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateFriendButtonStatus(FriendUtility.ApprovalStatusType status)
    {
        if (x0 == 0) goto B6;
        FriendButtonForEachStatus.Refresh(/* … */);
        if (w20 == 0) goto B3;
        return;

    B3:
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        // cmp w8, #0
        TailCall(Sekai.FriendButtonForEachStatus.set_Enable);

    B6:
        UnresolvedCall();
    }

    private Action<long> get_OnPushedOpenProfileButton()
    {
        return Result();
    }

    private void set_OnPushedOpenProfileButton(Action<long> value)
    {
        TailCall(Unresolved);
    }

}
