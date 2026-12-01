// Sekai.Core.VirtualLive.MCState
namespace Sekai.Core.VirtualLive;

class MCState
{
    public MCState(MCData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Execute(long timeMs)
    {
        TailCall(Sekai.Core.VirtualLive.MCState.ExecutePerformance);
    }

    private void ExecuteAisacEvent(AisacEvent aisacEvent, float offset)
    {
        if (x8 == 0) goto B4;
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac);

    B4:
        UnresolvedCall();
    }

    private void ExecuteAudienceEvent(AudienceEvent audienceEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (w8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.Core.VirtualLive.AvatarManager.ChangeOtherAvatarMotion);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void ExecuteBgmEvent(BGMEvent bgmEvent, float offset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        // fcmp s0, s1
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        _ = SoundManager.IsPlayingBGM;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w20 == 0) goto B13;
        if (x0 == 0) goto B15;
        SoundManager.StopBGM(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B14;
        goto B15;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.SoundManager.StopBGM);

    B12:
        return;

    B13:
        if (x0 == 0) goto B15;

    B14:
        TailCall(Sekai.SoundManager.PlayBGM);

    B15:
        UnresolvedCall();
    }

    private void ExecuteCharacterMotionEvent(CharacterMotionEvent characterMotionEvent, float offset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.MotionCharacter);

    B3:
        UnresolvedCall();
    }

    private void ExecuteCharacterMoveEvent(CharacterMoveEvent characterMoveEvent, float offset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.MoveCharacter);

    B3:
        UnresolvedCall();
    }

    private void ExecuteCharacterRotateEvent(CharacterRotateEvent characterRotateEvent, float offset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.RotateCharacter);

    B3:
        UnresolvedCall();
    }

    private void ExecuteCharacterSpawnEvent(CharacterSpawnEvent characterSpawnEvent, float offset)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B147;
        if (x0 == 0) goto B147;
        Core.VirtualLive.MasterOfCeremonyData.GetEventArray(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B147;
        if (x9 == 0) goto B187;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B189;
        if (ArmCondition.NE) goto B7;

    B187:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B12;
        goto B131;

    B189:
        CallIndirect(x9);
        if (x0 == 0) goto B131;

    B12:
        goto B14;

    B13:
        if (x25 == 0) goto B131;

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
        if (x25 == 0) goto B136;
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
        CallIndirect(x8);
        if (x0 == 0) goto B135;
        if (x19 == 0) goto B137;
        // cmp w8, w9
        if (ArmCondition.NE) goto B13;
        if (x21 == 0) goto B144;
        UnresolvedCall();
        if (x22 == 0) goto B143;
        UnresolvedCall();
        goto B13;

    B34:
        if (x26 == 0) goto B42;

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
        if (x25 != 0) goto B148;
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B147;
        if (x9 == 0) goto B191;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B193;
        if (ArmCondition.NE) goto B46;

    B191:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B51;
        goto B130;

    B193:
        CallIndirect(x9);
        if (x0 == 0) goto B130;

    B51:
        goto B53;

    B52:
        if (x25 == 0) goto B130;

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
        if ((w0 & (1UL << 0)) == 0) goto B72;
        if (x25 == 0) goto B133;
        if (x9 == 0) goto B65;

    B63:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B66;
        if (ArmCondition.NE) goto B63;

    B65:
        UnresolvedCall();
        goto B67;

    B66:

    B67:
        CallIndirect(x8);
        if (x0 == 0) goto B132;
        if (x19 == 0) goto B134;
        // cmp w8, w9
        if (ArmCondition.NE) goto B52;
        if (x21 == 0) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        goto B52;

    B72:
        if (x26 == 0) goto B80;

    B73:
        if (x9 == 0) goto B77;

    B75:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B78;
        if (ArmCondition.NE) goto B75;

    B77:
        UnresolvedCall();
        goto B79;

    B78:

    B79:
        CallIndirect(x8);

    B80:
        if (x25 != 0) goto B148;
        // cmp w27, #7
        if (ArmCondition.EQ) goto B83;
        if (w27 != 0) goto B129;

    B83:
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B147;
        if (x9 == 0) goto B195;

    B86:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B197;
        if (ArmCondition.NE) goto B86;

    B195:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B91;
        goto B138;

    B197:
        CallIndirect(x9);
        if (x0 == 0) goto B138;

    B91:
        goto B93;

    B92:
        if (x24 == 0) goto B138;

    B93:
        if (x9 == 0) goto B97;

    B95:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B98;
        if (ArmCondition.NE) goto B95;

    B97:
        UnresolvedCall();
        goto B99;

    B98:

    B99:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B112;
        if (x24 == 0) goto B140;
        if (x9 == 0) goto B105;

    B103:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B106;
        if (ArmCondition.NE) goto B103;

    B105:
        UnresolvedCall();
        goto B107;

    B106:

    B107:
        CallIndirect(x8);
        if (x0 == 0) goto B139;
        if (x19 == 0) goto B141;
        // cmp w8, w9
        if (ArmCondition.NE) goto B92;
        if (x23 == 0) goto B145;
        UnresolvedCall();
        goto B92;

    B112:
        if (x25 == 0) goto B120;

    B113:
        if (x9 == 0) goto B117;

    B115:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B118;
        if (ArmCondition.NE) goto B115;

    B117:
        UnresolvedCall();
        goto B119;

    B118:

    B119:
        CallIndirect(x8);

    B120:
        if (x24 != 0) goto B149;
        // cmp w26, #0xa
        if (ArmCondition.EQ) goto B123;
        if (w26 != 0) goto B129;

    B123:
        if (x19 == 0) goto B147;
        if (x21 == 0) goto B147;
        UnresolvedCall();
        if (x22 == 0) goto B147;
        UnresolvedCall();
        if (x8 == 0) goto B147;
        if (x0 == 0) goto B147;
        Core.VirtualLive.MasterOfCeremonyManager.SpawnCharacter(/* … */);

    B129:
        return;

    B130:
        UnresolvedCall();
        goto B146;

    B131:
        UnresolvedCall();
        goto B146;

    B132:
        UnresolvedCall();
        goto B146;

    B133:
        UnresolvedCall();
        goto B146;

    B134:
        UnresolvedCall();
        goto B146;

    B135:
        UnresolvedCall();
        goto B146;

    B136:
        UnresolvedCall();
        goto B146;

    B137:
        UnresolvedCall();
        goto B146;

    B138:
        UnresolvedCall();
        goto B146;

    B139:
        UnresolvedCall();
        goto B146;

    B140:
        UnresolvedCall();
        goto B146;

    B141:
        UnresolvedCall();
        goto B146;

    B142:
        UnresolvedCall();
        goto B146;

    B143:
        UnresolvedCall();
        goto B146;

    B144:
        UnresolvedCall();
        goto B146;

    B145:
        UnresolvedCall();

    B146:

    B147:
        UnresolvedCall();

    B148:
        UnresolvedCall();

    B149:
        UnresolvedCall();
        goto B171;
        goto B171;
        goto B177;
        goto B177;
        goto B177;
        goto B177;
        goto B181;
        goto B181;
        goto B181;
        goto B171;
        goto B171;
        goto B171;
        goto B171;
        goto B177;
        goto B177;
        goto B177;
        goto B181;
        goto B181;
        goto B181;
        goto B177;
        goto B181;
        goto B171;

    B171:
        // cmp w1, #1
        if (ArmCondition.NE) goto B174;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B113;
        goto B120;

    B174:
        UnresolvedCall();
        goto B185;
        goto B177;
        goto B181;

    B177:
        // cmp w1, #1
        if (ArmCondition.NE) goto B180;
        UnresolvedCall();
        UnresolvedCall();
        if (x26 != 0) goto B35;
        goto B42;

    B180:
        UnresolvedCall();
        goto B185;

    B181:
        // cmp w1, #1
        if (ArmCondition.NE) goto B184;
        UnresolvedCall();
        UnresolvedCall();
        if (x26 != 0) goto B73;
        goto B80;

    B184:
        UnresolvedCall();

    B185:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ExecuteCharacterTalkEvent(CharacterTalkEvent characterTalkEvent, float offset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.TalkCharacter);

    B3:
        UnresolvedCall();
    }

    private void ExecuteCharacterUnspawnEvent(CharacterUnspawnEvent characterUnspawnEvent, float offset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.UnspawnCharacter);

    B3:
        UnresolvedCall();
    }

    private void ExecuteEffectEvent(EffectMCEvent effectMcEvent, float offset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.SpawnEffect);

    B3:
        UnresolvedCall();
    }

    private void ExecuteGlobalSpotlightEvent(GlobalSpotlightEvent globalSpotlightEvent, float offset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.UpdateGlobalSpotlight);

    B3:
        UnresolvedCall();
    }

    private void ExecuteLightEvent(LightEvent lightEvent, float offset)
    {
        if (x1 == 0) goto B8;
        if (w9 == 0) goto B5;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.UpdateCharacterLight);

    B5:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.UpdateStageLight);

    B8:
        UnresolvedCall();
    }

    private void ExecutePerformance(long timeMs)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B82;
        goto B6;

    B4:
        Core.VirtualLive.MCState.ExecuteCharacterSpawnEvent(/* … */);

    B5:
        if (x8 == 0) goto B82;

    B6:
        // cmp w20, w9
        if (ArmCondition.GE) goto B81;
        if (ArmCondition.HS) goto B83;
        if (x1 == 0) goto B82;
        // fcmp s0, #0.0
        if (ArmCondition.MI) goto B81;
        // cmp w9, w11
        if (ArmCondition.LO) goto B12;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B4;

    B12:
        // cmp w9, w11
        if (ArmCondition.LO) goto B14;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B53;

    B14:
        // cmp w9, w11
        if (ArmCondition.LO) goto B16;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B56;

    B16:
        // cmp w9, w11
        if (ArmCondition.LO) goto B18;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B59;

    B18:
        // cmp w9, w11
        if (ArmCondition.LO) goto B20;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B62;

    B20:
        // cmp w9, w11
        if (ArmCondition.LO) goto B22;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B65;

    B22:
        // cmp w9, w11
        if (ArmCondition.LO) goto B24;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B68;

    B24:
        // cmp w9, w11
        if (ArmCondition.LO) goto B26;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B69;

    B26:
        // cmp w9, w11
        if (ArmCondition.LO) goto B28;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B5;

    B28:
        // cmp w9, w11
        if (ArmCondition.LO) goto B30;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B70;

    B30:
        // cmp w9, w11
        if (ArmCondition.LO) goto B32;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B71;

    B32:
        // cmp w9, w11
        if (ArmCondition.LO) goto B34;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B72;

    B34:
        // cmp w9, w11
        if (ArmCondition.LO) goto B36;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B73;

    B36:
        // cmp w9, w11
        if (ArmCondition.LO) goto B38;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B74;

    B38:
        // cmp w9, w11
        if (ArmCondition.LO) goto B40;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B75;

    B40:
        // cmp w9, w11
        if (ArmCondition.LO) goto B42;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B76;

    B42:
        // cmp w9, w11
        if (ArmCondition.LO) goto B44;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B77;

    B44:
        // cmp w9, w11
        if (ArmCondition.LO) goto B46;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B78;

    B46:
        // cmp w9, w11
        if (ArmCondition.LO) goto B48;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B79;

    B48:
        // cmp w9, w11
        if (ArmCondition.LO) goto B50;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B80;

    B50:
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x8, x10
        if (ArmCondition.NE) goto B5;
        Core.VirtualLive.MCState.ExecuteStopLookAtEvent(/* … */);
        goto B5;

    B53:
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        Core.VirtualLive.MasterOfCeremonyManager.UnspawnCharacter(/* … */);
        goto B5;

    B56:
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        Core.VirtualLive.MasterOfCeremonyManager.MotionCharacter(/* … */);
        goto B5;

    B59:
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        Core.VirtualLive.MasterOfCeremonyManager.RotateCharacter(/* … */);
        goto B5;

    B62:
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        Core.VirtualLive.MasterOfCeremonyManager.MoveCharacter(/* … */);
        goto B5;

    B65:
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        Core.VirtualLive.MasterOfCeremonyManager.TalkCharacter(/* … */);
        goto B5;

    B68:
        Core.VirtualLive.MCState.ExecuteLightEvent(/* … */);
        goto B5;

    B69:
        Core.VirtualLive.MCState.ExecuteEffectEvent(/* … */);
        goto B5;

    B70:
        Core.VirtualLive.MCState.ExecuteSoundEffectEvent(/* … */);
        goto B5;

    B71:
        Core.VirtualLive.MCState.ExecuteBgmEvent(/* … */);
        goto B5;

    B72:
        Core.VirtualLive.MCState.ExecuteAudienceEvent(/* … */);
        goto B5;

    B73:
        Core.VirtualLive.MCState.ExecuteStageObjectSpawnEvent(/* … */);
        goto B5;

    B74:
        Core.VirtualLive.MCState.ExecuteGlobalSpotlightEvent(/* … */);
        goto B5;

    B75:
        Core.VirtualLive.MCState.ExecuteAisacEvent(/* … */);
        goto B5;

    B76:
        Core.VirtualLive.MCState.ExecuteScreenFadeEvent(/* … */);
        goto B5;

    B77:
        Core.VirtualLive.MCState.ExecuteStartLookAtByPosEvent(/* … */);
        goto B5;

    B78:
        Core.VirtualLive.MCState.ExecuteStartLookAtByAngleEvent(/* … */);
        goto B5;

    B79:
        Core.VirtualLive.MCState.ExecuteStartLookAtByCharaEvent(/* … */);
        goto B5;

    B80:
        Core.VirtualLive.MCState.ExecuteStartLookAtByPlayerEvent(/* … */);
        goto B5;

    B81:
        return;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
    }

    private void ExecuteScreenFadeEvent(ScreenFadeEvent screenFadeEvent, float offset)
    {
        if (x8 == 0) goto B4;
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    private void ExecuteSoundEffectEvent(SoundEvent soundEvent, float offset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoundManager.PlayVirtualLiveSEOneShot);

    B5:
        UnresolvedCall();
    }

    private void ExecuteStageObjectSpawnEvent(StageObjectSpawnEvent stageObjectSpawnEvent)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.SpawnStageObject);

    B3:
        UnresolvedCall();
    }

    private void ExecuteStartLookAtByAngleEvent(StartLookAtByAngleEvent eventData, float offset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.StartLookAtByAngle);

    B3:
        UnresolvedCall();
    }

    private void ExecuteStartLookAtByCharaEvent(StartLookAtByCharaEvent eventData, float offset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.StartLookAtByChara);

    B3:
        UnresolvedCall();
    }

    private void ExecuteStartLookAtByPlayerEvent(StartLookAtByPlayerEvent eventData, float offset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.StartLookAtByPlayer);

    B3:
        UnresolvedCall();
    }

    private void ExecuteStartLookAtByPosEvent(StartLookAtByPosEvent eventData, float offset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.StartLookAtByPos);

    B3:
        UnresolvedCall();
    }

    private void ExecuteStopLookAtEvent(StopLookAtEvent eventData, float offset)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.StopLookAt);

    B3:
        UnresolvedCall();
    }

    public bool ExistsEvent(int sequenceId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public void FadeIn(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        if (x9 == 0) goto B23;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B6;

    B23:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B21;

    B25:
        CallIndirect(x9);
        if (x0 == 0) goto B21;

    B11:
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        if (x9 == 0) goto B27;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B27:
        UnresolvedCall();
        goto B28;

    B17:

    B28:
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        TailJumpIndirect(x2);

    B21:
        UnresolvedCall();
    }

    public void FadeOut(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B14;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B6;

    B14:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B12;

    B11:
        TailCall(Sekai.Core.VirtualLive.LivePerformanceManager.TryChangeSekai);

    B15:
        CallIndirect(x9);
        if (x0 != 0) goto B11;

    B12:
        UnresolvedCall();
    }

    public int GetEventIdx(int sequenceId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        System.Array.IndexOf<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public long GetEventTimeMs(int sequenceId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        // fcmp s0, s1
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Init(long timeMs, LivePerformanceManager livePerformanceManager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B58:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B49;
        goto B42;

    B48:
        CallIndirect(x9);
        if (x0 == 0) goto B42;

    B49:
        CallIndirect(x9);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B51;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B6;

    B51:
        UnresolvedCall();
        goto B59;

    B52:

    B59:
        CallIndirect(x9);
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        if (x20 == 0) goto B69;
        if ((w8 & (1UL << 0)) == 0) goto B69;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        Core.VirtualLive.LivePerformanceManager.GetLiveData(/* … */);
        if (x0 == 0) goto B70;

    B69:
        if (x0 == 0) goto B42;

    B11:
        CallIndirect(x9);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B55;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B55:
        UnresolvedCall();
        goto B56;

    B27:

    B56:
        CallIndirect(x9);
        if (x8 == 0) goto B42;
        if (x9 == 0) goto B42;
        if (x9 == 0) goto B42;
        if (x0 == 0) goto B42;
        Core.VirtualLive.AvatarManager.RelayoutStage(/* … */);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        Core.VirtualLive.MasterOfCeremonyManager.Load(/* … */);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        ScreenLayerVirtualLiveFrontView.SetActiveItemSelector(/* … */);
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B41;
        Core.VirtualLive.AutoOtherRoomAction.SetPlay(/* … */);

    B41:
        return;

    B70:
        if (x0 != 0) goto B11;

    B42:
        UnresolvedCall();
    }

    public void Pause()
    {
        return;
    }

    public override void PreLoad(int index, LivePerformanceManager manager)
    {
        // Generated implementations: 1, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B98;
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

    B98:
        UnresolvedCall();
        if (x19 == 0) goto B78;
        UnresolvedCall();
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        Core.VirtualLive.MasterOfCeremonyData.GetEventArray(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B104;
        if (x1 == 0) goto B8;

    B103:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B12;
        goto B78;

    B104:
        UnresolvedCall();
        if (x1 != 0) goto B103;

    B8:
        if (w9 != 0) goto B105;
        UnresolvedCall();

    B105:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B78;

    B12:
        if (x8 == 0) goto B78;
        // cmp x8, #0
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleNames.GetVirtualLivePerformerVoiceBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        SoundManager.LoadSoundBundle(/* … */);

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleNames.GetVirtualLivePerformerSeBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        SoundManager.LoadSoundBundle(/* … */);

    B25:
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B78;
        if (x9 == 0) goto B107;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B109;
        if (ArmCondition.NE) goto B28;

    B107:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B33;
        goto B74;

    B109:
        CallIndirect(x9);
        if (x0 == 0) goto B74;

    B33:
        goto B35;

    B34:
        if (x20 == 0) goto B74;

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
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if (x20 == 0) goto B76;
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);
        if (x0 == 0) goto B75;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        AssetBundleNames.GetVirtualLivePerformerBGMBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        SoundManager.LoadSoundBundle(/* … */);
        goto B34;

    B56:
        if (x21 == 0) goto B64;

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

    B64:
        if (x20 != 0) goto B81;
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B78;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);
        return;

    B74:
        UnresolvedCall();
        goto B80;

    B75:
        UnresolvedCall();
        goto B80;

    B76:
        UnresolvedCall();
        goto B80;

    B77:
        UnresolvedCall();
        goto B80;

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();

    B80:

    B81:
        UnresolvedCall();
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;
        goto B110;

    B110:
        // cmp w1, #1
        if (ArmCondition.NE) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B57;
        goto B64;

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Resume(long timeMs)
    {
        return;
    }

    public void Skip()
    {
        return;
    }

    public void StopAllVoices()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyManager.StopAllVoices);

    B3:
        UnresolvedCall();
    }

    public void Uninit(bool exit = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        if (x9 == 0) goto B37;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B6;

    B37:
        UnresolvedCall();
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B11;
        goto B21;

    B38:
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;

    B11:
        SoundManager.StopBGM(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        Core.VirtualLive.MasterOfCeremonyManager.UnLoad(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        if (x9 == 0) goto B40;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B17;

    B40:
        UnresolvedCall();
        CallIndirect(x9);
        if (x8 != 0) goto B25;
        goto B21;

    B41:
        CallIndirect(x9);
        if (x8 == 0) goto B21;

    B25:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        Core.VirtualLive.FarAvatarGroup.ResetPenlightVisibleOverride(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        if (x9 == 0) goto B43;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B31;

    B43:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B21;

    B34:
        TailCall(Sekai.SekaiGlobalSpotLight.Reset);

    B44:
        CallIndirect(x9);
        if (x0 != 0) goto B34;

    B21:
        UnresolvedCall();
    }

    public BaseVirtualLiveData get_LiveDate()
    {
        return Result();
    }

    public Nullable<int> get_StageId()
    {
        return Result();
    }

    public int get_startMCIndex()
    {
        return Result();
    }

    private void set_StageId(Nullable<int> value)
    {
        return;
    }

    public void set_startMCIndex(int value)
    {
        return;
    }

}
