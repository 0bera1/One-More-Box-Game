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
    const string SavePath="user://delivery.cfg";

    void LoadCareer(){
        if(testing || !FileAccess.FileExists(SavePath))return;
        var cfg=new ConfigFile();
        if(cfg.Load(SavePath)!=Error.Ok){saveFailed=true;return;}
        cash=cfg.GetValue("career","cash",0).AsInt32();
        reinforced=cfg.GetValue("career","reinforced",false).AsBool();
    }
    void SaveCareer(){
        if(testing || saveFailed)return;
        var cfg=new ConfigFile();
        cfg.SetValue("career","cash",cash);
        cfg.SetValue("career","reinforced",reinforced);
        saveFailed=cfg.Save(SavePath)!=Error.Ok;
    }
    void SelectJob(int index){
        job=index;
        box.Mass=Cargo.Mass;
        carton.MaterialOverride=Paint(Cargo.Color);
    }
    void Upgrade(){
        if(reinforced || cash<UpgradePrice || locked)return;
        cash-=UpgradePrice;
        reinforced=true;
        SaveCareer();
    }
    void ShowContract(){
        string wallet=saveFailed?$"{cash} TL (kaydedilemedi)":$"Bakiye {cash} TL";
        string gear=reinforced?"Güçlü kayış":$"U  Güçlü kayış al ({UpgradePrice} TL)";
        string info=!locked?"1 Standart   2 Kırılabilir   3 Ağır     |     "+gear:
            tied?$"Kayış %{strapHealth}":strapHealth==0?"Kayış koptu":"Kayış yok";
        status.Text=done?wallet:$"{Cargo.Name} · {Cargo.Mass} kg · {Cargo.Fee} TL     |     {wallet}     |     {info}";
    }
    int Payment()=>lost?0:Cargo.Fee*condition/100;

    void CrossBump(float velocity){
        int shock=Damage(velocity,true);
        if(shock==0)return;
        int loss=Mathf.Min(condition,Damage(velocity,tied)*Cargo.Fragility);
        condition-=loss;
        impact=$"Sert geçiş!   −{loss} puan   •   Tümseklerde 15 km/sa altına in";
        impactTime=1.6f;
        if(!tied)return;
        int wear=Mathf.CeilToInt(shock*Cargo.Mass/(reinforced?8f:4f));
        strapHealth=Mathf.Max(0,strapHealth-wear);
        if(strapHealth>0)return;
        Tie(false);
        box.LinearVelocity=truck.GlobalBasis*Vector3.Forward*velocity;
        impact="Kayış koptu!   Gazı bırak ve yavaşla";
    }
}
