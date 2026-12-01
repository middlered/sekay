// Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController
namespace Sekai.MusicScoreMaker.Ingame.Controllers;

class StandaloneMusicScorePreviewController
{
    public StandaloneMusicScorePreviewController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    private void DisposeEventHandlers()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object, __Il2CppFullySharedGenericType>);

    B7:
        UnresolvedCall();
    }

    private float GetCurrentMusicScoreScaleHandler(GetCurrentMusicScoreScaleEvent evt)
    {
        return Result();
    }

    private long GetCurrentMusicScoreStartTicksHandler(GetCurrentMusicScoreStartTicksEvent evt)
    {
        return Result();
    }

    public float GetCurrentTime()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetTimeFromTicks);

    B2:
        return Result();
    }

    private long GetFocusTicksHandler(GetFocusTicksEvent _)
    {
        return Result();
    }

    private MusicScoreMakerData GetMusicScoreMakerDataHandler(GetMusicScoreMakerDataEvent evt)
    {
        return Result();
    }

    public void Initialize(MusicScoreMakerData data, long initialTicks = 0, float initialScale = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B4;
        MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.SetupMusicScorePreview(/* … */);
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.RefreshMusicScore);

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B5:
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.DisposeEventHandlers);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B13;
        MusicScoreMaker.Ingame.Views.MusicScorePreview.Dispose(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.DisposeEventHandlers);

    B13:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B5:
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.SetupEventHandlers);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(UnityEngine.Debug.LogWarning);
    }

    public void RefreshMusicScore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void ScrollByTicks(long deltaTicks)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.UpdateMusicScore);

    B2:
        return;
    }

    public void ScrollByTime(float deltaTime)
    {
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        MusicScoreMaker.Ingame.Models.MusicScoreMakerData.GetTimeFromTicks(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(/* … */);
        // cmp x8, x0
        if (ArmCondition.NE) goto B10;

    B9:
        return;

    B10:
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.UpdateMusicScore);
    }

    public void SeekToTicks(long ticks)
    {
        // cmp x8, x1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.UpdateMusicScore);
    }

    public void SeekToTime(float timeInSeconds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(/* … */);
        // cmp x8, x0
        if (ArmCondition.NE) goto B8;

    B7:
        return;

    B8:
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.UpdateMusicScore);
    }

    public void SetActivePreview(bool value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetScale(float scale)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.PL) goto B4;
        return;

    B4:
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.UpdateMusicScore);
    }

    private void SetupEventHandlers()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object, __Il2CppFullySharedGenericType>);

    B7:
        UnresolvedCall();
    }

    private void SetupMusicScorePreview()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B10;
        MusicScoreMaker.Ingame.Views.MusicScorePreview.Setup(/* … */);
        if (x0 == 0) goto B10;
        MusicScoreMaker.Ingame.Views.MusicScorePreview.SetHideNoInGameNotes(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void SyncWithMusicPlayback(float currentMusicTimeInSeconds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(/* … */);
        // cmp x8, x0
        if (ArmCondition.NE) goto B8;

    B7:
        return;

    B8:
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.UpdateMusicScore);
    }

    public void UpdateMusicScore()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public long get_CurrentFocusTicks()
    {
        return Result();
    }

    public float get_CurrentMusicScoreScale()
    {
        return Result();
    }

    public MusicScoreMakerData get_MusicScoreMakerData()
    {
        return Result();
    }

    public MusicScorePreview get_MusicScorePreview()
    {
        return Result();
    }

    public void set_CurrentFocusTicks(long value)
    {
        // cmp x8, x1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.UpdateMusicScore);
    }

    public void set_CurrentMusicScoreScale(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.PL) goto B4;
        return;

    B4:
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.UpdateMusicScore);
    }

    public void set_MusicScoreMakerData(MusicScoreMakerData value)
    {
        UnresolvedCall();
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.RefreshMusicScore);
    }

}
