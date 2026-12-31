using Godot;
using System.Collections.Generic;

public partial class Main
{
    enum Effect { Engine, Cardboard, Buckle, Snap, Bump, Receipt, Click, Rain }
    readonly Dictionary<Effect,AudioStreamPlayer> sounds=new();
    int volume=60;
    Button volumeButton;
    const int SampleRate=22050;

    static AudioStreamWav MakeSound(Effect effect){
        bool loop=effect is Effect.Engine or Effect.Rain;
        int count=loop?(effect==Effect.Rain?4:1)*SampleRate:effect switch{
            Effect.Click=>1500, Effect.Buckle=>4200, Effect.Receipt=>10500, _=>7800
        };
        byte[] samples=new byte[count*2];
        var random=new System.Random(107+(int)effect);
        float low=0;
        for(int i=0;i<count;i++){
            float t=(float)i/SampleRate, phase=t*Mathf.Tau;
            float noise=(float)random.NextDouble()*2-1;
            low+=.17f*(noise-low);
            float value=effect switch{
                Effect.Rain=>(.34f*low+.045f*noise)*(.8f+.1f*Mathf.Sin(phase*.75f)+.08f*Mathf.Cos(phase*1.25f)),
                Effect.Engine=>.31f*Mathf.Sin(phase*48+.22f*Mathf.Sin(phase*8))
                    +.19f*Mathf.Sin(phase*96)+.07f*Mathf.Sin(phase*144)
                    +.18f*low*(1-Mathf.Cos(phase*24)),
                Effect.Cardboard=>(.8f*low+.13f*noise)*Mathf.Exp(-10*t),
                Effect.Buckle=>(.24f*Mathf.Sin(phase*1240)+.35f*noise)*Mathf.Exp(-65*(t%.08f)),
                Effect.Snap=>.81f*noise*Mathf.Exp(-38*t)+.33f*Mathf.Sin(phase*(350-410*t))*Mathf.Exp(-12*t),
                Effect.Bump=>(.62f*Mathf.Sin(phase*(99-112*t))+.46f*low)*Mathf.Exp(-14*t),
                Effect.Receipt=>t<.24f?.52f*low*(.6f+.4f*Mathf.Sin(phase*35)):
                    .24f*Mathf.Sin(phase*1870)*Mathf.Exp(-20*(t-.24f)),
                _=>(.43f*low+.2f*Mathf.Sin(phase*730))*Mathf.Exp(-81*t)
            };
            if(!loop)value*=Mathf.Min(1,Mathf.Min(i,count-1-i)/28f);
            short pcm=(short)(Mathf.Clamp(value,-1,1)*32767);
            samples[2*i]=(byte)pcm;
            samples[2*i+1]=(byte)(pcm>>8);
        }
        return new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,
            MixRate=SampleRate,Data=samples,LoopEnd=count,
            LoopMode=loop?AudioStreamWav.LoopModeEnum.Forward:AudioStreamWav.LoopModeEnum.Disabled};
    }
    void BuildSounds(){
        foreach(Effect effect in System.Enum.GetValues<Effect>()){
            var player=new AudioStreamPlayer{Stream=MakeSound(effect)};
            AddChild(player);
            sounds[effect]=player;
        }
        ApplyVolume();
    }
    void ApplyVolume(){
        foreach(var pair in sounds){
            pair.Value.VolumeDb=volume==0?-80:Mathf.LinearToDb(volume/100f)-(pair.Key==Effect.Engine?12:4);
            if(volume==0)pair.Value.Stop();
        }
        volumeButton.Text=volume==0?L("M    Ses kapalı","M    Muted"):L($"M    Ses %{volume}",$"M    Sound {volume}%");
    }
    void Play(Effect effect){
        Vibrate(effect);
        if(volume>0 && !testing && !uiTesting)sounds[effect].Play();
    }
    void EngineSound(){
        var shower=sounds[Effect.Rain];
        if(!rain || done || Paused || volume==0 || testing || uiTesting || IsPreview){
            if(shower.Playing)shower.Stop();
        }else{
            shower.VolumeDb=Mathf.LinearToDb(volume/100f)-(driving || player.Position.Z<0?9:19);
            if(!shower.Playing)shower.Play();
        }
        var engine=sounds[Effect.Engine];
        if(!driving || done || Paused || volume==0 || testing || uiTesting || IsPreview){
            if(engine.Playing)engine.Stop();
            return;
        }
        engine.PitchScale=.85f+Mathf.Abs(speed)*.105f;
        if(!engine.Playing)engine.Play();
    }
}
