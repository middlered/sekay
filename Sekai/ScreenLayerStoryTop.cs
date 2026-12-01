// Sekai.ScreenLayerStoryTop
namespace Sekai;

class ScreenLayerStoryTop
{
    public ScreenLayerStoryTop()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CreateUnitStoryList()
    {
        // Generated implementations: 1, 24 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;

    B3:
        goto B6;

    B4:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B5:
        if (x8 == 0) goto B19;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B90;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B19;
        UnitStoryCell.Setup(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x22 == 0) goto B19;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x8 == 0) goto B19;
        if (x22 != 0) goto B4;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterUnitStoryMap(/* … */);
        if (x0 == 0) goto B90;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B25;
        if (x23 != 0) goto B29;
        goto B26;

    B25:
        UnresolvedCall();
        if (x23 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B19;
        if (x9 == 0) goto B152;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B152:
        UnresolvedCall();
        goto B153;

    B35:

    B153:
        CallIndirect(x9);

    B37:
        if (x22 == 0) goto B91;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        if (x22 == 0) goto B93;
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<UnitStoryCell.ViewData>(/* … */);
        if (x22 == 0) goto B94;
        UnresolvedCall();
        if (x23 == 0) goto B92;
        if (x8 == 0) goto B57;
        if (w9 == 0) goto B104;
        UnresolvedCall();

    B57:
        if (x0 == 0) goto B95;
        UnresolvedCall();
        goto B37;

    B59:
        if (x23 == 0) goto B67;

    B60:
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        CallIndirect(x8);

    B67:
        if (x22 != 0) goto B108;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B70:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B89;
        if ((w9 & (1UL << 0)) != 0) goto B154;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B75;
        goto B76;

    B154:
        if ((w9 & (1UL << 0)) != 0) goto B76;

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B99;
        if (x0 == 0) goto B100;
        MasterUnitStory.GetUnitStoryEpisodeGroupId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x0 == 0) goto B98;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B96;
        UnitStoryCell.Setup(/* … */);
        if (x8 == 0) goto B101;
        if (x0 == 0) goto B102;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B87;
        if (x8 == 0) goto B106;
        if (x0 == 0) goto B105;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B87:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B103;
        UnresolvedCall();
        goto B70;

    B89:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B90:
        return;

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

    B98:
        UnresolvedCall();
        goto B107;

    B99:
        UnresolvedCall();
        goto B107;

    B100:
        UnresolvedCall();
        goto B107;

    B101:
        UnresolvedCall();
        goto B107;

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

    B108:
        UnresolvedCall();
        goto B144;
        goto B144;
        goto B144;
        goto B139;
        goto B139;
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
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B139;
        goto B144;
        goto B139;
        goto B139;
        goto B139;
        goto B144;

    B139:
        // cmp w1, #1
        if (ArmCondition.NE) goto B143;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B60;
        goto B67;

    B143:
        UnresolvedCall();
        goto B150;

    B144:
        // cmp w1, #1
        if (ArmCondition.NE) goto B149;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B148;
        if (x8 != 0) goto B3;
        goto B19;

    B148:
        UnresolvedCall();

    B149:
        UnresolvedCall();

    B150:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 216 bytes, 9 blocks, 3 conditional branches.
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Generated implementations: 2, 228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickUnitStoryCell(UnitStoryCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterUnitStory.GetUnitStoryEpisodeGroupId(/* … */);
        if (x20 == 0) goto B8;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        if (x8 == 0) goto B8;
        TailCall(Sekai.StoryUtility.ChangeStorySelectScreen);

    B8:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.Dispose(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ScreenLayerStoryTop.CreateUnitStoryList(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B5:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

}
