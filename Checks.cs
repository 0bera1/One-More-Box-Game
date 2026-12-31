using Godot;
public partial class Main
{
    Vector3 TestMove()=>frame>=460 && frame<639?Vector3.Forward:Vector3.Zero;
    int run;
    void TestStep(){
        frame++;
        if(frame==1400 && run==0){
            if(!done || condition!=42 || cash!=50 || strapHealth!=12){GD.PrintErr($"FAIL tied {condition} {cash} {strapHealth}");GetTree().Quit(1);return;}
            GD.Print("PASS tied delivery ",truck.Position);
            Reset();run=1;frame=451;
        }
        void Check(bool ok,string label){
            if(!ok){GD.PrintErr($"FAIL {frame} {label} {box.Position} {player.Position}");GetTree().Quit(1);}
        }
        if(frame==1){
            Check(Damage(3,false)==0,"safe speed");
            Check(Damage(-5,false)==6 && Damage(5,true)==3,"reverse and strap");
        }
        if(frame<=400){
            int step=frame%20;
            if(step==1){Check(Target(),"pick");toggle=true;}
            if(step==6)box.AngularVelocity=Vector3.Up*2;
            if(step==9){Check(held,"held");toggle=true;}
            if(step==19){Check(!held,"release");if(frame==19)Check(Mathf.Abs(box.Rotation.Y)>.01f,"rotation");}
        }
        if(frame==401){GD.Print("20 pickup/release cycles passed");Reset();}
        if(frame==405){
            player.Position=V(2,.02f,1.1f);cam.Rotation=Vector3.Zero;
            box.Position=V(2,1.56f,.6f);Grip(true);
        }
        if(frame>407 && frame<450)Check(box.Position.Z>.37f,"wall");
        if(frame==450){GD.Print("wall passed");Reset();}
        if(frame==455)toggle=true;
        if(frame==459)cam.Rotation=Vector3.Zero;
        if(frame==640){Check(held && box.Position.Z< -3.9f,"door");toggle=true;}
        if(frame==800){Check(settled>.65f,"load");if(run==0)Tie(true);toggle=true;}
        if(frame==810)Check(driving,"start");
        if(frame==1400 && run==1){
            Check(lost && !done && cash==50 && Payment()==0,"free load");
            GD.Print("Fast unstrapped load lost: ",lost);
            Reset();run=2;frame=451;
        }
        if(frame==2200){
            if(!done || lost || condition!=100 || cash!=170){
                GD.PrintErr("FAIL slow delivery or payment");GetTree().Quit(1);return;
            }
            GD.Print("Slow unstrapped delivery: ",done);
            Reset();Upgrade();
            Check(!reinforced && cash==170,"insufficient money");
            SelectJob(1);CrossBump(5);
            Check(condition==88 && Payment()==184,"fragile");
            Reset();SelectJob(2);Tie(true);CrossBump(12);CrossBump(12);
            Check(!tied && !box.Freeze && !strap.Visible && strapHealth==0,"strap break");
            Reset();cash=400;Upgrade();Upgrade();
            Check(cash==50 && reinforced,"upgrade once");
            Tie(true);CrossBump(12);CrossBump(12);
            Check(tied && strapHealth==12 && Payment()==75,"reinforced heavy");
        }
        if(frame==2201){
            GD.Print("PASS contracts, payments, strap break and upgrade");
            GetTree().Quit();
        }
    }
}
