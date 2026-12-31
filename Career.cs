using Godot;

public partial class Main
{
    const int SaveVersion=2;
    bool recovered;
    string archived;
    string SavePath=>SlotPath(activeSlot);
    string testSave;

    static bool ValidCareer(ConfigFile cfg){
        bool Number(string section,string key,long low=0,long high=int.MaxValue){
            if(!cfg.HasSectionKey(section,key))return true;
            var value=cfg.GetValue(section,key);
            return value.VariantType==Variant.Type.Int && value.AsInt64()>=low && value.AsInt64()<=high;
        }
        if(!cfg.HasSectionKey("career","cash") || !Number("career","cash") ||
            !Number("career","version",0,SaveVersion) || !Number("settings","volume",0,100) ||
            !Number("daily","day") || !Number("daily","wins") ||
            !Number("career","deliveries") ||
            !Number("career","perfect",0,cfg.GetValue("career","deliveries",0).AsInt64()) ||
            cfg.GetValue("garage","brakes",false).VariantType!=Variant.Type.Bool ||
            cfg.GetValue("garage","dampers",false).VariantType!=Variant.Type.Bool ||
            cfg.GetValue("career","reinforced",false).VariantType!=Variant.Type.Bool)return false;
        for(int i=0;i<Routes.Length*2;i++)if(!Number("records",i.ToString()))return false;
        return true;
    }
    void LoadCareer(){
        if(SavePath==null)return;
        bool any=false;
        foreach(string path in new[]{SavePath,SavePath+".tmp",SavePath+".bak"}){
            if(!FileAccess.FileExists(path))continue;
            any=true;
            using var cfg=new ConfigFile();
            if(cfg.Load(path)!=Error.Ok)continue;
            if(cfg.GetValue("career","version",0).AsInt64()>SaveVersion){
                saveFailed=true;
                return;
            }
            if(!ValidCareer(cfg))continue;
            cash=cfg.GetValue("career","cash",0).AsInt32();
            volume=cfg.GetValue("settings","volume",60).AsInt32();
            ReadPreferences(cfg);
            rain=cfg.GetValue("settings","rain",false).AsBool();
            onShift=cfg.GetValue("shift","active",false).AsBool();
            lastClaimed=cfg.GetValue("daily","day",0).AsInt32();
            dailyWins=cfg.GetValue("daily","wins",0).AsInt32();
            completedOrders=Mathf.Clamp(cfg.GetValue("shift","completed",0).AsInt32(),0,10000000);
            reinforced=cfg.GetValue("career","reinforced",false).AsBool();
            deliveries=cfg.GetValue("career","deliveries",0).AsInt32();
            perfect=cfg.GetValue("career","perfect",0).AsInt32();
            brakes=cfg.GetValue("garage","brakes",false).AsBool();
            dampers=cfg.GetValue("garage","dampers",false).AsBool();
            UpdateTrim();
            paintIndex=cfg.GetValue("garage","paint",0).AsInt32();
            if((uint)paintIndex>=Finishes.Length || Finishes[paintIndex].Needed>perfect)paintIndex=0;
            for(int i=0;i<bestMs.Length;i++)bestMs[i]=cfg.GetValue("records",i.ToString(),0).AsInt32();
            ReadPace(cfg);
            badges=cfg.GetValue("career","badges",0).AsInt32() & 255;
            boxesMoved=Mathf.Max(0,cfg.GetValue("career","boxes",0).AsInt32());
            grossIncome=System.Math.Max(0,cfg.GetValue("career","income",0).AsInt64());
            CreditMilestones();
            if(path!=SavePath && !IsPreview){
                recovered=true;
                if(FileAccess.FileExists(SavePath)){
                    archived=SavePath+".invalid-"+System.Guid.NewGuid().ToString("N");
                    if(DirAccess.RenameAbsolute(SavePath,archived)!=Error.Ok){saveFailed=true;return;}
                }
                saveFailed=DirAccess.CopyAbsolute(path,SavePath)!=Error.Ok;
            }
            return;
        }
        // Never replace unreadable progress with a blank career.
        saveFailed=any;
    }
    void SaveCareer(){
        if(SavePath==null || saveFailed || IsPreview)return;
        using var cfg=new ConfigFile();
        cfg.SetValue("career","version",brakes || dampers?SaveVersion:1);
        cfg.SetValue("career","cash",cash);
        cfg.SetValue("settings","volume",volume);
        WritePreferences(cfg);
        cfg.SetValue("settings","rain",daily?previousRain:rain);
        cfg.SetValue("daily","day",lastClaimed);
        cfg.SetValue("daily","wins",dailyWins);
        cfg.SetValue("shift","active",onShift);
        cfg.SetValue("shift","completed",completedOrders);
        cfg.SetValue("career","reinforced",reinforced);
        cfg.SetValue("career","deliveries",deliveries);
        cfg.SetValue("career","perfect",perfect);
        cfg.SetValue("career","badges",badges);
        cfg.SetValue("career","boxes",boxesMoved);
        cfg.SetValue("career","income",grossIncome);
        cfg.SetValue("garage","brakes",brakes);
        cfg.SetValue("garage","dampers",dampers);
        cfg.SetValue("garage","paint",paintIndex);
        for(int i=0;i<bestMs.Length;i++)cfg.SetValue("records",i.ToString(),bestMs[i]);
        WritePace(cfg);
        string temp=SavePath+".tmp";
        using var verify=new ConfigFile();
        saveFailed=!ValidCareer(cfg) || cfg.Save(temp)!=Error.Ok ||
            verify.Load(temp)!=Error.Ok || !ValidCareer(verify) ||
            (FileAccess.FileExists(SavePath) && DirAccess.CopyAbsolute(SavePath,SavePath+".bak")!=Error.Ok) ||
            DirAccess.RenameAbsolute(temp,SavePath)!=Error.Ok;
    }
}
