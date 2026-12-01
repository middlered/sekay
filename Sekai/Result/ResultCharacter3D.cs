// Sekai.Result.ResultCharacter3D
namespace Sekai.Result;

class ResultCharacter3D
{
    public ResultCharacter3D()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void DestroyModel()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B2:
        UnresolvedCall();
    }

    private void ExecuteUserLiveResultCharacterVoiceAPI(int characterArchiveVoiceGroupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<PostUserLiveResultCharacterVoiceAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B5;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private UnitType GetCharacterUnitType(UserCharacterCostume3D userCharacterLiveCostume)
    {
        if (x8 == 0) goto B5;
        if (w0 == 0) goto B3;
        return Result();

    B3:
        if (x1 == 0) goto B5;
        TailCall(Sekai.UserCharacterCostume3D.get_UnitType);

    B5:
        UnresolvedCall();
    }

    private MasterCharacterArchiveVoice GetResultMasterCharacterArchiveVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        _ = MasterLiveClearVoiceModel.Id;
        if (x20 == 0) goto B8;
        MasterDataManager.GetMasterCharacterArchiveVoiceByExternalId(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UserLiveCharacterArchiveVoiceModel>(/* … */);
        if (x20 == 0) goto B8;
        UserLiveCharacterArchiveVoiceModel.IsAlreadyRead(/* … */);
        // cmp w0, #0

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public void MovePosition(ResultCharacter3D.StandPosition position, bool isAnimation = false, float duration = 0.25)
    {
        if (x8 == 0) goto B11;
        // cmp w9, w1
        if (ArmCondition.LS) goto B12;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B7;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B7:
        UnresolvedCall();
        if (w19 == 0) goto B9;
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        TailCall(Unresolved);

    B9:
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Transform.set_localPosition);

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private void OnFinishedVoice()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (x8 == 0) goto B15;

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        CP.LogUtility.WriteLog(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.UnloadSoundBundle(/* … */);
        return;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B7;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        goto B9;

    B18:
        UnresolvedCall();
    }

    public void Play()
    {
        if (x8 == 0) goto B2;
        UIParts3DCharacterViewer.PlayMotion(/* … */);
        TailCall(Sekai.Result.ResultCharacter3D.PlayResultVoice);

    B2:
        UnresolvedCall();
    }

    private void PlayLeaderResultMotion()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIParts3DCharacterViewer.PlayMotion);

    B5:
        UnresolvedCall();
    }

    private void PlayResultVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        ResultUtility.CreateLiveClearVoice(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        Result.ResultCharacter3D.GetResultMasterCharacterArchiveVoice(/* … */);
        if (x0 == 0) goto B6;
        Result.ResultCharacter3D.ExecuteUserLiveResultCharacterVoiceAPI(/* … */);

    B6:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;

    B7:
        return;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        _ = MasterLiveClearVoiceModel.VoiceFileName;
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B37;

    B30:
        if (w8 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.WriteLog(/* … */);
        if (x0 == 0) goto B35;
        _ = MasterLiveClearVoiceModel.VoiceFileName;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B36;
        UIParts3DCharacterViewer.PlaySystemVoice(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        goto B23;

    B14:
        UnresolvedCall();
        goto B23;

    B34:
        UnresolvedCall();
        goto B23;

    B35:
        UnresolvedCall();
        goto B23;

    B36:
        UnresolvedCall();
        goto B23;

    B37:
        UnresolvedCall();
        UnresolvedCall();
        goto B23;
        goto B17;
        goto B17;
        goto B17;
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogException(/* … */);
        goto B7;

    B22:
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetData(ResultCharacter3D.Data data)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterCard(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        CostumeUtility.GetWearingCostumeFromCard(/* … */);
        if (x8 == 0) goto B23;
        if (w0 != 0) goto B13;
        if (x20 == 0) goto B23;
        _ = UserCharacterCostume3D.UnitType;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        UnresolvedCall();
        Result.ResultCharacter3D.SetupChara3dViewer(/* … */);
        System.Enum.ToString(/* … */);
        CharacterUtility.LoadSystemVoice(/* … */);
        UnresolvedCall();
        return;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B23;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B19:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupChara3dViewer(UserCharacterCostume3D userCharacterLiveCostume)
    {
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        UIParts3DViewerBase.Initialize(/* … */);
        if (x21 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x19 == 0) goto B7;
        _ = UserCharacterCostume3D.UnitType;
        TailCall(Sekai.UIParts3DCharacterViewer.SetupCurrentEquipCostume);

    B7:
        UnresolvedCall();
    }

    public bool get_IsVoicePlaying()
    {
        return Result();
    }

    private void set_IsVoicePlaying(bool value)
    {
        return;
    }

}
