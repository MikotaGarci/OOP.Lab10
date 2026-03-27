using System;
using System.Threading;
using System.Windows.Forms;

namespace Lab10
{
    public partial class Form1 : Form
    {
        // Потоки та прапорці
        Thread t1, t2, t3;
        bool run1 = false, run2 = false, run3 = false;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        // Потік 1 (KHUFU)
        private void btnStart1_Click(object sender, EventArgs e)
        {
            if (!run1) // Запускаємо, тільки якщо ще не запущений
            {
                run1 = true;
                t1 = new Thread(Method1_KHUFU);
                t1.Start();
            }
        }

        private void btnStop1_Click(object sender, EventArgs e)
        {
            run1 = false;
        }

        private void Method1_KHUFU()
        {
            while (run1)
            {
                string block = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
                this.Invoke((MethodInvoker)delegate {
                    rtb1.AppendText($"[KHUFU] Блок: {block}\n");
                    rtb1.ScrollToCaret();
                });
                Thread.Sleep(300);
            }
        }

        // Потік 2 (HAVAL)
        private void btnStart2_Click(object sender, EventArgs e)
        {
            if (!run2)
            {
                run2 = true;
                t2 = new Thread(Method2_HAVAL);
                t2.Start();
            }
        }

        private void btnStop2_Click(object sender, EventArgs e)
        {
            run2 = false;
        }

        private void Method2_HAVAL()
        {
            while (run2)
            {
                byte[] hashBytes = new byte[16];
                rnd.NextBytes(hashBytes);
                string hash = BitConverter.ToString(hashBytes).Replace("-", "").Substring(0, 16);

                this.Invoke((MethodInvoker)delegate {
                    rtb2.AppendText($"[HAVAL] Хеш: {hash}\n");
                    rtb2.ScrollToCaret();
                });
                Thread.Sleep(400);
            }
        }

        // Потік 3 (ГОСТ)
        private void btnStart3_Click(object sender, EventArgs e)
        {
            if (!run3)
            {
                run3 = true;
                t3 = new Thread(Method3_GOST);
                t3.Start();
            }
        }

        private void btnStop3_Click(object sender, EventArgs e)
        {
            run3 = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Method3_GOST()
        {
            while (run3)
            {
                string signature = Guid.NewGuid().ToString().Replace("-", "").Substring(0, 12).ToLower();
                this.Invoke((MethodInvoker)delegate {
                    rtb3.AppendText($"[ГОСТ] ЕЦП: {signature}\n");
                    rtb3.ScrollToCaret();
                });
                Thread.Sleep(500);
            }
        }

        // Кнопки для всіх потоків
        private void btnStartAll_Click(object sender, EventArgs e)
        {
            btnStart1.PerformClick();
            btnStart2.PerformClick();
            btnStart3.PerformClick();
        }

        private void btnStopAll_Click(object sender, EventArgs e)
        {
            btnStop1.PerformClick();
            btnStop2.PerformClick();
            btnStop3.PerformClick();
        }

        //Закриття вікна
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Зупиняємо потоки
            run1 = false;
            run2 = false;
            run3 = false;
            base.OnFormClosing(e);
        }
    }
}