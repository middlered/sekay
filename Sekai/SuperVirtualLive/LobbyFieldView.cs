// Sekai.SuperVirtualLive.LobbyFieldView
namespace Sekai.SuperVirtualLive;

class LobbyFieldView
{
    public LobbyFieldView()
    {
        TailCall(Sekai.Multiplay.VirtualLiveLobbyFieldView..ctor);
    }

    private void CheckInvaildSwings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B31;
        if (x9 == 0) goto B30;
        goto B9;

    B5:
        if (x8 == 0) goto B30;

    B6:
        // cmp w20, w9
        if (ArmCondition.HS) goto B32;

    B8:
        if (x9 == 0) goto B30;

    B9:
        // cmp w20, w10
        if (ArmCondition.GE) goto B31;
        if (x22 == 0) goto B30;
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;
        if ((w9 & (1UL << 0)) != 0) goto B6;
        if (w8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B15:
        if (w8 == 0) goto B20;

    B16:
        if (x0 != 0) goto B21;
        goto B30;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B20:
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B21:
        SuperVirtualLive.PlayerManager.IsExistSittingSwingPlayer(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B30;
        // cmp w20, w9
        if (ArmCondition.HS) goto B32;
        _ = UnityEngine.Time.deltaTime;
        if (x8 == 0) goto B30;
        // cmp w20, w9
        if (ArmCondition.HS) goto B32;
        // fcmp s0, s8
        if (ArmCondition.LE) goto B8;
        // cmp w9, #1
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        if (x8 != 0) goto B6;

    B30:
        UnresolvedCall();

    B31:
        return;

    B32:
        UnresolvedCall();
    }

    private bool IsTimeFountains(int currentSec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w9, w8
        return Result();
    }

    public bool JudgeSongAreaEnter(Transform target)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x20 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B11;
        // fcmp s0, s1
        return Result();

    B11:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Multiplay.VirtualLiveLobbyFieldViewBase.OnExit(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B4:
        if (x8 != 0) goto B9;
        goto B14;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B7:
        if (x0 == 0) goto B16;
        SuperVirtualLive.LobbyMonitor.OnExit(/* … */);
        if (x8 == 0) goto B14;

    B9:

    B10:
        // cmp w20, w9
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B16;
        SuperVirtualLive.LobbyShineTileAnimation.Stop(/* … */);
        if (x8 != 0) goto B10;

    B16:
        UnresolvedCall();

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.Stop(/* … */);
        TailCall(UnityEngine.Behaviour.set_enabled);
    }

    private void PlaySEFountainLoop()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B28;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TimeUtility.ExtractTimestampSec(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        if (x8 != 0) goto B19;
        goto B28;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B28;

    B19:
        if (w9 == 0) goto B29;
        if (x8 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        goto B31;

    B25:

    B31:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B28;
        // cmp w8, w25
        SoundManager.PlayVirtualLive3DSE(/* … */);
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    private void PlayShineTileAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B10;
        // cmp w8, w10
        if (ArmCondition.LT) goto B5;

    B5:
        // cmp w8, w10
        if (ArmCondition.GE) goto B9;
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        TailCall(Sekai.SuperVirtualLive.LobbyShineTileAnimation.Start);

    B9:
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveBootData bootData, LobbyCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B51:
        Multiplay.VirtualLiveLobbyFieldView.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TimeUtility.ExtractTimestampSec(/* … */);
        TimeUtility.ExtractTimestampMinute(/* … */);
        TimeUtility.ExtractTimestampHour(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        // cmp w9, w8
        SuperVirtualLive.LobbyFieldView.UpdateTimedFountains(/* … */);
        SuperVirtualLive.LobbyFieldView.UpdateClockHands(/* … */);
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B23;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B20:
        if (x20 == 0) goto B38;
        if (x0 == 0) goto B38;
        SuperVirtualLive.LobbyMonitor.Setup(/* … */);

    B23:
        SuperVirtualLive.LobbyFieldView.PlayShineTileAnimation(/* … */);
        UnityEngine.GameObject.Find(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B38;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;

    B63:
        UnresolvedCall();
        CallConstructor<SuperVirtualLive.LobbyBench>(/* … */);
        if (x28 == 0) goto B38;
        if (x22 == 0) goto B57;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B57:
        // cmp x24, x8
        if (ArmCondition.HS) goto B48;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B63;

    B33:
        if (x8 == 0) goto B38;

    B35:
        // cmp w22, w1
        if (ArmCondition.GE) goto B60;
        if (x0 == 0) goto B38;
        SuperVirtualLive.LobbySwing.Setup(/* … */);
        if (x8 != 0) goto B35;

    B38:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.LobbyFieldView.SetupCheerfulCarnival(/* … */);
        if (w9 == 0) goto B62;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B43;
        goto B47;

    B62:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B47;

    B43:
        if (x20 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        // cmp w8, #4
        UnityEngine.GameObject.SetActive(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupCheerfulCarnival()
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

    B2:
        if (x0 == 0) goto B90;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B90;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B90;
        if (x8 == 0) goto B90;
        // cmp w8, #3
        if (ArmCondition.NE) goto B89;
        if ((w8 & (1UL << 0)) != 0) goto B133;
        UnresolvedCall();

    B133:
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B90;
        _ = SuperVirtualLive.RoomBase.MyPlayerIsPurePrivateRoomMember;
        if ((w0 & (1UL << 0)) != 0) goto B89;
        if (x8 == 0) goto B90;
        EventUtility.TryCheerfulCarnivalEventFromVirtualLive(/* … */);
        if (w0 == 0) goto B89;
        if (x0 == 0) goto B90;
        EventUtility.GetOwnCheerfulCarnivalTeamId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B134;
        UnresolvedCall();

    B134:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B44;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        MasterDataManager.GetCheerfulCarnivalTeam(/* … */);
        if (x0 == 0) goto B90;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if ((w9 & (1UL << 0)) != 0) goto B135;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B135:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B91;
        if ((w9 & (1UL << 0)) != 0) goto B136;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B136:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        // cmp w28, w21
        if (ArmCondition.NE) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        AssetBundleNames.GetVirtualLiveEventTeamFlagBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B93;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        AssetBundleUtility.LoadGameObject(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        goto B55;

    B44:
        if (x8 == 0) goto B81;
        if ((w8 & (1UL << 0)) == 0) goto B82;

    B46:
        if (w8 == 0) goto B83;

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        CP.LogUtility.LogError(/* … */);
        goto B89;

    B81:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B82:
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B83:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B48;
        goto B49;

    B52:
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        CP.LogUtility.LogError(/* … */);

    B55:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B56:
        EventUtility.IsAvailableTeamChange(/* … */);
        if (x0 == 0) goto B90;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B90;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B90;
        if (w9 != 0) goto B141;
        UnresolvedCall();

    B141:
        TimeUtility.IsPassedCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B89;
        if (x8 == 0) goto B90;
        UnresolvedCall();
        if (w0 == 0) goto B89;
        if (x8 == 0) goto B90;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B88;
        if ((w9 & (1UL << 0)) != 0) goto B142;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B71;
        goto B72;

    B142:
        if ((w9 & (1UL << 0)) != 0) goto B72;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B92;
        // cmp w8, w21
        if (ArmCondition.NE) goto B66;
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        AssetBundleNames.GetVirtualLiveEventWinObjectBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B94;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B85;
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        AssetBundleUtility.LoadGameObject(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        goto B88;

    B85:
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        CP.LogUtility.LogError(/* … */);

    B88:
        UnresolvedCall();

    B89:
        return;

    B90:
        UnresolvedCall();

    B91:
        UnresolvedCall();
        goto B95;

    B92:
        UnresolvedCall();
        goto B95;

    B93:
        UnresolvedCall();
        goto B95;

    B94:
        UnresolvedCall();

    B95:
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B127;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B119;
        goto B119;

    B119:
        // cmp w1, #1
        if (ArmCondition.NE) goto B122;
        UnresolvedCall();
        UnresolvedCall();
        goto B88;

    B122:
        UnresolvedCall();
        goto B131;
        goto B127;
        goto B127;
        goto B127;
        goto B127;

    B127:
        // cmp w1, #1
        if (ArmCondition.NE) goto B130;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B56;
        UnresolvedCall();

    B130:
        UnresolvedCall();

    B131:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B59;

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
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B59;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TimeUtility.ExtractTimestampSec(/* … */);
        TimeUtility.ExtractTimestampMinute(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        // cmp w9, w8
        // cmp w10, w11
        if (ArmCondition.EQ) goto B19;
        // cmp w9, w8
        SuperVirtualLive.LobbyFieldView.UpdateTimedFountains(/* … */);

    B19:
        // cmp w8, w21
        if (ArmCondition.EQ) goto B53;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TimeUtility.ExtractTimestampHour(/* … */);
        SuperVirtualLive.LobbyFieldView.UpdateClockHands(/* … */);
        if (x8 == 0) goto B59;
        if (w9 == 0) goto B60;
        if (w9 == 0) goto B65;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B26:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 != 0) goto B34;
        goto B59;

    B65:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B31:
        if (w8 != 0) goto B53;
        goto B38;

    B33:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B59;

    B34:
        if (w9 == 0) goto B60;
        if (x0 == 0) goto B59;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B59;
        SoundManager.PlayVirtualLive3DSE(/* … */);
        if (w8 != 0) goto B53;

    B38:
        if (x8 == 0) goto B59;
        if (w9 == 0) goto B60;
        if (w9 == 0) goto B68;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B44;
        goto B53;

    B68:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B53;

    B44:
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        goto B48;

    B47:

    B48:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B59;
        if (w9 == 0) goto B60;
        if (x0 == 0) goto B59;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B59;
        SoundManager.PlayVirtualLive3DSE(/* … */);

    B53:
        if (x8 == 0) goto B59;
        // cmp w9, w10
        if (ArmCondition.GE) goto B58;
        // cmp w9, w10
        if (ArmCondition.HS) goto B60;
        if (x0 == 0) goto B59;
        SuperVirtualLive.LobbyShineTileAnimation.Update(/* … */);

    B58:
        SuperVirtualLive.LobbyFieldView.CheckInvaildSwings(/* … */);
        return;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
    }

    private void UpdateClockHands(int currentMinute, int currentHour)
    {
        if (x8 == 0) goto B11;

    B2:
        // cmp w21, w9
        if (ArmCondition.GE) goto B6;
        if (x20 == 0) goto B11;
        _ = UnityEngine.Transform.localEulerAngles;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        if (x8 != 0) goto B2;
        goto B11;

    B6:
        if (x8 == 0) goto B11;

    B8:
        // cmp w21, w9
        if (ArmCondition.GE) goto B12;
        if (x20 == 0) goto B11;
        _ = UnityEngine.Transform.localEulerAngles;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        if (x8 != 0) goto B8;

    B11:
        UnresolvedCall();

    B12:
        return;
    }

    private void UpdateTimedFountains(bool isTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if ((w20 & (1UL << 0)) == 0) goto B8;

    B4:
        // cmp w21, w9
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B26;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B4;
        goto B26;

    B8:
        // cmp w21, w9
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B26;
        UnityEngine.ParticleSystem.Play(/* … */);
        if (x8 != 0) goto B8;
        goto B26;

    B12:
        if (x8 == 0) goto B26;
        if ((w20 & (1UL << 0)) == 0) goto B19;

    B15:
        // cmp w20, w9
        if (ArmCondition.GE) goto B24;
        if (x0 == 0) goto B26;
        UnityEngine.ParticleSystem.Play(/* … */);
        if (x8 != 0) goto B15;
        goto B26;

    B19:

    B20:
        // cmp w20, w9
        if (ArmCondition.GE) goto B24;
        if (x0 == 0) goto B26;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x8 != 0) goto B20;

    B26:
        UnresolvedCall();

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        SoundManager.Stop(/* … */);
        TailCall(Sekai.SuperVirtualLive.LobbyFieldView.PlaySEFountainLoop);
    }

    public LobbyBench[] get_Benchs()
    {
        return Result();
    }

    public LobbyFloatPoint[] get_FloatPoints()
    {
        return Result();
    }

    public bool get_IsCurrentTimeFountains()
    {
        return Result();
    }

    public LobbySlide get_Slide()
    {
        return Result();
    }

    public LobbySwing[] get_Swings()
    {
        return Result();
    }

    private void set_Benchs(LobbyBench[] value)
    {
        TailCall(Unresolved);
    }

    private void set_IsCurrentTimeFountains(bool value)
    {
        return;
    }

}
