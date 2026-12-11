// Sekai.Core.Streaming.ResourceAdapter
namespace Sekai.Core.Streaming;

class ResourceAdapter
{
    public ResourceAdapter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private void BindCharacter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        Core.Streaming.ResourceAdapter.GetTimelineAsset(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B15;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B8:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B19;
        if (x20 == 0) goto B19;
        Core.Streaming.StreamingLivePerformanceController.SetupEffectClip(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B19;
        Core.Streaming.StreamingLivePerformanceController.SetupMeshClip(/* … */);
        _ = Core.Streaming.StreamingLivePerformanceController.IsPlaying;
        if (w0 == 0) goto B15;
        _ = Core.Streaming.StreamingLivePerformanceController.IsMCTimelinePlaying;
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B15:
        return;

    B16:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        TailCall(Sekai.Core.Streaming.CharacterManager.BindTimeline);

    B19:
        UnresolvedCall();
    }

    private Vector3 CalcCrossPoint(Vector3 startPosition, Vector3 forward, Vector3 center, float r)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        // fcmp s2, s1
        if (ArmCondition.HI) goto B9;
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B5;

    B5:

    B9:
        UnresolvedCall();
        return Result();
    }

    private Vector3 CalcItemTargetPosition(Vector3 startPosition, float minAngle, float maxAngle)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B22:
        if ((w8 & (1UL << 0)) == 0) goto B1;
        goto B11;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B1:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        goto B32;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B35;

    B34:

    B35:
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        // cmp w0, #0
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        return Result();
    }

    public Nullable<Vector3> CalcItemTargetPosition(Vector3 stageCenterPosition, Vector3 startPosition, Vector3 forward)
    {
        if ((w8 & (1UL << 0)) != 0) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B87:
        if (x0 == 0) goto B92;
        _ = Core.Streaming.StreamingLiveTargetAreaSet.HasUsableArea;
        if (w0 == 0) goto B92;
        if (x0 == 0) goto B103;
        Core.Streaming.StreamingLiveTargetAreaSet.TrySampleFacing(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B100;

    B92:
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B58;
        if ((w9 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B65;
        goto B66;

    B64:
        if ((w9 & (1UL << 0)) != 0) goto B66;

    B65:
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();

    B58:
        if ((w8 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();

    B93:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B74;
        goto B94;

    B73:
        if ((w9 & (1UL << 0)) != 0) goto B94;

    B74:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        UnresolvedCall();

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.LE) goto B39;

    B9:
        goto B84;

    B39:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B97;
        if ((w8 & (1UL << 0)) == 0) goto B102;

    B96:
        if (w8 == 0) goto B34;

    B13:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B44;
        goto B77;

    B97:
        // fcmp s12, #0.0
        if (ArmCondition.NE) goto B52;
        if ((w8 & (1UL << 0)) != 0) goto B96;
        goto B102;

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:

    B77:
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B81;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B82;

    B81:

    B82:
        UnityEngine.Random.Range(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();

    B98:
        UnresolvedCall();
        // fcmp s2, s1
        if (ArmCondition.HI) goto B99;
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B50;

    B50:

    B99:
        UnresolvedCall();

    B100:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B84:
        return Result();

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B53;
        goto B101;

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:

    B101:
        // fcmp s12, #0.0
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B96;

    B102:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B34:
        UnresolvedCall();
        goto B13;

    B103:
        UnresolvedCall();
    }

    public Vector3 CalcItemTargetPositionOtherPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B26;
        Core.Streaming.StreamingLiveTargetAreaSet.TrySample(/* … */);
        if (w0 == 0) goto B26;
        return Result();

    B26:
        if (w8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x8 != 0) goto B10;
        goto B18;

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B18;

    B10:
        if (x20 == 0) goto B18;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B18;

    B27:
        _ = UnityEngine.Transform.position;
        Core.Streaming.ResourceAdapter.CalcItemTargetPosition(/* … */);
        return Result();

    B17:
        CallIndirect(x8);
        if (x0 != 0) goto B27;

    B18:
        UnresolvedCall();
    }

    public void ChangeStageStatusAfterCacheClear(bool isChaceClear)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B17;
        if (x21 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B38;
        if (w8 == 0) goto B39;

    B36:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        goto B25;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B40:
        if (x8 == 0) goto B25;
        if (x20 == 0) goto B25;
        if (x9 == 0) goto B42;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B14;

    B42:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B19;

    B17:
        return;

    B43:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B19:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        TailCall(Sekai.Core.Streaming.StageManager.UnloadUnusedAssets);

    B25:
        UnresolvedCall();
    }

    public int[] GetCharacterIds()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.CharacterManager.GetCharacterIds);

    B3:
        UnresolvedCall();
    }

    private TimelineAsset GetTimelineAsset(StreamingLivePerformanceController livePerformanceController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        _ = Core.Streaming.StreamingLivePerformanceController.PerformancePlayableTimelineAsset;
        if (w9 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;
        goto B17;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.get_PerformancePlayableTimelineAsset);

    B17:
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.get_McPlayableTimelineAsset);

    B10:
        UnresolvedCall();
    }

    public void OnPause(LiveState currentState)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.StageSoundManager.StopBGM);

    B3:
        UnresolvedCall();
    }

    private void OnPauseMusic()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.PauseLivePenlightColor);

    B4:
        UnresolvedCall();
    }

    public void OnResume(LiveState currentState)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.StageSoundManager.StopBGM);

    B3:
        UnresolvedCall();
    }

    private void OnResumeMusic()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.ResumeLivePenlightColor);

    B4:
        UnresolvedCall();
    }

    public void PlayMusic(Nullable<int> musicSetlistIndex, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Core.Streaming.StageManager.StopTimeline(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Core.Streaming.MobAvatarManager.StopTimelineControl(/* … */);
        if (x8 == 0) goto B29;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B29;
        Core.Streaming.StageManager.PlayMusic(/* … */);
        if (x0 == 0) goto B29;
        Core.Streaming.ResourceManager.SetupTimelineBehaviour(/* … */);

    B16:
        return;

    B17:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Core.Streaming.StageManager.StopMusic(/* … */);
        if (x8 == 0) goto B38;
        CallIndirect(x9);

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B29;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B29;
        Core.Streaming.MobAvatarManager.SetPenlightColorMaps(/* … */);
        if (x8 == 0) goto B29;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x20 == 0) goto B29;
        Core.Streaming.StageManager.PlayTimeline(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    public void PlaySe(Nullable<int> seId, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B9;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B9;
        Core.Streaming.StageSoundManager.PlaySe(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void PlayTimeline(Nullable<int> timelineId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B15;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B15;
        Core.Streaming.MobAvatarManager.SetPenlightColorMaps(/* … */);

    B12:
        if (x2 == 0) goto B15;
        if (x0 == 0) goto B15;
        Core.Streaming.StageManager.PlayTimeline(/* … */);

    B5:
        return;

    B15:
        UnresolvedCall();
    }

    public void PreLoadMusic(Nullable<int> musicSetlistIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Core.Streaming.MobAvatarPenlightController.StartLivePenlightColor(/* … */);
        if (x8 == 0) goto B9;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        Core.Streaming.StageManager.PreLoadMusic(/* … */);

    B13:
        return;

    B9:
        UnresolvedCall();
    }

    public void PrepareTimeline(Nullable<int> timelineId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w21, w8
        if (ArmCondition.EQ) goto B16;

    B25:
        if (x8 == 0) goto B17;
        if (x0 != 0) goto B27;
        goto B17;

    B26:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;

    B27:
        Core.Streaming.StageManager.PrepareTimeline(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private Nullable<Vector3> ResolveItemSpawnPosition(MasterVirtualItem virtualItem, Vector3 landingPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        _ = MasterVirtualItem.EffectExpressionType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B15;
        Core.Streaming.StreamingLiveTargetAreaSet.TrySample(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B10;

    B7:
        if (x0 == 0) goto B11;
        Core.Streaming.StreamingLiveTargetAreaSet.TrySample(/* … */);
        if (w0 == 0) goto B11;

    B10:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B16;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B16;

    B15:

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public void SetMcPenlightColor(int colorId, int typeId, int groupShareUserCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w22 == 0) goto B9;
        if (x0 == 0) goto B16;
        MasterDataManager.GetSubGameCharacterPenlightColor(/* … */);
        if (x0 == 0) goto B15;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        ColorUtility.Create(/* … */);
        if (x8 != 0) goto B12;
        goto B16;

    B9:
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterPenlightColor(/* … */);
        if (x0 == 0) goto B15;
        _ = MasterPenlightColor.Color;
        if (x8 == 0) goto B16;

    B12:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.StartApplyingMcPenlightColor);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void SetPenlightTalkAggregationResult(PenlightTalkAggregationResult result)
    {
        if (x2 == 0) goto B5;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.StartApplyingPenlightTalkAggregationResult);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetPenlightTalkAggregationResultsImmediately(List<PenlightTalkAggregationResult> results)
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.ApplyPenlightTalkAggregationResultsImmediately);

    B4:
        UnresolvedCall();
    }

    public void Setup(ResourceManager resourceManager)
    {
        TailCall(Unresolved);
    }

    public void SpawnOtherPlayerPenlightTalkStamp(int colorId, Transform cameraTransform, PlayerView playerView, GyroCamera gyroCamera)
    {
        if (x3 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Core.Streaming.PlayerActionManager.SpawnPenlightTalkStamp);

    B7:
        UnresolvedCall();
    }

    public void SpawnOtherPlayerStamp(int stampId, Transform cameraTransform, PlayerView playerView, GyroCamera gyroCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MasterStampModel>(/* … */);
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Core.Streaming.PlayerActionManager.SpawnStamp);

    B9:
        UnresolvedCall();
    }

    public void SpawnOtherPlayerStamp(string stampName, int balloonId, Transform cameraTransform, PlayerView playerView, GyroCamera gyroCamera)
    {
        if (x4 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Core.Streaming.PlayerActionManager.SpawnStamp);

    B7:
        UnresolvedCall();
    }

    public void SpawnRandomOtherPlayerStamp(int stampId, Transform cameraTransform, GyroCamera gyroCamera)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Core.Streaming.MobAvatarManager.GetRandomNonStampMobAvatar(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<MasterStampModel>(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B15;
        Core.Streaming.PlayerActionManager.SpawnOtherRoomStamp(/* … */);
        if (x8 == 0) goto B15;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void StartPenlightTalk()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.StartPenlightTalk);

    B4:
        UnresolvedCall();
    }

    public void StopMusic()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Core.Streaming.StageManager.StopMusic(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Core.Streaming.MobAvatarManager.StopTimelineControl(/* … */);
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Core.Streaming.MobAvatarPenlightController.StopLivePenlightColor(/* … */);
        if (x8 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void StopPenlightTalk()
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.StopPenlightTalk);

    B4:
        UnresolvedCall();
    }

    public void StopSe()
    {
        if (x8 == 0) goto B3;
        if (x19 == 0) goto B3;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        TailCall(Sekai.Core.Streaming.StageSoundManager.StopLoopSe);

    B3:
        UnresolvedCall();
    }

    public void UpdateAvatar(float zoomRate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        Core.Streaming.MobAvatarManager.OnUpdate(/* … */);
        if (w8 == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B6:
        if (w8 == 0) goto B12;

    B7:
        if (w8 == 0) goto B13;

    B8:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B20;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B14:
        if (w8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B16:
        if (w8 == 0) goto B23;

    B17:
        if (x8 == 0) goto B24;

    B18:
        if (w8 == 0) goto B25;

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;

    B20:
        return;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B23:
        UnresolvedCall();
        if (x8 != 0) goto B18;

    B24:
        if (w8 != 0) goto B19;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B26:
        if (w8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B28:
        if (w8 == 0) goto B33;

    B29:
        if (x8 != 0) goto B34;
        goto B40;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B33:
        UnresolvedCall();
        if (x8 == 0) goto B40;

    B34:
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnityEngine.Shader.SetGlobalVector(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalVector);

    B40:
        UnresolvedCall();
    }

    private void UpdateBGM(LiveState currentState)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.StageSoundManager.StopBGM);

    B3:
        UnresolvedCall();
    }

    public void UpdateCharacter(int id, PoseData poseData, PoseData nextPoseData, float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x21 == 0) goto B40;
        if (x8 != 0) goto B9;
        goto B12;

    B7:
        if (x21 == 0) goto B40;
        if (x8 == 0) goto B12;

    B9:
        if (w8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B13;

    B12:

    B13:
        if (x8 == 0) goto B40;
        // cmp w9, w20
        if (ArmCondition.LS) goto B41;
        Core.Streaming.ResourceAdapter.UpdateCharacterState(/* … */);
        if (x8 == 0) goto B40;
        // cmp w9, w20
        if (ArmCondition.LS) goto B41;
        if (x8 == 0) goto B40;
        // cmp w9, w20
        if (ArmCondition.LS) goto B41;
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        Core.Streaming.CharacterManager.UpdateCharacter(/* … */);
        if (x8 == 0) goto B40;
        if (x9 == 0) goto B40;
        if (x9 == 0) goto B40;
        // cmp w9, w20
        if (ArmCondition.NE) goto B29;
        if (x0 == 0) goto B40;
        Core.Streaming.CharacterManager.TryGetCharacter(/* … */);
        if (w0 == 0) goto B29;
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B33;

    B29:
        if (x8 == 0) goto B31;

    B30:
        CallIndirect(x9);

    B31:
        return;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B29;

    B33:
        if (x8 == 0) goto B40;
        if (x9 == 0) goto B40;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B40;
        if (x0 == 0) goto B40;
        Streaming.StageCharacterSpotlight.UpdateLightPosition(/* … */);
        if (x8 != 0) goto B30;
        goto B31;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
    }

    public void UpdateCharacterEyeLookAtAngleLimit(Vector2 angleLimit)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void UpdateCharacterEyeLookAtTargetPositionOffset(Vector3 position)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void UpdateCharacterEyeLookAtUvLimit(Quaternion uvLimit)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void UpdateCharacterFormationRotate(Nullable<int> rotate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        // cmp w22, w21
        if (ArmCondition.NE) goto B19;
        // cmp w24, w8
        if (ArmCondition.NE) goto B19;

    B18:
        return;

    B19:
        if (x8 == 0) goto B18;
        CallIndirect(x9);
        return;
    }

    public void UpdateCharacterSpotlight(int index, float intensity)
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Streaming.StageCharacterSpotlight.UpdateParameter);

    B4:
        UnresolvedCall();
    }

    private bool UpdateCharacterState(int id, bool isSpawn, bool useFx, int costumeIndex, bool bindOnChange = false, bool enableSpawn = false)
    {
        if (w2 == 0) goto B6;
        if (w6 == 0) goto B26;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        Core.Streaming.CharacterManager.SpawnCharacter(/* … */);
        // cmp w0, #0
        // ccmp w20, #0, #4, ne
        if (ArmCondition.NE) goto B29;

    B5:
        return Result();

    B6:
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        Core.Streaming.CharacterManager.IsSpawnCharacter(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        Core.Streaming.CharacterManager.IsUnspawningCharacter(/* … */);
        if (w22 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        Core.Streaming.CharacterManager.UnspawnCharacter(/* … */);
        // cmp w0, #0
        // ccmp w20, #0, #4, ne
        if (ArmCondition.EQ) goto B5;

    B29:
        Core.Streaming.ResourceAdapter.BindCharacter(/* … */);
        return Result();

    B26:
        return Result();

    B30:
        UnresolvedCall();
    }

    private void UpdateCharacterState(bool[] spawns, bool[] useFxFlags, int[] costumes)
    {
        if (x1 == 0) goto B10;
        if (x3 == 0) goto B10;
        // cmp w8, w9
        // ccmp w8, #1, #8, eq
        if (ArmCondition.LT) goto B10;
        if (x2 == 0) goto B12;

    B5:
        // cmp x23, x8
        if (ArmCondition.HS) goto B11;
        // cmp x23, x8
        if (ArmCondition.HS) goto B11;
        Core.Streaming.ResourceAdapter.UpdateCharacterState(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B5;
        if ((w24 & (1UL << 0)) == 0) goto B10;
        TailCall(Sekai.Core.Streaming.ResourceAdapter.BindCharacter);

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void UpdateCharacterState(int[] costumeIndexes, bool[] visibles, bool[] useFxFlags)
    {
        if (x0 == 0) goto B13;
        System.Array.Copy(/* … */);
        if (x22 == 0) goto B13;
        System.Array.Copy(/* … */);
        if (x1 == 0) goto B13;
        System.Array.Copy(/* … */);
        if (x21 == 0) goto B13;
        System.Array.Copy(/* … */);
        Core.Streaming.ResourceAdapter.UpdateCharacterState(/* … */);
        if (x19 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        if (x9 == 0) goto B12;
        if (x9 == 0) goto B15;

    B8:
        CallIndirect(x8);

    B15:
        // cmp x22, w8, sxtw
        if (ArmCondition.GE) goto B12;
        if (x9 != 0) goto B8;
        goto B15;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void UpdateCharacterVisible(bool characterVisible)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void UpdateCheerVolume(float volume)
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        // fcmp s8, s0
        // fcmp s8, #0.0
        SoundManager.UpdateVirtualLiveAisacSe(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Streaming.MobAvatarManager.UpdateCheerVolume);

    B5:
        UnresolvedCall();
    }

    public void UpdateGayaVolume(float volume)
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        // fcmp s8, s0
        // fcmp s8, #0.0
        SoundManager.UpdateVirtualLiveAisacSe(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Streaming.MobAvatarManager.UpdateGayaVolume);

    B5:
        UnresolvedCall();
    }

    public void UpdatePlayerAvatarStartPosition(Vector3 position)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        // fcmp s3, s4
        if (ArmCondition.MI) goto B7;

    B2:
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        return;
    }

    public void UpdateReservedCharacter(int[] costumeIndexes, bool isPreload, float preloadReserveFirstCharacterDelay, float preloadReserveCharacterInterval)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.CharacterManager.SetReservedCharacter);

    B3:
        UnresolvedCall();
    }

    public void UpdateScreenFade(Color color, float fade)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.StageManager.UpdateScreenFade);

    B3:
        UnresolvedCall();
    }

    public void UpdateStage(Nullable<int> stageSetlistIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        if (x8 == 0) goto B20;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B20;
        Core.Streaming.StageManager.ShowStageDecoration(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        Core.Streaming.ResourceAdapter.PlayTimeline(/* … */);
        if (x8 == 0) goto B20;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x19 == 0) goto B20;
        Core.Streaming.StageManager.UpdateDecorationShaderProperty(/* … */);

    B13:
        return;

    B14:
        if (x8 == 0) goto B20;
        if (x19 == 0) goto B20;
        if (x8 == 0) goto B20;

    B31:
        // cmp w20, w8
        if (ArmCondition.GE) goto B13;
        Core.Streaming.StageManager.SetActiveStageDecoration(/* … */);
        if (x8 != 0) goto B31;

    B20:
        UnresolvedCall();
    }

    public void UpdateStageCenterPosition(Vector3 stageCenterPosition)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        // fcmp s3, s4
        if (ArmCondition.MI) goto B7;

    B2:
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        return;
    }

    public void UpdateStageLightIntensity(float intensity)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B11;
        if (w8 == 0) goto B12;
        return;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B12:
        return;

    B13:
        TailCall(Sekai.Core.Streaming.StageManager.UnloadUnusedAssets);

    B3:
        UnresolvedCall();
    }

    public void UpdateState(LiveState currentState)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.StageSoundManager.StopBGM);

    B3:
        UnresolvedCall();
    }

    public void UseOtherPlayerItem(MasterVirtualItem virtualItem, Vector3 source)
    {
        Core.Streaming.ResourceAdapter.CalcItemTargetPositionOtherPlayer(/* … */);
        if (x8 == 0) goto B3;
        Core.Streaming.ResourceAdapter.ResolveItemSpawnPosition(/* … */);
        if (x20 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.PlayerActionManager.UseItem);

    B3:
        UnresolvedCall();
    }

    public void UsePlayerItem(MasterVirtualItem virtualItem, Vector3 source, Vector3 target)
    {
        if (x8 == 0) goto B3;
        Core.Streaming.ResourceAdapter.ResolveItemSpawnPosition(/* … */);
        if (x20 == 0) goto B3;
        TailCall(Sekai.Core.Streaming.PlayerActionManager.UseItem);

    B3:
        UnresolvedCall();
    }

    public void UseRandomOtherPlayerItem(MasterVirtualItem virtualItem)
    {
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        Core.Streaming.MobAvatarManager.GetRandomNonStampMobAvatar(/* … */);
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        Core.Streaming.ResourceAdapter.CalcItemTargetPositionOtherPlayer(/* … */);
        if (x8 == 0) goto B13;
        Core.Streaming.ResourceAdapter.ResolveItemSpawnPosition(/* … */);
        if (x21 == 0) goto B13;
        TailCall(Sekai.Core.Streaming.PlayerActionManager.UseItem);

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B13:
        UnresolvedCall();
    }

    public Nullable<int> get_CurrentMusicIndex()
    {
        return Result();
    }

    public StreamingLiveTargetAreaSet get_ItemFlashSpawnAreas()
    {
        return Result();
    }

    public StreamingLiveTargetAreaSet get_ItemLandingAreas()
    {
        return Result();
    }

    public StreamingLiveTargetAreaSet get_ItemSpawnAreas()
    {
        return Result();
    }

    public Nullable<Vector3> get_ItemSpawnOffsetOverride()
    {
        return Result();
    }

    public Nullable<Vector3> get_ItemTargetOverride()
    {
        return Result();
    }

    public Nullable<float> get_ItemTargetRadius()
    {
        return Result();
    }

    public Nullable<int> get_LastMusicIndex()
    {
        return Result();
    }

    public void set_ItemFlashSpawnAreas(StreamingLiveTargetAreaSet value)
    {
        TailCall(Unresolved);
    }

    public void set_ItemLandingAreas(StreamingLiveTargetAreaSet value)
    {
        TailCall(Unresolved);
    }

    public void set_ItemSpawnAreas(StreamingLiveTargetAreaSet value)
    {
        TailCall(Unresolved);
    }

    public void set_ItemSpawnOffsetOverride(Nullable<Vector3> value)
    {
        return;
    }

    public void set_ItemTargetOverride(Nullable<Vector3> value)
    {
        return;
    }

    public void set_ItemTargetRadius(Nullable<float> value)
    {
        return;
    }

}
