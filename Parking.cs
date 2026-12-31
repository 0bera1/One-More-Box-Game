using Godot;

public partial class Main
{
    // Same dimensions and heading convention as InsideBay, with north up.
    const float ParkScale=8;
    static readonly Vector2 BayCenter=new(86,145);
    bool ParkingView=>truck.Position.Z-Destination<=9;
    Vector2 ParkingPoint(Vector3 p)=>BayCenter+new Vector2(p.X,p.Z-Destination)*ParkScale;
    void DrawParking(){
        var p=truck.Position;
        bool inside=InsideBay(p,yaw);
        var center=ParkingPoint(p);
        var target=new Rect2(BayCenter-new Vector2(3,4)*ParkScale,new Vector2(6,8)*ParkScale);
        map.DrawRect(new Rect2(38,45,96,200),roadTint);
        for(int side=-1;side<=1;side+=2){
            float x=86+side*HalfRoad*ParkScale;
            map.DrawLine(new Vector2(x,45),new Vector2(x,245),amber,2);
            for(int i=0;i<13;i++)
                map.DrawLine(new Vector2(86+side*24,48+15*i),new Vector2(86+side*24,55+15*i),Colors.White,1);
        }
        map.DrawRect(target,new Color("19665d"));
        map.DrawRect(target,mint,false,2);
        map.DrawLine(BayCenter-Vector2.Right*12,BayCenter+Vector2.Right*12,mint);
        map.DrawLine(BayCenter-Vector2.Up*12,BayCenter+Vector2.Up*12,mint);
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
        float dz=p.Z-Destination;
        bool inside=InsideBay(p,yaw);
        bool stop=speed>0 && dz<=StoppingDistance(0)+speed*.4f || speed<0 && -dz<=StoppingDistance(0)-speed*.4f;
        mapCaption.Text=(usingPad?"↑":"Tab")+L("   PARK","   PARKING");
        nextMarker.Modulate=stop?danger:inside?mint:amber;
        if(stop)nextMarker.Text=L("FREN","BRAKE");
        else if(inside)nextMarker.Text=parkTime>0?$"{Mathf.Min(100,parkTime*125):0}%":L("DUR","STOP");
        else if(dz< -4+HalfLength(yaw))nextMarker.Text=L("Geri","Reverse")+$"   {-dz:0.0} m";
        else if(Mathf.Abs(p.X)+HalfWidth(yaw)>3)
            nextMarker.Text=p.X>0?L("←  SOL","←  LEFT"):L("SAĞ  →","RIGHT  →");
        else nextMarker.Text=L("İleri","Forward")+$"   {dz:0.0} m";
    }
}
