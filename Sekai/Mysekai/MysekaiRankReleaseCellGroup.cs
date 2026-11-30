// Sekai.Mysekai.MysekaiRankReleaseCellGroup
namespace Sekai.Mysekai;

class MysekaiRankReleaseCellGroup
{
    public MysekaiRankReleaseCellGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateCell(MysekaiReleaseConditionType releaseConditionType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.Instantiate<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterMysekaiReleaseConditionIcon(/* … */);
        // cmp x0, #0
        if (x0 == 0) goto B7;
        goto B8;

    B7:

    B8:
        Mysekai.MysekaiRankUtility.GetMysekaiRankReleaseWord(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B10;
        Mysekai.MysekaiRankReleaseCell.Setup(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void Setup(int rankLevel, IEnumerable<MysekaiReleaseConditionType> releaseConditionTypes)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (x22 != 0) goto B6;
        goto B46;

    B4:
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
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (x22 == 0) goto B46;

    B6:
        // cmp w0, w21
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B46;
        UI.CustomTextMesh.SetText(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);

    B17:
        if (x20 == 0) goto B43;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x20 == 0) goto B44;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        Mysekai.MysekaiRankReleaseCellGroup.CreateCell(/* … */);
        goto B17;

    B33:
        if (x20 == 0) goto B41;

    B34:
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);

    B41:
        if (x19 != 0) goto B47;
        return;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B34;
        goto B41;

    B55:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
