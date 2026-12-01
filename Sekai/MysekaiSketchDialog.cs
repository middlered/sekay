// Sekai.MysekaiSketchDialog
namespace Sekai;

class MysekaiSketchDialog
{
    public MysekaiSketchDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void SetCellData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        Mysekai.UIPartsBlueprintThumbnail.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x19 == 0) goto B23;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B10:
        if (x8 == 0) goto B23;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B15:
        UnresolvedCall();

    B24:
        if (w8 == 0) goto B26;
        TailCall(CP.LogUtility.LogError);

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B24;

    B26:
        UnresolvedCall();
        TailCall(CP.LogUtility.LogError);

    B23:
        UnresolvedCall();
    }

    public UniTask Setup(string description, UserResource userResource)
    {
        // Async MoveNext: 1228 bytes, 72 blocks, 27 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMysekaiBlueprints x1
        // Async call: Sekai.Mysekai.MysekaiItemModel..ctor x1
        // Async call: Sekai.MysekaiSketchDialog.SetCellData x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int32.ToString x3
        // Async call: System.String.Concat x1
        // Async call: System.String.op_Inequality x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Generated implementations: 3, 1288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
