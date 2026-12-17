using System.Diagnostics;
using System.Numerics;
using static System.MathF;

internal sealed class Simulator : Form
{
    readonly System.Windows.Forms.Timer timer = new() { Interval = 32 };
    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly List<(Vector3 position, Brush color)> stars = new();
    readonly Font label = new("Segoe UI", 11, FontStyle.Bold);
    float orbit, spin, height = 4, zoom = 1;
    bool observerMoves = true, diskMoves;

    static Vector3 Eye(float t, float h) =>
        new(15 * Cos(t), 15 * Sin(t), 3 + h * Sin(3 * t));

    // Camera points at the origin. World Z defines the vertical.
    static Vector3 View(Vector3 point, Vector3 eye)
    {
        var forward = Vector3.Normalize(-eye);
        var right = Vector3.Normalize(Vector3.Cross(forward, Vector3.UnitZ));
        var up = Vector3.Cross(right, forward);
        var d = point - eye;
        return new(Vector3.Dot(d, right), Vector3.Dot(d, up), Vector3.Dot(d, forward));
    }

    [STAThread]
    static void Main(string[] args)
    {
        if (args.Contains("--test"))
        {
            for (int i = 0; i < 360; i++)
            {
                var eye = Eye(i * PI / 180, 8);
                var center = View(Vector3.Zero, eye);
                if (!(Vector3.Distance(center, new(0, 0, eye.Length())) < 0.0001f &&
                      View(eye * 2, eye).Z < 0 && View(Vector3.UnitZ, eye).Y > 0))
                    throw new InvalidOperationException("Proyección incorrecta");
            }
            ApplicationConfiguration.Initialize();
            using var demo = new Simulator();
            using var frame = new Bitmap(demo.Width, demo.Height);
            demo.DrawToBitmap(frame, demo.ClientRectangle);
            return;
        }
        ApplicationConfiguration.Initialize();
        Application.Run(new Simulator());
    }

    Simulator()
    {
        Text = "Galaxiaplanism   /   Laboratorio de perspectiva";
        ClientSize = new(1160, 740);
        MinimumSize = new(900, 600);
        BackColor = Color.FromArgb(7, 13, 27);
        ForeColor = Color.White;
        Font = new("Segoe UI", 10);
        DoubleBuffered = true;
        var random = new Random(42);
        for (int i = 0; i < 4500; i++)
        {
            float r = 6 * MathF.Sqrt(random.NextSingle());
            float a = i % 3 * Tau / 3 + 2 * Log(1 + r) + (random.NextSingle() - .5f) * .55f;
            float z = (random.NextSingle() - .5f) * .32f;
            stars.Add((new(r * Cos(a), r * Sin(a), z),
                i % 9 == 0 ? Brushes.Wheat : i % 4 == 0 ? Brushes.White : Brushes.CornflowerBlue));
        }
        timer.Tick += (_, _) =>
        {
            float dt = Math.Min(.1f, (float)clock.Elapsed.TotalSeconds);
            clock.Restart();
            if (observerMoves) orbit = (orbit + dt * .22f) % Tau;
            if (diskMoves) spin = (spin + dt * .14f) % Tau;
            if (observerMoves || diskMoves) Invalidate();
        };
        timer.Start();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.O: observerMoves = !observerMoves; break;
            case Keys.G: diskMoves = !diskMoves; break;
            case Keys.Up: height = Min(8, height + .5f); break;
            case Keys.Down: height = Max(0, height - .5f); break;
            case Keys.Add: case Keys.Oemplus: zoom = Min(2, zoom + .1f); break;
            case Keys.Subtract: case Keys.OemMinus: zoom = Max(.5f, zoom - .1f); break;
            case Keys.R: orbit = spin = 0; height = 4; zoom = 1; observerMoves = true; diskMoves = false; break;
        }
        Invalidate();
        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        int w = ClientSize.Width, h = ClientSize.Height;
        int split = w * 2 / 3, half = (h - 104) / 2;
        var eye = Eye(orbit, height);
        var rotation = Matrix4x4.CreateRotationZ(spin);
        g.DrawString("GALAXIAPLANISM    /    Laboratorio de perspectiva", label, Brushes.White, 18, 12);
        g.DrawString($"O   Observador: {(observerMoves ? "móvil" : "fijo")}      G   Galaxia: {(diskMoves ? "móvil" : "fija")}", Font, Brushes.Aquamarine, 18, h - 58);
        g.DrawString($"↑ ↓   Amplitud vertical: {height:F1}       + / −   Zoom: {zoom:F1}×       R   Reiniciar", Font, Brushes.LightSteelBlue, 18, h - 32);
        PanelView(new(14, 46, split - 21, 2 * half - 6), 0, "01    Cielo aparente");
        PanelView(new(split + 5, 46, w - split - 19, half - 9), 1, "02    Planta · XY");
        PanelView(new(split + 5, 46 + half, w - split - 19, half - 6), 2, "03    Perfil · XZ");

        void PanelView(Rectangle box, int mode, string title)
        {
            g.DrawRectangle(Pens.DarkSlateGray, box);
            g.DrawString(title, label, Brushes.LightSteelBlue, box.X + 12, box.Y + 8);
            box.Y += 36;
            box.Height -= 36;
            g.SetClip(box);
            float cx = box.X + box.Width / 2f, cy = box.Y + box.Height / 2f;
            float scale = Min(box.Width, box.Height) / 34f;
            PointF Map(Vector3 p) => new(cx + scale * p.X, cy - scale * (mode == 1 ? p.Y : p.Z));
            if (mode != 0)
            {
                var prev = Map(Eye(0, height));
                for (int i = 1; i <= 240; i++)
                {
                    var next = Map(Eye(i * Tau / 240, height));
                    g.DrawLine(Pens.Teal, prev, next);
                    prev = next;
                }
                var marker = Map(eye);
                g.DrawLine(Pens.DarkSlateGray, marker.X, marker.Y, cx, cy);
                g.FillEllipse(Brushes.Aquamarine, marker.X - 4, marker.Y - 4, 8, 8);
            }
            foreach (var star in stars)
            {
                var p = Vector3.Transform(star.position, rotation);
                if (mode == 0)
                {
                    var v = View(p, eye);
                    if (v.Z <= .01f) continue;
                    float k = box.Width * zoom / v.Z;
                    g.FillRectangle(star.color, cx + k * v.X, cy - k * v.Y, 2, 2);
                }
                else
                {
                    var q = Map(p);
                    g.FillRectangle(star.color, q.X, q.Y, 1, 1);
                }
            }
            g.FillEllipse(Brushes.Gold, cx - 3, cy - 3, 6, 6);
            g.ResetClip();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { timer.Dispose(); label.Dispose(); }
        base.Dispose(disposing);
    }
}