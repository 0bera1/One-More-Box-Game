using Godot;

public partial class Main
{
    bool rain;
    Button weatherButton;
    readonly CpuParticles3D drops=new();
    readonly Node3D pavement=new();
    ShaderMaterial wet;
    // The first five dry and wet slots were shipped with 0.19.
    int RecordId=>(int)mission<5?(int)mission+(rain?5:0):2*(int)mission+(rain?1:0);
    int RainPay=>rain && condition==100 && !lost?60:0;
    float BrakeRate=>rain?9:14;
    void BuildWeather(){
        AddChild(pavement);
        wet=new ShaderMaterial{Shader=new Shader{Code=@"
shader_type spatial;
render_mode unshaded;
uniform bool forest_road;
varying vec2 p;
void vertex(){p=(MODEL_MATRIX*vec4(VERTEX,1.0)).xz;}
void fragment(){
    if(forest_road){
        float s=sin(clamp((-p.y-20.0)/120.0,0.0,1.0)*6.2831853);
        if(abs(p.x-9.0*s*s*s)>5.7)discard;
    }
    float drift=sin(3.0*p.x+0.2*p.y+cos(0.6*p.y));
    float glint=sin(p.y*27.0+TIME*3.0+drift)*0.5+0.5;
    float puddle=smoothstep(0.12,0.75,drift*0.6+0.4*sin(p.y*3.0));
    vec2 uv=fract(p*2.4)-0.5;
    float age=fract(TIME*1.3+dot(floor(p*2.4),vec2(0.836,0.753)));
    float ring=(1.0-smoothstep(0.01,0.052,abs(length(uv)-age*0.39)))*(1.0-age);
    ALBEDO=vec3(0.5,0.76,0.86);
    ALPHA=puddle*(0.08+glint*0.15+ring*0.45);
}"}};
        var surface=Block(pavement,V(0,.006f,-45),V(11,.003f,78),"38627c");
        surface.MaterialOverride=wet;
        drops.Amount=1400;
        drops.Lifetime=.6;
        drops.Preprocess=.6;
        drops.EmissionShape=CpuParticles3D.EmissionShapeEnum.Box;
        drops.EmissionBoxExtents=V(9,0,14);
        drops.Direction=V(-.09f,-1,0);
        drops.Spread=2;
        drops.InitialVelocityMin=15;
        drops.InitialVelocityMax=17;
        drops.Gravity=V(0,-2,0);
        drops.Mesh=new BoxMesh{Size=V(.012f,.19f,.012f),Material=new StandardMaterial3D{
            ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency=BaseMaterial3D.TransparencyEnum.Alpha,AlbedoColor=new Color("cceaf775")}};
        drops.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;
        AddChild(drops);
    }
    void SetWeather(){
        pavement.Visible=rain;
        wet.SetShaderParameter("forest_road",Woodland);
        drops.Visible=drops.Emitting=rain && !testing;
        float length=-Destination+3;
        var patch=pavement.GetChild<MeshInstance3D>(0);
        patch.Scale=V(Woodland?2.8f:1,1,length/78f);
        patch.Position=V(0,.006f,-6-length/2);
        if(!rain)return;
        headlights.Visible=true;
        if(!Night){
            sky.BackgroundColor=new Color("7c9bb4");
            sky.AmbientLightColor=new Color("c6e2f6");
            sun.LightEnergy=.27f;
        }
        RainPosition();
    }
    void RainPosition(){
        if(rain)drops.Position=V(0,8,Mathf.Min(-14.5f,truck.Position.Z-4));
    }
    void WeatherChoice(){
        weatherButton.Visible=briefing;
        weatherButton.Text=(usingPad?"LS":"T")+L("    Hava     /     ","    Weather     /     ")+
            (rain?L("Yağmur    •    Erken frenle    •    Hasarsız teslimata +60 TL",
                "Rain    •    Brake early    •    +60 TL for an intact load"):L("Açık","Clear"));
    }
}
