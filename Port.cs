using Godot;

public partial class Main
{
    readonly StaticBody3D terminal=new();
    readonly Godot.Environment sky=new();
    readonly DirectionalLight3D sun=new();
    readonly Node3D headlights=new();
    static readonly float[] PortHumps={-24,-61};
    static readonly float[] Crossings={-39,-82};
    readonly Node3D[] lifts=new Node3D[2];
    readonly float[] cycles=new float[2];
    readonly StandardMaterial3D[] signals=new StandardMaterial3D[2];
    bool Night=>mission==Mission.Port;
    int violations;
    void BuildPort(){
        AddChild(terminal);
        truck.AddChild(headlights);
        const string ink="1c2d41",gold="ee9228";
        Block(terminal,V(0,-.15f,-66),V(75,.3f,108),"40485f",true);
        Block(terminal,V(0,1,-120),V(28,2,.4f),ink,true);
        string[] colors={"9a433f","138280","c88331","2b5c86"};
        foreach(int side in new[]{-1,1}){
            headlights.AddChild(new SpotLight3D{Position=V(side*.89f,.78f,-2.52f),RotationDegrees=V(-7,0,0),
                SpotRange=26,SpotAngle=25,LightColor=new Color("fff2c2"),LightEnergy=4});
            Block(terminal,V(side*5.55f,.015f,-66),V(.17f,.02f,108),"ffcb6b");
            for(int i=0;i<17;i++){
                float z=-16-i*6;
                Block(terminal,V(side*2.9f,.02f,z),V(.13f,.02f,2.6f),"f4f6ff");
                if(Mathf.Abs(z-Crossings[0])<5 || Mathf.Abs(z-Crossings[1])<5)continue;
                Block(terminal,V(side*6,.28f,z),V(.38f,.56f,5.8f),"d6a663",true);
                for(int level=0;level<1+(i*7+side+1)%3;level++){
                    var p=V(side*10,1.33f+2.66f*level,z);
                    Block(terminal,p,V(3,2.63f,5.85f),colors[(i+side+level+1)%4]);
                    foreach(int sign in new[]{-1,1})
                        Block(terminal,p+V(-side*1.51f,0,sign*2.75f),V(.1f,2.57f,.12f),ink);
                    Block(terminal,p+V(-side*1.52f,.53f,0),V(.07f,.2f,4.9f),"ddd4b8");
                }
                if(i%3!=0)continue;
                var pole=V(side*6.5f,0,z);
                Block(terminal,pole+V(0,3.5f,0),V(.16f,7,.16f),ink);
                Block(terminal,pole+V(-side,7,0),V(2.16f,.18f,.22f),ink);
                Block(terminal,pole+V(-side*2,6.9f,0),V(1.6f,.17f,.46f),"ffffff").MaterialOverride=
                    new StandardMaterial3D{ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,AlbedoColor=new Color("fff4c4")};
                terminal.AddChild(new OmniLight3D{Position=pole+V(-side*2,6.4f,0),OmniRange=13,LightEnergy=3,LightColor=new Color("ffd8a4")});
            }
        }
        for(int i=0;i<2;i++){
            float z=Crossings[i];
            signals[i]=new StandardMaterial3D{ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
            Block(terminal,V(0,.022f,z),V(29,.02f,4.5f),"30374a");
            Block(terminal,V(0,.04f,z+4.6f),V(10,.03f,.4f),"ffffdf");
            for(int j=-5;j<=5;j++)
                Block(terminal,V(j,.05f,z+3.9f),V(.68f,.03f,.48f),gold).MaterialOverride=signals[i];
            foreach(int side in new[]{-1,1}){
                Block(terminal,V(side*5,1.5f,z+4.5f),V(.2f,3,.2f),ink);
                Block(terminal,V(side*5,3,z+4.5f),V(.86f,.86f,.42f),gold).MaterialOverride=signals[i];
            }
            var lift=lifts[i]=new Node3D();
            terminal.AddChild(lift);
            Block(lift,V(0,.74f,0),V(2.6f,.92f,1.6f),gold);
            Block(lift,V(-.25f,1.75f,0),V(1.6f,1.13f,1.42f),"285267");
            Block(lift,V(-.25f,2.4f,0),V(1.8f,.18f,1.57f),gold);
            Block(lift,V(1.15f,1.6f,0),V(.19f,3,1.6f),ink);
            Block(lift,V(2,.36f,0),V(1.6f,.13f,1.5f),ink);
            Block(lift,V(2,1.14f,0),V(1.46f,1.42f,1.44f),"d7985a");
            Block(lift,V(2,1.14f,0),V(.14f,1.45f,1.47f),"fbe4ba");
            foreach(int axle in new[]{-1,1})
                lift.AddChild(new MeshInstance3D{Position=V(.8f*axle,.42f,0),RotationDegrees=V(90,0,0),
                    Mesh=new CylinderMesh{TopRadius=.42f,BottomRadius=.42f,Height=1.82f,Material=Paint("141a24")}});
        }
        MarkBumps(terminal,PortHumps);
    }
    void Lighting(){
        terminal.Visible=headlights.Visible=Night;
        terminal.CollisionLayer=Night?1u:0u;
        sky.BackgroundColor=new Color(Night?"152440":"99d5ed");
        sky.AmbientLightColor=new Color(Night?"abc9ff":"fff3e8");
        sky.AmbientLightEnergy=Night?.31f:.5f;
        sun.LightEnergy=Night?.16f:.57f;
        violations=0;
        cycles[0]=1;cycles[1]=6;
        if(Night)Traffic(truck.Position,0);
    }
    Vector3 Traffic(Vector3 p,float dt){
        if(!Night)return p;
        for(int i=0;i<2;i++){
            float old=truck.Position.Z-Crossings[i];
            float next=p.Z-Crossings[i];
            float cycle=cycles[i]%9;
            // Keep the crossing open until the rear bumper passes.
            if(Mathf.Abs(old)>4.6f || cycle<4)
                cycles[i]=(cycles[i]+dt)%18;
            cycle=cycles[i]%9;
            int direction=cycles[i]<9?1:-1;
            bool red=cycle>4.5f;
            signals[i].AlbedoColor=red?new Color("ff3e35"):cycle>=3?amber:mint;
            var lift=lifts[i];
            lift.Rotation=V(0,direction<0?Mathf.Pi:0,0);
            float t=Mathf.Clamp((cycle-4.5f)/4.5f,0,1);
            lift.Position=V(direction*Mathf.Lerp(-11,11,Mathf.SmoothStep(0,1,t)),0,Crossings[i]);
            if(!red || Mathf.Abs(old)<=4.6f || Mathf.Abs(next)>4.6f)continue;
            if(Mathf.Abs(speed)>1.5f){
                violations++;
                HitBarrier(Mathf.Abs(speed));
                impact=L("Kırmızı ışık   •   Liman primi iptal","Red light   •   Port bonus lost");
                impactTime=2;
            }
            speed=0;
            p.Z=Crossings[i]+Mathf.Sign(old)*4.61f;
        }
        return p;
    }
    string SignalHint(){
        for(int i=0;i<2;i++){
            float d=truck.Position.Z-Crossings[i];
            if(d<=4.6f)continue;
            float cycle=cycles[i]%9;
            return $"{d-4.6f:0} m   •   "+(cycle>4.5f?L($"DUR   {9-cycle:0.0} sn",$"STOP   {9-cycle:0.0} s"):
                cycle>=3?L("Yavaşla","Slow down"):L("Geç","Go"));
        }
        return L("Rıhtıma yanaş","Park at the dock");
    }
}
