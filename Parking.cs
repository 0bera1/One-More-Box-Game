using Godot;

public partial class Main
{
    // Same dimensions and heading convention as InsideBay, with north up.
    const float ParkScale=8;
    static readonly Vector2 BayCenter=new(86,145);
    Vector3 Bay=>HasStop?Stalls[unloaded]:V(0,0,Destination);
    float BayWidth=>HasStop?2.5f:3;
    float BayDepth=>HasStop?4.5f:4;
    bool ParkingView=>Mathf.Abs(truck.Position.Z-Bay.Z)<=9;
    Vector2 ParkingPoint(Vector3 p)=>BayCenter+new Vector2(p.X,p.Z-Bay.Z)*ParkScale;
    void DrawParking(){
        var p=truck.Position;
        bool inside=InsideBay(p,yaw);
        var center=ParkingPoint(p);
        var half=new Vector2(BayWidth,BayDepth)*ParkScale;
        var target=new Rect2(ParkingPoint(Bay)-half,half*2);
        map.DrawRect(new Rect2(38,45,96,200),roadTint);
        for(int side=-1;side<=1;side+=2){
            float x=86+side*HalfRoad*ParkScale;
            map.DrawLine(new Vector2(x,45),new Vector2(x,245),amber,2);
            for(int i=0;i<13;i++)
                map.DrawLine(new Vector2(86+side*24,48+15*i),new Vector2(86+side*24,55+15*i),Colors.White,1);
        }
        map.DrawRect(target,new Color(HasStop?"99511d":"19665d"));
        map.DrawRect(target,HasStop?amber:mint,false,2);
        map.DrawLine(ParkingPoint(Bay)-Vector2.Right*12,ParkingPoint(Bay)+Vector2.Right*12,mint);
        map.DrawLine(ParkingPoint(Bay)-Vector2.Up*12,ParkingPoint(Bay)+Vector2.Up*12,mint);
        map.DrawSetTransform(center,-yaw,Vector2.One);
        var size=new Vector2(1.2f,2.4f)*ParkScale;
        var body=new Rect2(-size,size*2);
        map.DrawRect(body,inside?mint:amber);
        map.DrawRect(body,navy,false,2);
        map.DrawRect(new Rect2(-6,-12,12,5),navy);
        map.DrawRect(new Rect2(-6,0,12,14),navy);
        map.DrawLine(new Vector2(-5,-23),new Vector2(0,-28),Colors.White,2,true);
        map.DrawLine(new Vector2(5,-23),new Vector2(0,-28),Colors.White,2,true);
        map.DrawSetTransform(Vector2.Zero,0,Vector2.One);
    }
    void ParkingReadout(){
        var p=truck.Position;
        float dz=p.Z-Bay.Z;
        float progress=HasStop?unloading*100:parkTime*125;
        bool inside=InsideBay(p,yaw);
        bool stop=speed>0 && dz<=StoppingDistance(0)+speed*.4f || speed<0 && -dz<=StoppingDistance(0)-speed*.4f;
        mapCaption.Text=(usingPad?"↑":Shortcut(Key.Tab))+(HasStop?L("   DURAK","   DROP"):L("   PARK","   PARKING"));
        nextMarker.Modulate=stop?danger:inside?mint:amber;
        if(stop)nextMarker.Text=L("FREN","BRAKE");
        else if(inside)nextMarker.Text=progress>0?$"{Mathf.Min(100,progress):0}%":L("DUR","STOP");
        else if(dz< -BayDepth+HalfLength(yaw))nextMarker.Text=L("Geri","Reverse")+$"   {-dz:0.0} m";
        else if(Mathf.Abs(p.X-Bay.X)+HalfWidth(yaw)>BayWidth)
            nextMarker.Text=p.X>Bay.X?L("←  SOL","←  LEFT"):L("SAĞ  →","RIGHT  →");
        else nextMarker.Text=L("İleri","Forward")+$"   {dz:0.0} m";
    }
}
