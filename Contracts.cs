using Godot;

public partial class Main
{
    record CargoType(string Name,string Color,int Mass,int Fee,int Fragility);
    static readonly CargoType[] Jobs={
        new("Standart","e58739",6,120,1),
        new("Kırılabilir","f46476",4,210,2),
        new("Ağır","679bdf",12,180,1),
        new("Soğuk","74e8f9",8,150,1)
    };
    readonly Label status=new();
    MeshInstance3D carton;
    int job,cash,strapHealth;
    bool reinforced,locked,saveFailed;
    CargoType Cargo=>Jobs[job];
    const int UpgradePrice=350;
    void SelectJob(int index){
        job=index;
        coldMarks[0].Visible=job==ColdId;
        box.Mass=Cargo.Mass;
        carton.MaterialOverride=Paint(Cargo.Color);
    }
    void Upgrade()=>Purchase(PartId.Strap);
    void ShowContract(){
        string wallet=saveFailed?L($"{cash} TL (kaydedilemedi)",$"{cash} TL (save failed)"):L($"Bakiye {cash} TL",$"Balance {cash} TL");
        string gear=reinforced?L("Güçlü kayış","Heavy-duty strap"):L($"U  Güçlü kayış al ({UpgradePrice} TL)",$"U  Reinforce strap ({UpgradePrice} TL)");
        string info=!locked && usingPad?L("A   Koliyi al","A   Pick up box"):!locked?L("1–4   Koli     |     ","1–4   Cargo     /     ")+gear:
            tied?L($"Kayış %{strapHealth}",$"Strap {strapHealth}%"):strapHealth==0?L("Kayış koptu","Broken strap"):L("Kayış yok","No strap");
        if(daily && !locked)info=L("Günlük hedef • Hasarsız teslimat","Daily goal • Deliver intact");
        else if(onShift && !locked)info=L("En az %80 sağlamlık","At least 80% intact");
        if(job==ColdId && !tied)info=ColdTerms(packed);
        status.Text=done?wallet:$"{LoadTitle} · {LoadMass} kg · {GrossFee} TL     |     {wallet}     |     {info}";
    }
    int Payment()=>ShipmentValue();

    void CrossBump(float velocity){
        Play(Effect.Bump);
        int shock=Damage(velocity,true);
        if(shock==0)return;
        int damage=Damage(velocity,tied)*LoadFragility;
        int loss=Mathf.Min(condition,dampers?Mathf.CeilToInt(damage*.75f):damage);
        condition-=loss;
        impact=L($"Sert geçiş!   −{loss} puan   •   Tümseklerde 15 km/sa altına in",$"Hard landing!   −{loss} points   •   Stay below 15 km/h on bumps");
        impactTime=1.6f;
        if(!tied)return;
        int wear=Mathf.CeilToInt(shock*RemainingMass/(reinforced?8f:4f));
        strapHealth=Mathf.Max(0,strapHealth-wear);
        if(strapHealth>0)return;
        Tie(false);
        Play(Effect.Snap);
        box.LinearVelocity=truck.GlobalBasis*Vector3.Forward*velocity;
        impact=L("Kayış koptu!   Gazı bırak ve yavaşla","Strap snapped!   Ease off the throttle");
    }
}
