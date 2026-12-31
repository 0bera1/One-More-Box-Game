using Godot;

public partial class Main
{
    readonly StaticBody3D town=new(),coast=new();
    readonly Node3D dock=new();
    static readonly float[] CoastHumps={-28,-76,-111};
    bool Seaside=>mission==Mission.Coast;
    float Destination=>Market?-108:Woodland?-155:Night?-107:Seaside?-135:-63;
    float[] Bumps=>Market?MarketBumps:Woodland?ForestBumps:Night?PortHumps:Seaside?CoastHumps:Humps;
    const float TollZ=-53;
    float stopTime;
    bool stamped;
    MeshInstance3D stopZone;

    void BuildCoast(){
        AddChild(coast);
        Block(coast,V(0,-.15f,-80),V(13,.3f,136),"64707d",true);
        var sea=Block(coast,V(0,-1.4f,-85),V(900,.25f,900),"268ca3");
        sea.MaterialOverride=new ShaderMaterial{Shader=new Shader{Code=@"
shader_type spatial;
render_mode unshaded, cull_back;
varying vec2 water;
void vertex(){
    water=(MODEL_MATRIX*vec4(VERTEX,1.0)).xz;
}
void fragment(){
    vec2 p=water;
    float d=length(CAMERA_POSITION_WORLD.xz-p);
    float a=sin(p.x*0.63+sin(p.y*0.84)+TIME*0.77);
    float b=sin(p.y*3.7+a*1.6+TIME*1.3);
    float foam=smoothstep(1.63,1.91,a+b)*(1.0-smoothstep(12.0,62.0,d));
    vec3 base=mix(vec3(0.055,0.51,0.63),vec3(0.13,0.69,0.71),0.5+0.5*a);
    vec3 tint=mix(base,vec3(0.52,0.84,0.88),smoothstep(25.0,140.0,d));
    ALBEDO=mix(tint,vec3(0.83,0.98,0.96),foam*0.85);
}"}};
        Block(coast,V(0,1,-148),V(13,2,.3f),"164941",true);
        foreach(int side in new[]{-1,1}){
            Block(coast,V(side*6,.25f,-80),V(.35f,.5f,136),"fff2cb",true);
            Block(coast,V(side*6,1,-80),V(.12f,.1f,136),"215969");
            Block(coast,V(side*5.45f,.01f,-80),V(.14f,.02f,136),"ffde8b");
            for(int i=0;i<23;i++){
                float z=-14-6*i;
                Block(coast,V(side*6,.76f,z),V(.14f,.54f,.14f),"215969");
                Block(coast,V(side*3,.013f,z),V(.13f,.025f,2.8f),"fff6de");
                Block(coast,V(side*(14+i%5*4),-1.25f,z),V(2+i%4,.025f,.26f),"93e2de");
            }
            for(int i=0;i<5;i++){
                var p=V(side*(13+i%3*7),-.9f,-26-24*i);
                Block(coast,p,V(3,.88f,7),i%2==0?"bb4c35":"203b52");
                Block(coast,p+V(0,.88f,.75f),V(2.6f,1.1f,3),"fff2db");
                Block(coast,p+V(0,1,.76f),V(2.65f,.46f,3.1f),"235065");
                Block(coast,p+V(0,2.4f,1),V(.12f,2,.12f),"fff2db");
                Block(coast,p+V(.48f,3,1),V(1,.58f,.08f),"f65d43");
            }
        }
        for(int i=-6;i<=6;i++){
            float h=6+(i*i*7)%13;
            Block(coast,V(i*11,h*.5f-2,-192+8*Mathf.Sin(i)),V(12,h,13),"779da7");
        }
        var basePos=V(-12,-1,-145);
        Block(coast,basePos,V(14,3,16),"877a68");
        for(int j=0;j<6;j++){
            float r=2.65f-.2f*j;
            coast.AddChild(new MeshInstance3D{Position=basePos+V(0,2.5f+2*j,0),
                Mesh=new CylinderMesh{BottomRadius=r,TopRadius=r-.2f,Height=2,RadialSegments=12,
                    Material=Paint(j%2==0?"fff1d5":"e55442")}});
        }
        Block(coast,basePos+V(0,14.3f,0),V(3.2f,1.6f,3.2f),"ffdb63");
        Block(coast,basePos+V(0,15.3f,0),V(4,.45f,4),"204659");
        stopZone=Block(coast,V(0,.026f,TollZ),V(9,.025f,7),"d96115");
        Block(coast,V(0,4,TollZ-4),V(11,1,.3f),"193b57");
        Sign(coast,"GÜMRÜK    /    1 sn DUR",V(0,4,TollZ-3.8f),.009f);
        foreach(int side in new[]{-1,1})
            Block(coast,V(side*5.4f,2,TollZ-4),V(.22f,4,.22f),"193b57");
        MarkBumps(coast,CoastHumps);
    }
    void SetScenery(){
        Lighting();
        SetWeather();
        forest.Visible=Woodland;
        forest.CollisionLayer=Woodland?1u:0u;
        ResetMarket();
        town.Visible=!Seaside && !Night && !Woodland && !Market;
        town.CollisionLayer=town.Visible?1u:0u;
        UpdateDockSign();
        coast.Visible=Seaside;
        coast.CollisionLayer=Seaside?1u:0u;
        dock.Position=V(0,0,Destination+63);
        stopTime=0;stamped=false;
        stopZone.MaterialOverride=null;
    }
    void Customs(Vector3 position,float dt){
        if(!Seaside || stamped)return;
        bool stopped=Mathf.Abs(position.Z-TollZ)<3.5f && Mathf.Abs(position.X)<3.3f && Mathf.Abs(speed)<.15f;
        stopTime=stopped?stopTime+dt:0;
        if(stopTime<1)return;
        stamped=true;
        stopZone.MaterialOverride=Paint("30be88");
        Play(Effect.Receipt);
        impact=L("Gümrük onayı alındı   •   Fenere devam et","Cleared customs   •   Continue to the lighthouse");
        impactTime=2;
    }
}
