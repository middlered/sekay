// Sekai.MusicSelectSortDialog
namespace Sekai;

class MusicSelectSortDialog
{
    public MusicSelectSortDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private IEnumerator InitializeComponent()
    {
        // Generated implementations: 6, 252 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<MusicSelectSortDialog.<InitializeComponent>d__4>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        TailCall(Sekai.Common2ButtonDialog.OnClickOK);
    }

    private void OnSortSelectedIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return;

    B12:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B14:
        UnresolvedCall();
    }

    public void Setup(MusicSelectFilterSortDialogBase.SettingData settingData)
    {
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<MusicSelectSortDialog.<InitializeComponent>d__4>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

    public void Setup(MusicSelectSortType sortType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<MusicSelectSortDialog.<InitializeComponent>d__4>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B5:
        UnresolvedCall();
    }

}
