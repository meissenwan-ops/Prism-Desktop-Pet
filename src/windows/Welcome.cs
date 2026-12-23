using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// The caller persists the choice only after ShowDialog() returns true.
sealed class Welcome : Window
{
    public int Palette { get; private set; }
    public int Hue { get { return (int)Math.Round(tint.Value); } }
    public string PetName { get { return nameBox.Text.Trim(); } }

    readonly string[] labels = { Lang.T("春水流光"), Lang.T("深蓝毛绒"), Lang.T("浅樱粉") };
    static readonly string[] washes = { "#E2F7F6", "#E8EBFF", "#FAEBF2" };
    static readonly Brush ink = ColorBrush("#182F4D");
    static readonly Brush secondary = ColorBrush("#526784");
    static readonly Brush accent = ColorBrush("#3859C4");
    static readonly Brush line = ColorBrush("#D6DEEF");
    readonly BitmapSource[] originals;
    readonly Image[] previews = new Image[3];
    readonly Button[] options = new Button[3];
    readonly TextBlock[] marks = new TextBlock[3];
    readonly TextBox nameBox = new TextBox();
    readonly Slider tint = new Slider();
    readonly StackPanel setup = new StackPanel();
    readonly StackPanel review = new StackPanel();
    readonly int[] hues = new int[3];
    public int[] Hues { get { return (int[])hues.Clone(); } }
    readonly Image[] reviewed = new Image[3];
    readonly TextBlock[] amounts = new TextBlock[3];
    readonly Border[] frames = new Border[3];
    readonly CheckBox acknowledged = new CheckBox();
    readonly TextBlock adjust = LabelText("",14,ink,true);
    readonly TextBlock hueValue = LabelText("", 13, accent);
    readonly TextBlock finalName = LabelText("", 27, ink);
    readonly TextBlock finalShade = LabelText("", 14, secondary);
    readonly TextBlock hint = LabelText(Lang.T("1–12 个字符"), 12, secondary);
    Button confirm;

    static Brush ColorBrush(string hex)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        brush.Freeze();
        return brush;
    }

    static TextBlock LabelText(string text, double size, Brush foreground, bool strong = false)
    {
        return new TextBlock {
            Text = text, FontSize = size, Foreground = foreground,
            VerticalAlignment = VerticalAlignment.Center,
            FontWeight = strong ? FontWeights.SemiBold : FontWeights.Normal,
            TextWrapping = TextWrapping.Wrap
        };
    }

    static Grid Pair(FrameworkElement left, FrameworkElement right, double gap)
    {
        var g = new Grid { Margin = new Thickness(0, gap, 0, 0) };
        g.ColumnDefinitions.Add(new ColumnDefinition());
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(right, 1);
        g.Children.Add(left);
        g.Children.Add(right);
        return g;
    }

    static Button ActionButton(string id, object content, bool primary, double corner)
    {
        var b = new Button {
            Content = content, FontWeight = FontWeights.SemiBold, FontSize = 14,
            Background = primary ? accent : Brushes.White,
            Foreground = primary ? Brushes.White : ink,
            BorderBrush = primary ? accent : line, BorderThickness = new Thickness(1),
            Cursor = Cursors.Hand, Height = 44,
            HorizontalContentAlignment = HorizontalAlignment.Center
        };
        AutomationProperties.SetAutomationId(b, id);
        var border = new FrameworkElementFactory(typeof(Border));
        border.SetValue(Border.CornerRadiusProperty, new CornerRadius(corner));
        border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Control.BackgroundProperty));
        border.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Control.BorderBrushProperty));
        border.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Control.BorderThicknessProperty));
        var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
        presenter.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
        presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Stretch);
        presenter.SetValue(TextBlock.TextAlignmentProperty, TextAlignment.Center);
        border.AppendChild(presenter);
        var template = new ControlTemplate(typeof(Button)) { VisualTree = border };
        var hover = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
        hover.Setters.Add(new Setter(Border.OpacityProperty, .88));
        var press = new Trigger { Property = ButtonBase.IsPressedProperty, Value = true };
        press.Setters.Add(new Setter(Border.OpacityProperty, .72));
        template.Triggers.Add(hover);
        template.Triggers.Add(press);
        b.Template = template;
        return b;
    }

    void Header(StackPanel parent, string heading, string step)
    {
        var number = new Border {
            Background = ColorBrush("#EAF0FF"), CornerRadius = new CornerRadius(14),
            VerticalAlignment = VerticalAlignment.Center, Padding = new Thickness(12, 5, 12, 5),
            Child = LabelText(step, 12, accent, true)
        };
        var rightHeader = new StackPanel { Orientation = Orientation.Horizontal };
        if(parent==setup) {
            var lang=ActionButton("Language",Lang.SwitchName,false,9);
            lang.Width=84;lang.Height=29;lang.FontSize=12;lang.Margin=new Thickness(0,0,9,0);
            lang.Click+=delegate { LanguageChanged=true;Lang.Toggle();Close(); };
            rightHeader.Children.Add(lang);
        }
        rightHeader.Children.Add(number);
        parent.Children.Add(Pair(LabelText(heading, Lang.English ? 22 : 25, ink, true), rightHeader, 0));
    }

    internal bool LanguageChanged {get;private set;}
    internal void Restore(Welcome previous){
        nameBox.Text=previous.nameBox.Text;
        Array.Copy(previous.Hues,hues,3);
        SelectColor(previous.Palette);
    }
    public Welcome(BitmapSource[] pictures)
    {
        originals = pictures;
        Title = Lang.T("Prism  ·  小鲸鱼领养");
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        ResizeMode = ResizeMode.NoResize;
        Background = ColorBrush("#F8FAFE");
        FontFamily = new FontFamily(Lang.English ? "Segoe UI, Microsoft YaHei UI" : "Microsoft YaHei UI, Microsoft YaHei, Segoe UI");
        UseLayoutRounding = true;
        TextOptions.SetTextFormattingMode(this, TextFormattingMode.Ideal);
        var content = new Grid { Width = 516 };
        content.Children.Add(setup);
        content.Children.Add(review);
        review.Visibility = Visibility.Collapsed;
        BuildSetup();
        BuildReview();
        SelectColor(0);

        // Keep both steps the same size, also on a laptop with high display scaling.
        setup.Measure(new Size(516, Double.PositiveInfinity));
        double needed = Math.Ceiling(setup.DesiredSize.Height) + 8;
        content.MinHeight = needed;
        var padded = new Border { Background = Background, Child = content, Padding = new Thickness(28, 21, 28, 18) };
        var box = new Viewbox { Child = padded, Stretch = Stretch.Uniform,
            StretchDirection = StretchDirection.DownOnly };
        Content = box;
        var work = SystemParameters.WorkArea;
        double factor = Math.Min(1, Math.Min((work.Width - 36) / 572, (work.Height - 78) / (needed + 39)));
        Width = Math.Ceiling(572 * factor) + 16;
        Height = Math.Ceiling((needed + 39) * factor) + 44;
        Loaded += delegate { nameBox.Focus(); };
        PreviewKeyDown += delegate(object sender, KeyEventArgs e) {
            if (e.Key == Key.Escape) {
                e.Handled = true;
                if (review.IsVisible) Edit(); else Close();
            } else if (e.Key == Key.Enter && e.IsRepeat) e.Handled = true;
        };
    }

    void BuildSetup()
    {
        Header(setup, Lang.T("分别调整三套配色"), "01  /  02");
        var choices = new UniformGrid { Rows = 1, Columns = 3, Margin = new Thickness(-5, 14, -5, 0) };
        for (int i = 0; i < 3; i++) {
            int index = i;
            var tile = new Grid();
            var pic = previews[i] = new Image { Height = 130, Width = 125, Margin = new Thickness(0, 3, 0, 0),
                VerticalAlignment = VerticalAlignment.Top, Stretch = Stretch.Uniform };
            RenderOptions.SetBitmapScalingMode(pic, BitmapScalingMode.HighQuality);
            tile.Children.Add(pic);
            var label = LabelText(labels[i], 14, ink, true);
            label.HorizontalAlignment = HorizontalAlignment.Center;
            label.VerticalAlignment = VerticalAlignment.Bottom;
            label.Margin = new Thickness(0, 0, 0, 10);
            tile.Children.Add(label);
            var mark = marks[i] = LabelText("✓", 14, Brushes.White, true);
            mark.FontFamily = new FontFamily("Segoe UI Symbol");
            mark.TextAlignment = TextAlignment.Center;
            mark.Width = mark.Height = 21;
            mark.Background = accent;
            mark.HorizontalAlignment = HorizontalAlignment.Right;
            mark.VerticalAlignment = VerticalAlignment.Top;
            mark.Margin = new Thickness(0, 8, 8, 0);
            tile.Children.Add(mark);
            var option = options[i] = ActionButton("Color" + i, tile, false, 15);
            option.Height = 172;
            tile.Height = 168;
            option.Margin = new Thickness(5, 0, 5, 0);
            option.Background = ColorBrush(washes[i]);
            option.BorderThickness = new Thickness(2);
            option.Click += delegate { SelectColor(index); };
            AutomationProperties.SetName(option, labels[i]);
            choices.Children.Add(option);
        }
        setup.Children.Add(choices);
        var reset = ActionButton("ResetHue", Lang.T("重置"), false, 7);
        reset.Height = 28;
        reset.Width = 58;
        reset.FontSize = 12;
        reset.Click += delegate { tint.Value = 0; };
        var right = new StackPanel { Orientation = Orientation.Horizontal };
        hueValue.Margin = new Thickness(0, 0, 10, 0);
        right.Children.Add(hueValue);
        right.Children.Add(reset);
        setup.Children.Add(Pair(adjust, right, 14));
        tint.Minimum = -180;
        tint.Maximum = 180;
        tint.LargeChange = 15;
        tint.SmallChange = tint.TickFrequency = 1;
        tint.IsSnapToTickEnabled = tint.IsMoveToPointEnabled = true;
        tint.Value = 0;
        tint.Margin = new Thickness(0, 4, 0, 0);
        tint.ValueChanged += delegate { UpdateTint(); };
        AutomationProperties.SetAutomationId(tint, "Hue");
        AutomationProperties.SetName(tint, Lang.T("微调色相"));
        setup.Children.Add(tint);
        setup.Children.Add(Pair(LabelText(Lang.T("它叫什么名字？"), 14, ink, true), hint, 17));
        nameBox.FontSize = 16;
        nameBox.Foreground = ink;
        nameBox.Background = Brushes.White;
        nameBox.BorderThickness = new Thickness(0);
        nameBox.MaxLength = 96;
        nameBox.VerticalContentAlignment = VerticalAlignment.Center;
        AutomationProperties.SetAutomationId(nameBox, "PetName");
        AutomationProperties.SetName(nameBox, Lang.T("小鲸鱼的名字"));
        var field = new Border { Background = Brushes.White, Child = nameBox, Height = 44,
            Margin = new Thickness(0, 7, 0, 0), CornerRadius = new CornerRadius(10),
            Padding = new Thickness(10, 2, 10, 2), BorderBrush = line, BorderThickness = new Thickness(1) };
        nameBox.GotKeyboardFocus += delegate { field.BorderBrush = accent; };
        nameBox.LostKeyboardFocus += delegate { field.BorderBrush = line; };
        nameBox.TextChanged += delegate { hint.Text = Lang.T("1–12 个字符"); hint.Foreground = secondary; };
        setup.Children.Add(field);
        var warning = LabelText(Lang.T("选中一只再调色，最后选中的配色将作为初始配色。"), 13, secondary);
        warning.Margin = new Thickness(0, 15, 0, 13);
        setup.Children.Add(warning);
        var next = ActionButton("Continue", Lang.T("核对名字和三套配色"), true, 11);
        next.IsDefault = true;
        next.Click += delegate {
            if (!Profile.ValidName(PetName)) {
                hint.Text = Lang.T("请输入 1–12 个有效字符");
                hint.Foreground = ColorBrush("#AC3544");
                nameBox.Focus();
                return;
            }
            finalName.Text = PetName;
            finalShade.Text = Lang.T("初始配色") + "  ·  " + labels[Palette];
            for (int i=0;i<3;i++) {
                reviewed[i].Source=previews[i].Source;
                frames[i].BorderBrush=i==Palette?accent:Brushes.Transparent;
                amounts[i].Text=labels[i]+"  "+hues[i].ToString("+0;-0;0")+"°";
            }
            acknowledged.IsChecked=false;
            confirm.IsEnabled=false;
            setup.Visibility=Visibility.Collapsed;
            review.Visibility=Visibility.Visible;
            acknowledged.Focus();
        };
        setup.Children.Add(next);
    }

    void BuildReview()
    {
        Header(review, Lang.T("确认名字和三套配色"), "02  /  02");
        var grid=new UniformGrid { Columns=3, Rows=1, Margin=new Thickness(-5,14,-5,14) };
        for(int i=0;i<3;i++){
            var item=new StackPanel();
            reviewed[i]=new Image {Width=120, Height=130, Stretch=Stretch.Uniform};
            RenderOptions.SetBitmapScalingMode(reviewed[i],BitmapScalingMode.HighQuality);
            item.Children.Add(reviewed[i]);
            amounts[i]=LabelText("",12,ink,true);
            amounts[i].TextAlignment=TextAlignment.Center;
            item.Children.Add(amounts[i]);
            frames[i]=new Border {Child=item, Background=ColorBrush(washes[i]), CornerRadius=new CornerRadius(15),
                Margin=new Thickness(5,0,5,0), Padding=new Thickness(0,4,0,9), BorderThickness=new Thickness(2)};
            grid.Children.Add(frames[i]);
        }
        review.Children.Add(grid);
        finalName.TextAlignment = finalShade.TextAlignment = TextAlignment.Center;
        finalName.MaxHeight = 78;
        finalName.TextTrimming = TextTrimming.CharacterEllipsis;
        review.Children.Add(finalName);
        finalShade.Margin = new Thickness(0, 4, 0, 18);
        review.Children.Add(finalShade);
        AutomationProperties.SetAutomationId(acknowledged,"Acknowledge");
        var checkText=LabelText(Lang.T("我已核对名字和三套配色，确认后不能再修改。"), 13, ink);
        checkText.MaxWidth=445;
        acknowledged.Content=checkText;
        acknowledged.VerticalContentAlignment=VerticalAlignment.Center;
        acknowledged.Padding=new Thickness(6,0,0,0);
        var warning = new Border { Background = ColorBrush("#E9EEFF"), CornerRadius = new CornerRadius(10),
            Padding = new Thickness(14, 13, 14, 13), Margin = new Thickness(0, 0, 0, 18), Child=acknowledged };
        review.Children.Add(warning);
        var back = ActionButton("Back", Lang.T("返回修改"), false, 11);
        back.Click += delegate { Edit(); };
        confirm = ActionButton("Confirm", Lang.T("确认并锁定"), true, 11);
        confirm.Width = 316;
        confirm.Margin = new Thickness(12, 0, 0, 0);
        confirm.IsEnabled=false;
        confirm.Opacity=.5;
        acknowledged.Checked+=delegate{confirm.IsEnabled=true;confirm.Opacity=1;};
        acknowledged.Unchecked+=delegate{confirm.IsEnabled=false;confirm.Opacity=.5;};
        confirm.Click += delegate {
            if(review.IsVisible && acknowledged.IsChecked==true && confirm.IsEnabled){
                confirm.IsEnabled=false;
                DialogResult=true;
            }
        };
        review.Children.Add(Pair(back, confirm, 0));
    }

    void Edit()
    {
        review.Visibility = Visibility.Collapsed;
        setup.Visibility = Visibility.Visible;
        nameBox.Focus();
    }

    void SelectColor(int index)
    {
        Palette = index;
        tint.Value=hues[index];
        adjust.Text=labels[index]+"  ·  "+Lang.T("微调色相");
        for (int i = 0; i < options.Length; ++i) {
            bool picked = index == i;
            options[i].BorderBrush = picked ? accent : Brushes.Transparent;
            AutomationProperties.SetItemStatus(options[i], picked ? Lang.T("已选中") : Lang.T("未选中"));
            marks[i].Visibility = picked ? Visibility.Visible : Visibility.Hidden;
            previews[i].Source = Coat.Tint(originals[i],hues[i]);
        }
        UpdateTint();
    }

    string Degrees() { return Hue.ToString("+0;-0;0") + "°"; }

    void UpdateTint()
    {
        hues[Palette]=Hue;
        hueValue.Text = Degrees();
        previews[Palette].Source = Hue == 0 ? originals[Palette] : Coat.Tint(originals[Palette], Hue);
    }
}
