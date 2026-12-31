using Godot;

public partial class Main
{
    float collisionCooldown;
    const float HalfRoad=5.8f;
    static float HalfWidth(float heading)=>1.2f*Mathf.Cos(heading)+2.4f*Mathf.Abs(Mathf.Sin(heading));
    static float HalfLength(float heading)=>2.4f*Mathf.Cos(heading)+1.2f*Mathf.Abs(Mathf.Sin(heading));
    bool InsideBay(Vector3 p,float heading)=>
        Mathf.Abs(p.X-Bay.X)+HalfWidth(heading)<=BayWidth && Mathf.Abs(p.Z-Bay.Z)+HalfLength(heading)<=BayDepth;

    void HitBarrier(float normalSpeed){
        if(normalSpeed<=1.5f || collisionCooldown>0)return;
        collisionCooldown=.65f;
        int severity=Mathf.CeilToInt((normalSpeed-1.5f)*2);
        int loss=Mathf.Min(condition,severity*LoadFragility*(tied?1:2));
        condition-=loss;
        impact=L($"Bariyere çarptın   •   −{loss} puan",$"Hit barrier   •   −{loss} points");
        impactTime=1.6f;
        Play(Effect.Bump);
    }
    Vector3 Advance(Vector3 start,float steer,float dt){
        collisionCooldown=Mathf.Max(0,collisionCooldown-dt);
        float turn=Mathf.Clamp(yaw+steer*speed*.17f*dt,-1.32f,1.32f);
        var step=new Basis(Vector3.Up,turn)*Vector3.Forward*speed*dt;
        var pos=start+step;
        if(Woodland && pos.Z>=Destination-9 && pos.Z<=-6)return ForestStep(start,pos,turn,dt);
        float limit=HalfRoad-HalfWidth(turn);
        if(Mathf.Abs(pos.X)>limit){
            // Keep the component parallel to the rail and ease the cab away.
            float side=Mathf.Sign(pos.X);
            float normal=Mathf.Max(0,step.X*side/dt);
            HitBarrier(normal);
            if(normal>0){
                speed*=Mathf.Cos(turn);
                turn=Mathf.MoveToward(turn,0,dt*2.7f);
            }
            limit=HalfRoad-HalfWidth(turn);
            pos.X=side*limit;
        }
        if(pos.Z<Destination-9 || pos.Z> -6){
            HitBarrier(Mathf.Abs(step.Z)/dt);
            pos.Z=Mathf.Clamp(pos.Z,Destination-9,-6);
            speed=0;
        }
        yaw=turn;
        return pos;
    }
    string ParkingAdvice(Vector3 p){
        if(parkTime>0)return L($"Park ediliyor   •   %{Mathf.Min(100,parkTime*125):0}",$"Parking   •   {Mathf.Min(100,parkTime*125):0}%");
        if(p.Z<Destination-4+HalfLength(yaw))return L("S ile geri gel","S to reverse");
        if(Mathf.Abs(p.X)+HalfWidth(yaw)>3)return p.X>0?L("Biraz sola yanaş","Move slightly left"):L("Biraz sağa yanaş","Move slightly right");
        if(p.Z>Destination+4-HalfLength(yaw))return L("Kamyonetin tamamını yeşil alana getir","Move the entire truck into the green zone");
        return L("Freni basılı tut","Hold the brake");
    }
}
