using Godot;

public partial class Main
{
    readonly CanvasLayer confirm=new(){Layer=10};
    readonly Label question=new(),consequence=new();
    bool closing;
    Button accept,decline;
    void BuildConfirmation(){
        AddChild(confirm);
        confirm.Visible=false;
        var shade=new ColorRect{Color=new Color("081a2bdc")};
        confirm.AddChild(shade);
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var center=new CenterContainer();
        confirm.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var panel=new PanelContainer{CustomMinimumSize=new Vector2(610,0)};
        var skin=new StyleBoxFlat{BgColor=new Color("102f42"),BorderColor=amber,BorderWidthTop=5};
        skin.SetCornerRadiusAll(14);
        skin.SetContentMarginAll(30);
        panel.AddThemeStyleboxOverride("panel",skin);
        center.AddChild(panel);
        var stack=new VBoxContainer();
        stack.AddThemeConstantOverride("separation",20);
        panel.AddChild(stack);
        stack.AddChild(question);
        question.AddThemeFontSizeOverride("font_size",27);
        question.Modulate=amber;
        stack.AddChild(consequence);
        consequence.AddThemeFontSizeOverride("font_size",17);
        var row=new HBoxContainer();
        row.AddThemeConstantOverride("separation",12);
        stack.AddChild(row);
        decline=ActionButton(row,"",Key.Escape);
        accept=ActionButton(row,"",Key.Enter);
    }
    void ConfirmExit(bool quit){
        closing=quit;
        menu.Visible=false;
        confirm.Visible=true;
        question.Text=quit?L("Oyundan çıkılsın mı?","Quit the game?"):L("Teslimat bırakılsın mı?","Abandon this job?");
        consequence.Text=quit && saveFailed?L("Kayıt kapalı. Kaydedilmemiş ilerleme kaybolacak.","Saving disabled. Unsaved progress will be lost."):
            briefing?L("Sonraki açılışta bu profille devam edersin.","Your current profile will open on the next launch."):
            L("Bu yük ve sürüş süresi sıfırlanır. Bu iş için ödeme alamazsın.","This load and drive time will reset. This job will not pay out.");
        ConfirmHints();
    }
    void ConfirmHints(){
        decline.Text=(usingPad?"B":"Esc")+L("   Vazgeç","   Cancel");
        accept.Text=(usingPad?"A":"Enter")+"   "+(closing?L("Çık","Quit"):L("Teslimatı bırak","Abandon job"));
    }
    void ConfirmKey(Key key){
        if(key==Key.Escape){
            confirm.Visible=false;
            menu.Visible=true;
            RefreshMenu();
        }else if(key==Key.Enter){
            if(closing){GetTree().Quit();return;}
            confirm.Visible=false;
            Reset();
            OpenMenu(true);
        }
    }
}
