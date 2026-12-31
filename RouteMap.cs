using Godot;

public partial class Main
{
    readonly Panel map=new(){Position=new Vector2(24,154),Size=new Vector2(172,296)};
    readonly Label nextMarker=new(),mapCaption=new();
    readonly Vector2[] ribbon=new Vector2[81];
    readonly Vector2[] markerArrow=new Vector2[4];
    readonly Color navy=new("0d263c"),roadTint=new("486779");
    bool showMap=true;

    void BuildMap(){
        dash.AddChild(map);
        var bg=new StyleBoxFlat{BgColor=new Color("0d263cec")};
        bg.SetCornerRadiusAll(12);
        map.AddThemeStyleboxOverride("panel",bg);
        map.Draw+=DrawRoute;
        map.AddChild(nextMarker);
        map.AddChild(mapCaption);
        nextMarker.Position=new Vector2(10,255);
        mapCaption.Position=new Vector2(10,10);
        foreach(var l in new[]{nextMarker,mapCaption}){
            l.Size=new Vector2(152,25);
            l.HorizontalAlignment=HorizontalAlignment.Center;
            l.AddThemeFontSizeOverride("font_size",15);
        }
        mapCaption.Modulate=new Color("b3d6e7");
        nextMarker.Modulate=amber;
    }
    Vector2 MapPoint(float x,float z)=>new(86+CenterAt(z)*4.5f+(x-CenterAt(z))*2,
        236-177*Mathf.Clamp((z+6)/(Destination+6),-.035f,1.06f));
    void PlanMap(){
        for(int i=0;i<ribbon.Length;i++){
            float z=Mathf.Lerp(-6,Destination,(float)i/(ribbon.Length-1));
            ribbon[i]=MapPoint(CenterAt(z),z);
        }
        map.Visible=showMap;
        map.QueueRedraw();
    }
    void DrawRoute(){
        if(ParkingView){DrawParking();return;}
        map.DrawPolyline(ribbon,new Color("71909f"),26,true);
        map.DrawPolyline(ribbon,roadTint,22,true);
        map.DrawPolyline(ribbon,new Color("acc1c7"),1.5f,true);
        foreach(float z in Bumps){
            var p=MapPoint(CenterAt(z),z);
            for(int j=-2;j<=2;j++)
                map.DrawRect(new Rect2(p+new Vector2(5*j-2,-2),new Vector2(4,5)),amber);
        }
        if(Market)for(int i=0;i<Stalls.Length;i++){
            var p=MapPoint(Stalls[i].X,Stalls[i].Z);
            map.DrawRect(new Rect2(p-new Vector2(6,6),new Vector2(12,12)),i<unloaded?mint:new Color("ff9148"));
        }
        if(Seaside){
            var p=MapPoint(0,TollZ);
            map.DrawRect(new Rect2(p-new Vector2(15,5),new Vector2(30,10)),stamped?mint:new Color("ff9357"));
        }
        if(Night)for(int i=0;i<Crossings.Length;i++){
            var p=MapPoint(0,Crossings[i]);
            map.DrawLine(p-Vector2.Right*15,p+Vector2.Right*15,signals[i].AlbedoColor,5);
            map.DrawCircle(p+Vector2.Right*24,5,signals[i].AlbedoColor,true,-1,true);
        }
        if(mission==Mission.Slalom)for(int i=0;i<Gates.Length;i++){
            var g=Gates[i];
            var p=MapPoint(g.X,g.Z);
            map.DrawCircle(p,7,i<nextGate?roadTint:mint,true,-1,true);
            map.DrawCircle(p,3,navy);
        }
        var end=ribbon[^1];
        map.DrawRect(new Rect2(end-new Vector2(16,9),new Vector2(32,18)),mint);
        for(int i=0;i<6;i++)
            map.DrawRect(new Rect2(end+new Vector2(i*5-15,i%2==0?-5:0),new Vector2(5,5)),navy);
        DrawPace();
        var current=MapPoint(truck.Position.X,truck.Position.Z);
        map.DrawCircle(current,11,navy,true,-1,true);
        markerArrow[0]=current+Vector2.Up.Rotated(-yaw)*10;
        markerArrow[1]=current+new Vector2(7,7).Rotated(-yaw);
        markerArrow[2]=current+new Vector2(0,4).Rotated(-yaw);
        markerArrow[3]=current+new Vector2(-7,7).Rotated(-yaw);
        map.DrawColoredPolygon(markerArrow,Colors.White);
    }
    void UpdateMap(){
        UpdatePace();
        if(!showMap)return;
        map.QueueRedraw();
        if(ParkingView){ParkingReadout();return;}
        mapCaption.Text=(usingPad?"↑":Shortcut(Key.Tab))+L("   ROTA","   ROUTE");
        float z=truck.Position.Z;
        float nearest=Destination;
        string label="Park";
        void Consider(float marker,string text){
            if(marker<z && marker>nearest){nearest=marker;label=text;}
        }
        foreach(float bump in Bumps)Consider(bump,L("Tümsek","Bump"));
        if(HasStop)Consider(Stalls[unloaded].Z,L("Durak","Stop"));
        if(Seaside && !stamped)Consider(TollZ,L("Gümrük","Customs"));
        if(Night)foreach(float crossing in Crossings)Consider(crossing+4.6f,L("Işık","Signal"));
        if(mission==Mission.Slalom && nextGate<Gates.Length)Consider(Gates[nextGate].Z,L("Kapı","Gate"));
        float remaining=Mathf.Abs(z-nearest);
        bool urgent=false;
        // A gate or a green signal can hide a braking point further down the road.
        void Warn(float marker,float limit){
            float distance=z-marker;
            if(distance<=0 || speed<=limit || distance>=StoppingDistance(limit)+speed*.4f)return;
            if(!urgent || distance<remaining)remaining=distance;
            urgent=true;
        }
        foreach(float bump in Bumps)Warn(bump,15/3.6f);
        if(HasStop)Warn(Stalls[unloaded].Z,0);
        if(Seaside && !stamped)Warn(TollZ,0);
        if(Night)for(int i=0;i<Crossings.Length;i++)
            if(cycles[i]%9>=3)Warn(Crossings[i]+4.6f,0);
        Warn(Destination,0);
        if(HasStop && z<Stalls[unloaded].Z-2.1f){
            nextMarker.Modulate=danger;
            nextMarker.Text=L("GERİ","REVERSE")+$"  {Stalls[unloaded].Z-z:0} m";
            return;
        }
        nextMarker.Modulate=urgent?danger:amber;
        nextMarker.Text=urgent?L($"FREN   {remaining:0} m",$"BRAKE   {remaining:0} m"):$"{label}   {remaining:0} m";
    }
    float StoppingDistance(float target)=>Mathf.Max(0,(speed*speed-target*target)/(2*BrakeRate));
    void SwitchMap(){
        showMap=!showMap;
        map.Visible=showMap;
        UpdateMap();
        SaveCareer();
    }
}
