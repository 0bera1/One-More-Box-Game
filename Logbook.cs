using Godot;

public partial class Main
{
    readonly CanvasLayer book=new(){Layer=7};
    readonly Label[] awards=new Label[8];
    readonly Label[,] times=new Label[Routes.Length+1,3];
    readonly Label summary=new(),heading=new(),badgeCount=new(),recordTitle=new();
    Button logButton,closeBook;
    int badges,boxesMoved,newBadges;
    long grossIncome;

    int RecordSlot(int route,bool wet)=>route<5?route+(wet?5:0):route*2+(wet?1:0);
    bool HasTime(int route)=>bestMs[RecordSlot(route,false)]>0 || bestMs[RecordSlot(route,true)]>0;
    void CreditMilestones(){
        if(deliveries>0)badges|=1;
        if(perfect>=10)badges|=2;
        if(completedOrders>=3)badges|=4;
        if(HasTime((int)Mission.Slalom))badges|=8;
        if(HasTime((int)Mission.Port))badges|=16;
        if(HasTime((int)Mission.Forest))badges|=32;
        if(bestMs[RecordSlot((int)Mission.Coast,true)]>0)badges|=64;
    }
    void TrackCareer(int income){
        int previous=badges;
        grossIncome+=income;
        boxesMoved+=Count;
        CreditMilestones();
        if(condition==100 && Count==3)badges|=128;
        newBadges=System.Numerics.BitOperations.PopCount((uint)(badges & ~previous));
    }
    void BuildLogbook(){
        AddChild(book);
        book.Visible=false;
        var bg=new ColorRect{Color=new Color("081a2bbf")};
        book.AddChild(bg);
        bg.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var middle=new CenterContainer();
        book.AddChild(middle);middle.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var panel=new PanelContainer{CustomMinimumSize=new Vector2(1000,0)};
        middle.AddChild(panel);
        var style=new StyleBoxFlat{BgColor=new Color("102f42fa")};
        style.SetContentMarginAll(34);style.SetCornerRadiusAll(15);
        panel.AddThemeStyleboxOverride("panel",style);
        var stack=new VBoxContainer();
        panel.AddChild(stack);
        stack.AddThemeConstantOverride("separation",18);
        void AddLine(Container parent,Label line,int size,Color color){
            line.AddThemeFontSizeOverride("font_size",size);
            line.Modulate=color;
            parent.AddChild(line);
        }
        AddLine(stack,heading,31,amber);
        AddLine(stack,summary,18,Colors.White);
        stack.AddChild(new HSeparator());
        var columns=new HBoxContainer();
        columns.AddThemeConstantOverride("separation",40);
        stack.AddChild(columns);
        var left=new VBoxContainer();
        var right=new VBoxContainer();
        columns.AddChild(left);columns.AddChild(right);
        AddLine(left,recordTitle,21,mint);
        AddLine(right,badgeCount,21,mint);
        var grid=new GridContainer{Columns=3};
        grid.AddThemeConstantOverride("v_separation",12);
        left.AddChild(grid);
        for(int i=0;i<=Routes.Length;i++){
            for(int c=0;c<3;c++){
                var line=times[i,c]=new Label{CustomMinimumSize=new Vector2(c==0?142:112,0)};
                AddLine(grid,line,18,i==0?amber:Colors.White);
            }
        }
        right.AddThemeConstantOverride("separation",9);
        for(int i=0;i<awards.Length;i++)AddLine(right,awards[i]=new Label(),17,Colors.White);
        closeBook=ActionButton(stack,"",Key.Tab);
    }
    void OpenLogbook(){
        menu.Visible=false;
        book.Visible=true;
        heading.Text=L("KARİYER","CAREER")+$"     /     {cash} TL";
        summary.Text=L($"Teslimat {deliveries}    •    Kusursuz {perfect}    •    Vardiya {completedOrders/3}    •    0.21 sonrası    {boxesMoved} koli    /    {grossIncome} TL",
            $"Deliveries {deliveries}    •    Perfect {perfect}    •    Shifts {completedOrders/3}    •    Since 0.21    {boxesMoved} boxes    /    {grossIncome} TL");
        recordTitle.Text=L("En iyi sürüşler","Best drives");
        times[0,0].Text=L("Rota","Route");
        times[0,1].Text=L("Açık","Clear");
        times[0,2].Text=L("Yağmur","Rain");
        for(int i=0;i<Routes.Length;i++){
            times[i+1,0].Text=L(Routes[i],EnglishRoutes[i]);
            for(int j=0;j<2;j++){
                int ms=bestMs[RecordSlot(i,j==1)];
                times[i+1,j+1].Text=ms==0?"—":$"{ms/1000f:0.00} s";
            }
        }
        badgeCount.Text=L("Başarımlar","Achievements")+$"    {System.Numerics.BitOperations.PopCount((uint)badges)} / 8";
        string[] labels={
            L("İlk teslimatı bitir","Complete a delivery"),
            L("10 kusursuz teslimat yap","Make 10 perfect deliveries"),
            L("Bir vardiyayı tamamla","Complete a shift"),
            L("Slalomda üç kapıyı hasarsız geç","Clear all three gates and deliver intact"),
            L("Limanı ihlalsiz ve hasarsız bitir","Clear the port without violations or damage"),
            L("Ormanı hasarsız bitir","Deliver intact through the forest"),
            L("Yağmurlu sahilde onay al ve hasarsız teslim et","Clear customs in rain and deliver intact"),
            L("Üç koliyi birlikte hasarsız teslim et","Deliver three boxes intact in one trip")
        };
        for(int i=0;i<labels.Length;i++){
            bool earned=(badges & (1<<i))!=0;
            awards[i].Text=(earned?"✓    ":"○    ")+labels[i];
            awards[i].Modulate=earned?mint:new Color("b4c9d5");
        }
        closeBook.Text=usingPad?L("B    Dön","B    Return"):L("Tab    Dön","Tab    Return");
    }
    void LogbookKey(Key key){
        if(key!=Key.Tab && key!=Key.Escape && key!=Key.Enter)return;
        book.Visible=false;
        menu.Visible=true;
        RefreshMenu();
    }
}
