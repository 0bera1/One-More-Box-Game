using Godot;

public partial class Main
{
    record CargoType(string Name,string Color,int Mass,int Fee,int Fragility);
    static readonly CargoType[] Jobs={
        new("Standart","e58739",6,120,1),
        new("Kırılabilir","f46476",4,210,2),
        new("Ağır","679bdf",12,180,1)
    };
    readonly Label status=new();
    MeshInstance3D carton;
    int job,cash,strapHealth;
    bool reinforced,locked,saveFailed;
    CargoType Cargo=>Jobs[job];
    const int UpgradePrice=350;
    void SelectJob(int index){
        job=index;
        box.Mass=Cargo.Mass;
        carton.MaterialOverride=Paint(Cargo.Color);
    }
    void Upgrade(){
        if(saveFailed || reinforced || cash<UpgradePrice || locked)return;
        cash-=UpgradePrice;
        reinforced=true;
        SaveCareer();
    }
    void ShowContract(){
        string wallet=saveFailed?$"{cash} TL (kaydedilemedi)":$"Bakiye {cash} TL";
        string gear=reinforced?"Güçlü kayış":$"U  Güçlü kayış al ({UpgradePrice} TL)";
        string info=!locked && usingPad?"A   Koliyi al":!locked?"1 Standart   2 Kırılabilir   3 Ağır     |     "+gear:
            tied?$"Kayış %{strapHealth}":strapHealth==0?"Kayış koptu":"Kayış yok";
        status.Text=done?wallet:$"{Count} × {Cargo.Name} · {LoadMass} kg · {GrossFee} TL     |     {wallet}     |     {info}";
    }
    int Payment()=>lost?0:GrossFee*condition/100;

    void CrossBump(float velocity){
        Play(Effect.Bump);
        int shock=Damage(velocity,true);
        if(shock==0)return;
        int loss=Mathf.Min(condition,Damage(velocity,tied)*Cargo.Fragility);
        condition-=loss;
        impact=$"Sert geçiş!   −{loss} puan   •   Tümseklerde 15 km/sa altına in";
        impactTime=1.6f;
        if(!tied)return;
        int wear=Mathf.CeilToInt(shock*LoadMass/(reinforced?8f:4f));
        strapHealth=Mathf.Max(0,strapHealth-wear);
        if(strapHealth>0)return;
        Tie(false);
        Play(Effect.Snap);
        box.LinearVelocity=truck.GlobalBasis*Vector3.Forward*velocity;
        impact="Kayış koptu!   Gazı bırak ve yavaşla";
    }
}
