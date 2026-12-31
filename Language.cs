using Godot;
using System.Collections.Generic;

public partial class Main
{
    bool english;
    static readonly string[] FinishNames={"Honey","Coral","Ocean","Mint","Midnight purple","Graphite"};
    static readonly string[] JobNames={"Standard","Fragile","Heavy","Chilled"};
    static readonly string[] EnglishRoutes={"Local","Express","Slalom","Coast","Port","Forest","Market"};
    static readonly string[] EnglishSettings={"Volume","Look sensitivity","On-foot FOV","Vertical look","Display","Frame limit","Graphics quality","Vibration","Stick dead zone","Language"};
    string L(string turkish,string translation)=>english?translation:turkish;
    string JobName=>L(Cargo.Name,JobNames[job]);
    string RouteName=>L(Routes[(int)mission],EnglishRoutes[(int)mission]);
    readonly List<System.Action> languageUpdates=new();
    void Localize(System.Action action){
        languageUpdates.Add(action);
        action();
    }
    void UpdateLanguage(){
        System.Globalization.CultureInfo.CurrentCulture=
            System.Globalization.CultureInfo.GetCultureInfo(english?"en-US":"tr-TR");
        foreach(var action in languageUpdates)action();
        for(int i=0;i<Jobs.Length;i++)choices[i].Text=$"{i+1}   "+L(Jobs[i].Name,JobNames[i]);
        for(int i=0;i<Routes.Length;i++)choices[i+Jobs.Length].Text=L(Routes[i],EnglishRoutes[i]);
        ApplyVolume();
        RefreshShortcuts();
        UpdateKeys();
        impactTime=0;
    }
    string EnglishSign(string value)=>value switch{
        "01   /   YÜKLEME"=>"01   /   LOADING",
        "YAVAŞ"=>"SLOW",
        "GÜMRÜK    /    1 sn DUR"=>"CUSTOMS    /    STOP 1 s",
        "TESLİMAT   /   01"=>"DELIVERY   /   01",
        _=>value.Replace("SOL","LEFT").Replace("SAĞ","RIGHT")
    };
}
