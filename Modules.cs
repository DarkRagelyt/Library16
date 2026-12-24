using System.Media;
namespace Library16;

public class AudioNotifier
{
    private static SoundPlayer Load(string name) => new(Path.Combine(AppContext.BaseDirectory, "media", name));
    private readonly SoundPlayer beep = Load("beep.wav"), welcome = Load("welcome.wav"), error = Load("error.wav");
    public void PlayBeep() => beep.Play();
    public void PlayWelcome() => welcome.Play();
    public void PlayError() => error.Play();
}

public class DocViewer(RichTextBox box)
{
    public string? Current { get; private set; }
    public void Show(string text) { Current = null; box.Text = text; box.Visible = true; }
    public void ShowFile(string name)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "help", name);
        Show(File.Exists(path) ? File.ReadAllText(path) : "Документ не найден: " + name);
        Current = name;
    }
    public void Close() { Current = null; box.Visible = false; }
}

// перелистывание обложек: таймер сам останавливается после нескольких кадров
public class AnimationManager(PictureBox box, System.Windows.Forms.Timer timer)
{
    private readonly Color[] covers = { Color.SteelBlue, Color.IndianRed, Color.SeaGreen, Color.Peru };
    private int frame;
    public void Start() { frame = 0; timer.Start(); }
    public void Stop() => timer.Stop();
    public void NextFrame()
    {
        var image = new Bitmap(box.Width, box.Height);
        using (var g = Graphics.FromImage(image))
        using (var brush = new SolidBrush(covers[frame % covers.Length]))
        {
            int width = 40 + (frame % 4) * 30;
            g.FillRectangle(brush, (box.Width - width) / 2, 10, width, box.Height - 20);
        }
        box.Image?.Dispose();
        box.Image = image;
        if (++frame >= 12) Stop();
    }
}
