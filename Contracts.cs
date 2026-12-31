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
    string SavePath=>testing?testSave:"user://delivery.cfg";
    string testSave;

    void LoadCareer(){
        if(SavePath==null || !FileAccess.FileExists(SavePath))return;
        var cfg=new ConfigFile();
        if(cfg.Load(SavePath)!=Error.Ok){saveFailed=true;return;}
        cash=cfg.GetValue("career","cash",0).AsInt32();
        volume=Mathf.Clamp(cfg.GetValue("settings","volume",60).AsInt32(),0,100);
        reinforced=cfg.GetValue("career","reinforced",false).AsBool();
        deliveries=cfg.GetValue("career","deliveries",0).AsInt32();
        perfect=cfg.GetValue("career","perfect",0).AsInt32();
        for(int i=0;i<bestMs.Length;i++)bestMs[i]=cfg.GetValue("records",i.ToString(),0).AsInt32();
    }
    void SaveCareer(){
        if(SavePath==null || saveFailed)return;
        var cfg=new ConfigFile();
        cfg.SetValue("career","cash",cash);
        cfg.SetValue("settings","volume",volume);
        cfg.SetValue("career","reinforced",reinforced);
        cfg.SetValue("career","deliveries",deliveries);
        cfg.SetValue("career","perfect",perfect);
        for(int i=0;i<bestMs.Length;i++)cfg.SetValue("records",i.ToString(),bestMs[i]);
        string temp=SavePath+".tmp";
        saveFailed=cfg.Save(temp)!=Error.Ok ||
            (FileAccess.FileExists(SavePath) && DirAccess.CopyAbsolute(SavePath,SavePath+".bak")!=Error.Ok) ||
            DirAccess.RenameAbsolute(temp,SavePath)!=Error.Ok;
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
