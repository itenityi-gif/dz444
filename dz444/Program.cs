using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

/* public class Form1 : Form
{
    TextBox tb;
    Button btn;
    FlowLayoutPanel panel;
    Random rnd = new Random();

    public Form1()
    {
        tb = new TextBox { Width = 50 };
        btn = new Button { Text = "Старт" };
        panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 200 };

        btn.Click += Start;

        Controls.Add(tb);
        Controls.Add(btn);
        Controls.Add(panel);
    }

    void Start(object sender, EventArgs e)
    {
        panel.Controls.Clear();
        int count = int.Parse(tb.Text);

        for (int i = 0; i < count; i++)
        {
            ProgressBar pb = new ProgressBar { Width = 200 };
            panel.Controls.Add(pb);

            new Thread(() =>
            {
                pb.ForeColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
                for (int v = 0; v <= 100; v += rnd.Next(1, 10))
                {
                    Invoke(() => pb.Value = Math.Min(v, 100));
                    Thread.Sleep(rnd.Next(100, 300));
                }
            }).Start();
        }
    }

    [STAThread]
    static void Main()
    {
        Application.Run(new Form1());
    }
}





ProgressBar[] horses = new ProgressBar[5];
Random rnd = new Random();

void StartRace()
{
    for (int i = 0; i < 5; i++)
    {
        int index = i;
        horses[i].Value = 0;

        new Thread(() =>
        {
            while (horses[index].Value < 100)
            {
                Invoke(() => horses[index].Value += rnd.Next(1, 10));
                Thread.Sleep(rnd.Next(100, 300));
            }
            MessageBox.Show($"Кінь {index + 1} фінішував!");
        }).Start();
    }
}





async void StartFib(int limit)
{
    await Task.Run(() =>
    {
        long a = 0, b = 1;
        while (a <= limit)
        {
            Invoke(() => listBox1.Items.Add(a));
            long temp = a + b;
            a = b;
            b = temp;
            Thread.Sleep(100);
        }
    });
}





async Task<int> CountWord(string path, string word)
{
    string text = await File.ReadAllTextAsync(path);
    return Regex.Matches(text, word).Count;
}




//async Task SearchDir(string dir, string word)
{
    foreach (string file in Directory.GetFiles(dir, "*.*", SearchOption.AllDirectories))
    {
        string text = await File.ReadAllTextAsync(file);
        int count = Regex.Matches(text, word).Count;

        if (count > 0)
        {
            listBox1.Items.Add(
                $"Файл: {Path.GetFileName(file)} | Шлях: {file} | К-сть: {count}");
        }
    }
}
*/