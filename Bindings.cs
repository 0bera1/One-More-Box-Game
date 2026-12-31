using Godot;
using System;

public partial class Main
{
    static readonly Key[] Actions={Key.W,Key.S,Key.A,Key.D,Key.E,Key.Q,Key.G,Key.F,Key.C,Key.Tab,Key.H,Key.Space,Key.Shift,Key.R};
    static readonly string[] TurkishActions={"İleri / Gaz","Geri","Sol","Sağ","Al / Bırak / Sür","Kayış","Ek koli","Hedefe dön","Kamera","Rota haritası","Rekor takibi","Fren","Yavaş sür","Başa dön (basılı tut)"};
    static readonly string[] EnglishActions={"Forward / Gas","Reverse","Left","Right","Grab / Drop / Drive","Strap","Extra box","Face target","Camera","Route map","Best pace","Brake","Slow drive","Reset (hold)"};
    readonly Key[] bindings=(Key[])Actions.Clone(),draft=(Key[])Actions.Clone();
    readonly Button[] bindingButtons=new Button[Actions.Length];
    readonly CanvasLayer keyboard=new(){Layer=9};
    readonly Label bindHelp=new();
    int selectedBinding;
    bool picking,fromOptions;
    static bool AllowedKey(Key k)=>k is >=Key.A and <=Key.Z and not Key.U ||
        k is Key.Up or Key.Down or Key.Left or Key.Right or Key.Shift or Key.Ctrl or Key.Space or Key.Tab;
    static Key Physical(InputEventKey k)=>k.PhysicalKeycode==Key.None?k.Keycode:k.PhysicalKeycode;
    Key Bound(Key original){
        int i=Array.IndexOf(Actions,original);
        return i<0?original:bindings[i];
    }
    Key GameplayKey(InputEventKey k){
        var physical=Physical(k);
        int i=Array.IndexOf(bindings,physical);
        if(i>=0)return Actions[i];
        if(physical==Key.U)return Key.U;
        return k.Keycode==Key.U || Array.IndexOf(Actions,k.Keycode)>=0?Key.None:k.Keycode;
    }
    string DisplayKey(Key key)=>key switch{
        Key.Space=>L("Boşluk","Space"),Key.Up=>"↑",Key.Down=>"↓",Key.Left=>"←",Key.Right=>"→",
        _=>OS.GetKeycodeString(!testing && !uiTesting && key is >=Key.A and <=Key.Z?DisplayServer.KeyboardGetLabelFromPhysical(key):key)
    };
    readonly string[] keyNames=new string[Actions.Length];
    void RefreshShortcuts(){
        for(int i=0;i<Actions.Length;i++)keyNames[i]=DisplayKey(bindings[i]);
    }
    string Shortcut(Key k)=>keyNames[Array.IndexOf(Actions,k)];
    string MoveKeys=>Shortcut(Key.W)+Shortcut(Key.A)+Shortcut(Key.S)+Shortcut(Key.D);
    void ReadBindings(ConfigFile cfg){
        Array.Copy(Actions,bindings,Actions.Length);
        if(!cfg.HasSection("controls"))return;
        for(int i=0;i<Actions.Length;i++){
            var v=cfg.GetValue("controls",Actions[i].ToString(),(long)Actions[i]);
            if(v.VariantType!=Variant.Type.Int)return;
            var k=(Key)v.AsInt64();
            if(!AllowedKey(k) || Array.IndexOf(draft,k,0,i)>=0)return;
            draft[i]=k;
        }
        Array.Copy(draft,bindings,bindings.Length);
    }
    void WriteBindings(ConfigFile cfg){
        for(int i=0;i<bindings.Length;i++)cfg.SetValue("controls",Actions[i].ToString(),(long)bindings[i]);
    }
    void BuildKeyboard(){
        AddChild(keyboard);
        keyboard.Visible=false;
        var dim=new ColorRect{Color=new Color("081a2bea")};
        keyboard.AddChild(dim);
        dim.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var center=new CenterContainer();
        keyboard.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var panel=new PanelContainer{CustomMinimumSize=new Vector2(920,0)};
        var style=new StyleBoxFlat{BgColor=new Color("102f42"),BorderWidthTop=5,BorderColor=amber};
        style.SetCornerRadiusAll(14);
        style.SetContentMarginAll(28);
        panel.AddThemeStyleboxOverride("panel",style);
        center.AddChild(panel);
        var stack=new VBoxContainer();
        panel.AddChild(stack);
        stack.AddThemeConstantOverride("separation",16);
        var header=new Label{Modulate=amber};
        header.AddThemeFontSizeOverride("font_size",28);
        stack.AddChild(header);
        Localize(()=>header.Text=L("KLAVYE   /   Yükleme ve sürüş","KEYBOARD   /   Loading and driving"));
        var grid=new GridContainer{Columns=2};
        grid.AddThemeConstantOverride("h_separation",16);
        grid.AddThemeConstantOverride("v_separation",8);
        stack.AddChild(grid);
        for(int i=0;i<Actions.Length;i++){
            int index=i;
            var b=bindingButtons[i]=ActionButton(grid,"",Key.Enter);
            b.ButtonDown+=()=>{selectedBinding=index;picking=false;};
        }
        stack.AddChild(bindHelp);
        bindHelp.Modulate=mint;
        var row=new HBoxContainer();
        stack.AddChild(row);
        var reset=ActionButton(row,"",Key.Backspace);
        var cancel=ActionButton(row,"",Key.Escape);
        var apply=ActionButton(row,"",Key.F4);
        Localize(()=>{
            reset.Text=L("Varsayılan tuşlar","Restore defaults");
            cancel.Text=L("Esc   Vazgeç","Esc   Cancel");
            apply.Text=L("F4   Kaydet","F4   Save");
        });
    }
    void OpenKeyboard(){
        fromOptions=options.Visible;
        keyboard.Visible=true;
        options.Visible=menu.Visible=false;
        selectedBinding=0;
        picking=false;
        Array.Copy(bindings,draft,bindings.Length);
        ShowBindings();
    }
    void ShowBindings(){
        for(int i=0;i<draft.Length;i++){
            bool current=i==selectedBinding;
            var b=bindingButtons[i];
            b.Text=L(TurkishActions[i],EnglishActions[i])+"     /     "+(current && picking?"…":DisplayKey(draft[i]));
            b.Modulate=current?mint:Colors.White;
            ((StyleBoxFlat)b.GetThemeStylebox("normal")).BgColor=new Color(current?"097566":"1d465e");
        }
        bindHelp.Text=picking?L("Yeni tuşa bas. Dolu tuşlar yer değiştirir. Esc ile vazgeç.","Press a key. Assigned keys swap places. Esc cancels."):
            L("Yön tuşlarıyla seç, Enter ile değiştir. Menü tuşları sabittir.","Use arrows to select and Enter to change. Menu shortcuts stay fixed.");
    }
    void BindingKey(Key k){
        if(picking && k is not (Key.Backspace or Key.F4)){
            if(k==Key.Escape)picking=false;
            else if(AllowedKey(k)){
                int used=Array.IndexOf(draft,k);
                if(used>=0)draft[used]=draft[selectedBinding];
                draft[selectedBinding]=k;
                picking=false;
            }else{
                bindHelp.Text=L("A–Z (U hariç), oklar, Tab, Ctrl, Shift veya Boşluk seç.","Choose A–Z (except U), arrows, Tab, Ctrl, Shift or Space.");
                return;
            }
        }else if(k==Key.F4 || k==Key.Escape){
            if(k==Key.F4){
                Array.Copy(draft,bindings,bindings.Length);
                RefreshShortcuts();
                UpdateKeys();
                SaveCareer();
            }
            keyboard.Visible=false;
            if(fromOptions)ShowOptions();
            else{menu.Visible=true;RefreshMenu();}
            return;
        }else if(k==Key.Backspace){
            Array.Copy(Actions,draft,draft.Length);
            picking=false;
        }else if(k==Key.Enter)picking=true;
        else if(k==Key.Left || k==Key.Right)selectedBinding^=1;
        else if(k==Key.Up || k==Key.Down)selectedBinding=(selectedBinding+draft.Length+(k==Key.Up?-2:2))%draft.Length;
        ShowBindings();
    }
}
