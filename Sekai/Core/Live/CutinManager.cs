// Sekai.Core.Live.CutinManager
namespace Sekai.Core.Live;

class CutinManager
{
    static CutinManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public CutinManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B20;
        Core.Live.SoloSkillTextViewGroup.Clear(/* … */);

    B8:
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B11;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B11:
        if (x0 == 0) goto B13;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B13:
        if (x0 == 0) goto B15;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B15:
        if (x0 == 0) goto B17;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B17:
        if (x1 == 0) goto B19;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);

    B19:
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

    public void Load()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B9;
        Core.Live.CutinView.Load(/* … */);

    B3:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        return;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.Core.Live.SoloSkillTextViewGroup.Load);

    B9:
        UnresolvedCall();
    }

    private IEnumerator ObserveComboCutInCoroutine()
    {
        // Generated implementations: 6, 648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void PlayCombo(LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();

    B35:
        if (x8 == 0) goto B33;
        // cmp w8, w1
        if (w9 == 0) goto B45;
        if (ArmCondition.EQ) goto B57;
        if (x0 == 0) goto B33;
        Core.Live.CollaborationComboVoicePlayer.GetComboVoiceCueName(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        if (x8 == 0) goto B33;
        if (x9 == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B14:
        if (x9 == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B16:
        if (x9 == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B18:
        if (x8 == 0) goto B58;
        // cmp w8, #1
        if (ArmCondition.NE) goto B58;

    B39:
        if (x10 == 0) goto B33;

    B6:
        // cmp w9, #1
        if (ArmCondition.LT) goto B42;

    B41:
        // cmp w11, w1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B41;

    B42:
        if (w8 == 0) goto B57;
        if (x0 == 0) goto B33;
        Core.Live.CollaborationComboVoicePlayer.PlayComboVoice(/* … */);
        goto B57;

    B45:
        if (ArmCondition.EQ) goto B32;
        if (x0 == 0) goto B33;
        TailCall(Sekai.Core.Live.CollaborationComboVoicePlayer.PlayComboVoice);

    B48:
        if (w8 == 0) goto B51;
        if (x0 == 0) goto B33;
        Core.Live.CollaborationComboVoicePlayer.PlayComboVoice(/* … */);
        goto B55;

    B51:
        if (x0 == 0) goto B33;
        _ = Core.Live.CollaborationComboVoicePlayer.IsPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B55;
        if (x0 == 0) goto B33;
        _ = Core.Live.CutinView.IsAlreadyPlaying;
        if (w0 == 0) goto B59;

    B55:
        if (x0 == 0) goto B33;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        Core.Live.CutinManager.ReserveCutin(/* … */);

    B57:

    B32:
        return;

    B58:
        if (x10 != 0) goto B6;
        goto B33;

    B59:
        if (x0 == 0) goto B33;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x21 == 0) goto B33;
        if (x0 == 0) goto B33;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B57;
        if (x0 == 0) goto B33;
        Core.Live.CutinView.Execute(/* … */);
        goto B57;

    B33:
        UnresolvedCall();
    }

    public void PlaySkill(SkillData skillData, LiveScore score, bool isEncore = false)
    {
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B8;
        Core.Live.SoloSkillTextViewGroup.Clear(/* … */);
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        Core.Live.SoloSkillTextViewGroup.Execute(/* … */);

    B3:
        return;

    B8:
        UnresolvedCall();
    }

    private void ReserveCutin(CutinData cutInData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (x8 == 0) goto B8;

    B7:
        return;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B11:
        UnresolvedCall();
    }

    public void Setup(LiveBootDataBase bootData, BaseLiveController baseLiveController)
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
        if (x21 == 0) goto B5;
        if (x8 == 0) goto B26;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B6;

    B5:

    B6:
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        if (x19 == 0) goto B26;
        if (x9 == 0) goto B26;
        // cmp w9, #1
        if (ArmCondition.NE) goto B31;
        goto B32;

    B31:

    B32:
        UnresolvedCall();
        CallConstructor<Core.Live.CollaborationComboVoicePlayer>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (x21 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        goto B12;

    B11:

    B12:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        LiveUtility.GetValidateCutinQueue(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B26;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B24;
        if (x8 == 0) goto B26;
        if (x9 == 0) goto B25;
        if (x0 == 0) goto B26;

    B38:
        Core.Live.SoloSkillTextViewGroup.Setup(/* … */);

    B24:
        return;

    B25:
        if (x0 != 0) goto B38;

    B26:
        UnresolvedCall();
    }

    public void SetupScore(LiveScore score)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        // fcmp s14, #0.0
        if (ArmCondition.GE) goto B9;
        // fcmp d0, d1
        if (ArmCondition.NE) goto B14;
        goto B11;

    B9:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B15;

    B11:
        // tst x8, #1
        goto B16;

    B14:
        goto B16;

    B15:

    B16:
        // fcmp d0, d1
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B33;

    B18:
        // cmp x22, x8
        if (ArmCondition.GE) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B45;
        // fcmp d0, d10
        if (ArmCondition.NE) goto B29;
        goto B26;

    B45:
        // fcmp d0, d12
        if (ArmCondition.NE) goto B30;

    B26:
        // tst x8, #1
        goto B31;

    B29:
        goto B31;

    B30:

    B31:
        // cmp x22, x8
        if (ArmCondition.HS) goto B35;
        // fcmp d0, d1
        if (x23 != 0) goto B18;

    B33:
        UnresolvedCall();

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    public void Unload()
    {
        if (x0 == 0) goto B5;
        Core.Live.SoloSkillTextViewGroup.Dispose(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B5;
        Core.Live.CutinView.Unload(/* … */);

    B8:
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Live.CollaborationComboVoicePlayer.Dispose);

    B5:
        UnresolvedCall();
    }

}
