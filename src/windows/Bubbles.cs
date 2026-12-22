using System;
using System.Windows;
using System.Windows.Media;

// Retained WPF visuals behind the pet. Coordinates use the sprite's 192 x 208 canvas.
sealed class Bubbles : FrameworkElement
{
    const int Drifting = 5, Burst = 6;
    internal static readonly Drawing Shell = MakeShell();
    static readonly Matrix Hidden = new Matrix(0, 0, 0, 0, 0, 0);
    readonly VisualCollection children;
    readonly MatrixTransform[] transforms = new MatrixTransform[Drifting + Burst];
    long burstAt = -1;

    public Bubbles()
    {
        children = new VisualCollection(this);
        IsHitTestVisible = false;
        Focusable = false;
        for (int i = 0; i < transforms.Length; i++)
        {
            transforms[i] = new MatrixTransform(Hidden);
            var node = new DrawingVisual { Opacity = 0, Transform = transforms[i] };
            using (var dc = node.RenderOpen()) dc.DrawDrawing(Shell);
            children.Add(node);
        }
    }

    protected override int VisualChildrenCount { get { return children.Count; } }
    protected override Visual GetVisualChild(int index) { return children[index]; }

    static Drawing MakeShell()
    {
        var film = new RadialGradientBrush();
        film.GradientStops.Add(new GradientStop(Color.FromArgb(5, 198, 225, 255), 0));
        film.GradientStops.Add(new GradientStop(Color.FromArgb(24, 150, 218, 255), .65));
        film.GradientStops.Add(new GradientStop(Color.FromArgb(83, 138, 184, 255), .93));
        film.GradientStops.Add(new GradientStop(Color.FromArgb(106, 225, 196, 255), 1));
        var rim = new LinearGradientBrush { StartPoint = new Point(.18, 0), EndPoint = new Point(.82, 1) };
        rim.GradientStops.Add(new GradientStop(Color.FromArgb(245, 247, 255, 255), 0));
        rim.GradientStops.Add(new GradientStop(Color.FromArgb(213, 100, 208, 255), .34));
        rim.GradientStops.Add(new GradientStop(Color.FromArgb(175, 147, 143, 242), .7));
        rim.GradientStops.Add(new GradientStop(Color.FromArgb(239, 255, 201, 240), 1));
        var gleam = new Pen(Brushes.White, 1.65) {
            StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round
        };
        var group = new DrawingGroup();
        using (var dc = group.Open())
        {
            dc.DrawEllipse(film, new Pen(rim, 1.1), new Point(), 9.4, 9.4);
            dc.DrawGeometry(null, gleam, Geometry.Parse("M -7,-2.8 Q -5.8,-6.4 -2.2,-7.1"));
            dc.DrawEllipse(Brushes.White, null, new Point(-7, .45), .8, .8);
            dc.DrawGeometry(null, new Pen(new SolidColorBrush(Color.FromArgb(192, 245, 250, 255)), 1),
                Geometry.Parse("M 1.8,7.4 Q 6.2,6.4 7.3,2.6"));
        }
        group.Freeze();
        return group;
    }

    internal static double Ease(double u)
    {
        if (u <= 0) return 0;
        if (u >= 1) return 1;
        return u * u * (3 - 2 * u);
    }

    void Place(int i, double x, double y, double radius, double opacity, double scale)
    {
        var node = (DrawingVisual)children[i];
        node.Opacity = opacity;
        if (opacity <= 0) { transforms[i].Matrix = Hidden; return; }
        double r = radius * scale / 10;
        transforms[i].Matrix = new Matrix(r, 0, 0, r, x * scale, y * scale);
    }

    void Drift(int i, long t, int cycle, double offset, double x, double low, double high,
               double size, double sway, double scale)
    {
        double phase = (t % cycle / (double)cycle + offset) % 1;
        double wave = Math.Sin(phase * 7.6 + i * 1.9);
        double alpha = Ease(phase / .18) * Ease((1 - phase) / .24);
        Place(i, x + sway * wave, low + (high - low) * phase,
            size * (.90 + .12 * phase), (.75 + .06 * wave) * alpha, scale);
    }

    public void Pop(long t) { burstAt = t; }

    public void Tick(long t)
    {
        double scale = Math.Min(RenderSize.Width / 192, RenderSize.Height / 208);
        if (scale <= 0) return;
        Drift(0, t, 7800, .36,  15, 144, 16,  7.4, 4.8, scale);
        Drift(1, t, 6400, .60,  37, 101, 10,  4.6, 6.5, scale);
        Drift(2, t, 8900, .71, 151, 118, 14, 10.0, 8.3, scale);
        Drift(3, t, 7200, .26, 177, 127, 12,  5.3, 4.0, scale);
        Drift(4, t, 5900, .48,  89,  55,  9,  3.9, 9.2, scale);

        if (burstAt < 0 || t < burstAt) return;
        long age = t - burstAt;
        for (int j = 0; j < Burst; j++)
        {
            int i = Drifting + j;
            double phase = (age - 48 * j) / 1050.0;
            if (phase <= 0 || phase >= 1)
            {
                if (((DrawingVisual)children[i]).Opacity > 0) Place(i, 0, 0, 0, 0, scale);
                continue;
            }
            int lane = j / 2;
            double side = j % 2 == 0 ? -1 : 1;
            double travel = 1 - (1 - phase) * (1 - phase);
            double x = 96 + side * (22 + (60 - 20 * lane) * travel);
            double y = 91 - (39 + 19 * lane) * travel + 4 * Math.Sin(j + phase * 4);
            double size = (5.5 + 1.8 * Math.Sin(j * 2)) * (.62 + .5 * travel);
            Place(i, x, y, size, .91 * Ease(phase * 6) * Ease((1 - phase) * 3), scale);
        }
        if (age >= 1290) burstAt = -1;
    }
}


// A foreground bubble is tied to the mouth until it separates and rises.
// Both visuals are retained and non-interactive, including as they pop.
sealed class NapLayer : FrameworkElement
{
    static readonly Drawing Sparkles = MakeSparkles();
    readonly VisualCollection visuals;
    readonly MatrixTransform balloon = new MatrixTransform();
    readonly MatrixTransform splash = new MatrixTransform();
    readonly DrawingVisual puff, stars;
    internal bool HasPuff { get { return puff.Opacity > 0 || stars.Opacity > 0; } }

    public NapLayer()
    {
        visuals = new VisualCollection(this);
        IsHitTestVisible = false;
        Focusable = false;
        puff = Add(Bubbles.Shell, balloon);
        stars = Add(Sparkles, splash);
    }

    protected override int VisualChildrenCount { get { return visuals.Count; } }
    protected override Visual GetVisualChild(int i) { return visuals[i]; }

    DrawingVisual Add(Drawing drawing, MatrixTransform transform)
    {
        var visual = new DrawingVisual { Opacity = 0, Transform = transform };
        using (var dc = visual.RenderOpen()) dc.DrawDrawing(drawing);
        visuals.Add(visual);
        return visual;
    }

    static Drawing MakeSparkles()
    {
        var drawing = new DrawingGroup();
        var sky = new SolidColorBrush(Color.FromRgb(126, 208, 255));
        var rose = new SolidColorBrush(Color.FromRgb(252, 191, 224));
        using (var dc = drawing.Open())
        {
            dc.DrawGeometry(Brushes.White, null, Geometry.Parse("M -5,-10 Q -4.8,-7.2 -2.5,-7 Q -4.8,-6.8 -5,-4 Q -5.2,-6.8 -7.5,-7 Q -5.2,-7.2 -5,-10 Z"));
            dc.DrawEllipse(sky, null, new Point(4.5,-7), 1.05, 1.05);
            dc.DrawEllipse(rose, null, new Point(-8.5,2), .95, .95);
            dc.DrawEllipse(Brushes.White, null, new Point(8,2), 1.25, 1.25);
            dc.DrawEllipse(sky, null, new Point(-1,7.5), .85, .85);
        }
        drawing.Freeze();
        return drawing;
    }

    public void Hide()
    {
        if (HasPuff) puff.Opacity = stars.Opacity = 0;
    }

    public void Tick(long asleep, double mouthX, double mouthY)
    {
        double scale = Math.Min(RenderSize.Width / 192, RenderSize.Height / 208);
        if (asleep < 600 || scale <= 0) { Hide(); return; }
        // A small exhale every two or three breaths. Vary the rise and size.
        int span = (int)((asleep - 600) % 26600);
        int lane = span < 7600 ? 0 : span < 19000 ? 1 : 2;
        int ms = span - (lane == 0 ? 0 : lane == 1 ? 7600 : 19000);
        int untilPop = 2900 + 150 * lane;
        if (ms >= untilPop + 300) { Hide(); return; }
        double grow = Bubbles.Ease(ms / 790.0);
        double flight = Math.Min(1, Math.Max(0, (ms - 860.0) / (untilPop - 860.0)));
        double pop = Math.Max(0, (ms - untilPop) / 300.0);
        double size = lane == 1 ? 8.1 : lane == 2 ? 10.0 : 9.2;
        double radius = (1 + grow * (size - 1)) * (1 + .08 * flight);
        double x = mouthX - .77 * radius - (38 + lane * 2) * flight * (2 - flight);
        double y = mouthY + .33 * radius + 5.4 * Math.Sin(6.28 * flight)
                   - (92 - 8 * lane) * flight * flight - pop * 3;
        double shape = .032 * Math.Sin(ms * .009);
        double r = radius * scale / 10;
        balloon.Matrix = new Matrix(r * (1 + shape), 0, 0, r * (1 - shape), x * scale, y * scale);
        puff.Opacity = .98 * Bubbles.Ease(ms / 160.0) * (1 - Bubbles.Ease(pop * 4));
        if (pop > 0)
        {
            r *= .87 + .86 * (2 - pop) * pop;
            splash.Matrix = new Matrix(r, 0, 0, r, x * scale, y * scale);
            stars.Opacity = Bubbles.Ease(pop * 5) * (1 - Bubbles.Ease(pop));
        }
        else stars.Opacity = 0;
    }
}
