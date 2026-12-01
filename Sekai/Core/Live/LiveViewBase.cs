// Sekai.Core.Live.LiveViewBase
namespace Sekai.Core.Live;

class LiveViewBase
{
    protected LiveViewBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void ChangeLiveDetailMode(LivePlayDetailMode playDetailMode, LiveScore liveScore)
    {
        return;
    }

    public virtual void Countdown()
    {
        return;
    }

    public virtual void CreateNotePool(Dictionary<ValueTuple<NoteCategory, NoteType>, int> notePoolCount)
    {
        return;
    }

    protected void DownLoadAssetBundle(List<string> bundleNameList, Action callback)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        if (x24 == 0) goto B8;
        TailCall(Sekai.AssetBundleManager.StartBundleListDownload);

    B7:
        TailCall(CP.SystemUtility.SafeCallback);

    B8:
        UnresolvedCall();
    }

    public virtual void EndMultiLiveFeverMode()
    {
        return;
    }

    public virtual void Finish()
    {
        return;
    }

    public virtual void Finish(float duration)
    {
        TailJumpIndirect(x2);
    }

    public virtual void Finish3D()
    {
        return;
    }

    public virtual void InputLane(int lane)
    {
        return;
    }

    public virtual void JudgmentNote(INote note)
    {
        return;
    }

    public virtual void MusicStart(float time)
    {
        return;
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(UnityEngine.Debug.Log);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.Log);
    }

    private void OnDownloadProgress(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        UnresolvedCall();
        if (w9 == 0) goto B9;
        UnityEngine.Debug.Log(/* … */);
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Debug.Log(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public virtual void OnFailure(float time)
    {
        return;
    }

    public virtual void OnLoad()
    {
        return;
    }

    public virtual void OnUnload()
    {
        return;
    }

    public virtual void OnUpdate(float time)
    {
        return;
    }

    public virtual void Pause(float time)
    {
        return;
    }

    public virtual void Result(LiveResultAnimationType animationType)
    {
        return;
    }

    public virtual void Resume(float time)
    {
        return;
    }

    public virtual void Retry()
    {
        return;
    }

    public virtual void RhythmGameStart()
    {
        return;
    }

    public virtual void Setup(BaseLiveController baseController)
    {
        return;
    }

    protected GameObject SetupModel(string path)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.LiveViewBase.SetupModel);
    }

    protected GameObject SetupModel(string path, Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnityEngine.GameObject.SetActive(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public virtual void SetupScore(LiveScore score)
    {
        return;
    }

    public virtual void SpawnNote(INote note)
    {
        return;
    }

    public virtual void StartMultiLiveFeverCharge()
    {
        return;
    }

    public virtual void StartMultiLiveFeverMode(FeverMode mode)
    {
        return;
    }

    public virtual void Unpicked(int lane, ref LiveTouch touch)
    {
        return;
    }

    public virtual void UnspawnNote(INote note)
    {
        return;
    }

    public virtual void UpdateCombo(LiveScore score)
    {
        return;
    }

    public virtual void UpdateLife(int life)
    {
        return;
    }

    public virtual void UpdateMultiLiveFeverCharge(float progress, FeverMode mode)
    {
        return;
    }

    public virtual void UpdateMultiLivePraise(int index, int score)
    {
        return;
    }

    public virtual void UpdateMultiLiveScore(LiveScore[] multiScores, ScoreRank rank, int addScore)
    {
        return;
    }

    public virtual void UpdateMultiLiveSkill(int index, SkillData skillData, float time, bool isEncore)
    {
        return;
    }

    public virtual void UpdateMultiTeamLivePraise(int index, int score, bool isOwnParty)
    {
        return;
    }

    public virtual void UpdateMultiTeamLiveScore(LiveScore[] ownScores, LiveScore[] opponentScores, ScoreRank rank, int addScore)
    {
        return;
    }

    public virtual void UpdateRankLiveScore(ref LiveScore ownScroe, ref RankLiveScoreInfo opponentScore, int addScore, bool updateEffect)
    {
        return;
    }

    public virtual void UpdateScore(ref LiveScore score, int addScore)
    {
        return;
    }

    public virtual void UpdateSkill(SkillData skillData, float time, LiveScore score, bool isEncore)
    {
        return;
    }

}
