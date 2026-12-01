// Sekai.UI.Dialog.SelectEventRelatedMusicDialog
namespace Sekai.UI.Dialog;

class SelectEventRelatedMusicDialog
{
    public SelectEventRelatedMusicDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    private IEnumerator ForBackKey()
    {
        // Generated implementations: 6, 452 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void OnClickCell(int musicId)
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        CallIndirect(x9);
        return;
    }

    public void Setup(int[] musicIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B10;
        EventRelatedMusicInfoCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        EventRelatedMusicInfoCell.add_CellClicked(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B5;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B10:
        UnresolvedCall();
    }

    public void add_SelectMusic(Action<int> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void remove_SelectMusic(Action<int> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

}
