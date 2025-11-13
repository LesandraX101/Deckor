using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;
using System.Data.SqlClient;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        // --- Счетчики и флаги состояния ---
        private int failedLoginAttempts = 0;      // кол-во неудачных авторизаций (логин/пароль)
        private int failedCaptchaAttempts = 0;    // кол-во неверных вводов капчи подряд
        private bool captchaShown = false;        // показана ли капча сейчас
        private bool softBlocked = false;         // блок на 3 минуты активен?
        private bool wasSoftBlocked = false;      // уже был блок на 3 минуты ранее?
        private DateTime blockUntil;              // до какого времени блок
        private readonly Timer blockTimer = new Timer();
        private string captchaText = "";
        public string ConnectionString = "Data Source=ADCLG1;Initial Catalog=СинявскаяАМ_УП;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            // начальные состояния визуальных элементов капчи/таймера
            textBox3.Visible = false;
            textBox4.Visible = false;
            textBox4.ReadOnly = true;
            pictureBox1.Visible = false;
            label4.Visible = false;
            button4.Visible = false; // обновить капчу
            button5.Visible = false; // продолжить после капчи

            textBox2.UseSystemPasswordChar = true;

            blockTimer.Interval = 1000;
            blockTimer.Tick += BlockTimer_Tick;

            // Сгенерируем первую капчу на всякий случай (картинка спрятана)
            GenerateCaptcha();
        }

        // --- КНОПКА: Войти ---
        private void button1_Click(object sender, EventArgs e)
        {
            if (softBlocked)
            {
                MessageBox.Show("Система заблокирована. Дождитесь окончания таймера.");
                return;
            }

            // После мягкой блокировки — следующая неудача ведёт к жёсткому блоку
            if (wasSoftBlocked && captchaShown && textBox3.Text != captchaText)
            {
                HardBlock();
                return;
            }

            // Если показана капча — нужно сначала её пройти
            if (captchaShown)
            {
                MessageBox.Show("Сначала введите капчу и нажмите «Продолжить».");
                return;
            }

            string login = textBox1.Text.Trim();
            string password = textBox2.Text;

            // Попытка авторизации
            string role, fullName;
            bool success = AuthenticateUser(login, password, out role, out fullName);

            // ✅ Записываем результат попытки в таблицу LoginHistory
            LogLoginAttempt(login, success);

            if (success)
            {
                // Если авторизация успешна — сбрасываем состояния
                ResetState();

                MessageBox.Show($"Добро пожаловать, {fullName} ({role})!");

                // Переход на форму каталога
                var f2 = new Form2(login, role, false, this);
                f2.Show();
                this.Hide();
            }
            else
            {
                failedLoginAttempts++;

                if (failedLoginAttempts == 1)
                {
                    MessageBox.Show("Неверный логин или пароль.");
                }
                else
                {
                    // После второй ошибки — капча
                    ShowCaptcha();
                }
            }
        }


        // --- КНОПКА: Показать/скрыть пароль ---
        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !textBox2.UseSystemPasswordChar;
            // можешь менять текст/иконку кнопки при желании
        }

        // --- КНОПКА: Обновить капчу ---
        private void button4_Click(object sender, EventArgs e)
        {
            GenerateCaptcha();
        }

        // --- КНОПКА: Продолжить (после капчи) ---
        private void button5_Click(object sender, EventArgs e)
        {
            if (!captchaShown) return;

            if (textBox3.Text == captchaText)
            {
                // капча пройдена → убираем ее и разрешаем повторить вход
                HideCaptcha();
                MessageBox.Show("Капча введена верно. Повторите попытку входа.");
            }
            else
            {
                failedCaptchaAttempts++;
                MessageBox.Show("Неверная капча!");

                if (failedCaptchaAttempts >= 2)
                {
                    // мягкая блокировка на 3 минуты
                    StartSoftBlock(TimeSpan.FromMinutes(3));
                }
                else
                {
                    // просто перерисуем капчу
                    GenerateCaptcha();
                    textBox3.Clear();
                    textBox3.Focus();
                }
            }
        }

        // --- Авторизация через БД (упрощенно) ---
        // Авторизация через DataAccess
        private bool AuthenticateUser(string login, string password, out string role, out string fullName)
        {
            role = null;
            fullName = null;

            try
            {
                string query = "SELECT r.RoleName, u.FullName FROM Users u " +
                                "INNER JOIN Roles r ON u.RoleID = r.RoleID " +
                                "WHERE u.Login=@Login AND u.PassHash=@Password";

                SqlParameter[] parameters =
                {
                new SqlParameter("@Login", login),
                new SqlParameter("@Password", password)
            };

                DataTable table = DataAccess.ExecuteQuery(query, parameters);
                if (table.Rows.Count > 0)
                {
                    role = table.Rows[0]["RoleName"].ToString();
                    fullName = table.Rows[0]["FullName"].ToString();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе: " + ex.Message);
                return false;
            }
        }

        // ===== КАПЧА =====
        private void ShowCaptcha()
        {
            captchaShown = true;
            failedCaptchaAttempts = 0;

            textBox3.Visible = true;
            pictureBox1.Visible = true;
            label4.Visible = true;
            button4.Visible = true;
            button5.Visible = true;

            label4.Text = "Введите символы с картинки:";
            GenerateCaptcha();
            textBox3.Clear();
            textBox3.Focus();
        }

        private void HideCaptcha()
        {
            captchaShown = false;

            textBox3.Visible = false;
            pictureBox1.Visible = false;
            label4.Visible = false;
            button4.Visible = false;
            button5.Visible = false;

            textBox3.Clear();
        }

        private void GenerateCaptcha()
        {
            // 5 символов, исключаем похожие
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            var rnd = new Random();
            captchaText = new string(Enumerable.Repeat(chars, 5)
                .Select(s => s[rnd.Next(s.Length)]).ToArray());

            // рисуем в pictureBox1
            pictureBox1.Image = CreateCaptchaImage(captchaText, 150, 50);
        }

        private Bitmap CreateCaptchaImage(string text, int w, int h)
        {
            var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                var rnd = new Random();
                // шум
                for (int i = 0; i < 100; i++)
                    bmp.SetPixel(rnd.Next(w), rnd.Next(h), Color.LightGray);

                using (var f = new Font("Segoe UI", 20, FontStyle.Bold))
                {
                    for (int i = 0; i < text.Length; i++)
                    {
                        int ox = rnd.Next(-2, 3), oy = rnd.Next(-2, 3);
                        g.DrawString(text[i].ToString(), f, Brushes.DarkGreen, 15 + i * 25 + ox, 10 + oy);
                    }
                }
                // линии
                for (int i = 0; i < 3; i++)
                    g.DrawLine(Pens.Gray, rnd.Next(w), rnd.Next(h), rnd.Next(w), rnd.Next(h));
            }
            return bmp;
        }

        // ===== БЛОКИРОВКИ =====
        private void StartSoftBlock(TimeSpan duration)
        {
            softBlocked = true;
            wasSoftBlocked = true;
            blockUntil = DateTime.Now.Add(duration);
            blockTimer.Start();

            // показываем таймер
            textBox4.Visible = true;
            UpdateBlockText();

            // во время блока прячем капчу и запрещаем ввод
            HideCaptcha();
            ToggleInputs(false);

            MessageBox.Show($"Система заблокирована на {duration.TotalMinutes:0} мин.");
        }

        private void BlockTimer_Tick(object sender, EventArgs e)
        {
            if (!softBlocked) { blockTimer.Stop(); return; }

            if (DateTime.Now >= blockUntil)
            {
                // окончание мягкой блокировки
                softBlocked = false;
                blockTimer.Stop();
                textBox4.Visible = false;
                ToggleInputs(true);
                failedCaptchaAttempts = 0;
                failedLoginAttempts = 0;
                MessageBox.Show("Блокировка снята. Попробуйте снова.");
            }
            else
            {
                UpdateBlockText();
            }
        }

        private void UpdateBlockText()
        {
            TimeSpan left = blockUntil - DateTime.Now;
            if (left.TotalSeconds > 0)
                textBox4.Text = $"Блокировка: {left.Minutes:D2}:{left.Seconds:D2}";
        }


        private void HardBlock()
        {
            // блок до перезапуска
            ToggleInputs(false);
            textBox4.Visible = true;
            textBox4.Text = "Доступ заблокирован. Перезапустите приложение.";
            MessageBox.Show("Повторная неудача. Доступ заблокирован до перезапуска приложения.");
            // Можно закрыть приложение сразу:
            // Application.Exit();
        }

        private void ToggleInputs(bool enabled)
        {
            textBox1.Enabled = enabled;
            textBox2.Enabled = enabled;
            button1.Enabled = enabled;
            button3.Enabled = enabled;
            // кнопки 4/5/капча прячутся/показываются отдельными методами
        }

        private void ResetState()
        {
            failedLoginAttempts = 0;
            failedCaptchaAttempts = 0;
            captchaShown = false;
            softBlocked = false;
            textBox4.Visible = false;
            HideCaptcha();
        }

        // Вход как гость
        private void button2_Click(object sender, EventArgs e)
        {
            Form2 mainForm = new Form2("Гость", "Гость", true, this);
            mainForm.Show();
            this.Hide();
        }




        // История Входа

        private void LogLoginAttempt(string login, bool success)
        {
            try
            {
                string ip = System.Net.Dns.GetHostAddresses(System.Net.Dns.GetHostName())
                             .FirstOrDefault(a => a.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)?
                             .ToString() ?? "Unknown";

                string query = @"
                    INSERT INTO LoginHistory (UserLogin, Success, IPAddress)
                    VALUES (@login, @success, @ip)";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@login", login),
                    new SqlParameter("@success", success),
                    new SqlParameter("@ip", ip)
                };

                DataAccess.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                // Лучше не мешать пользователю при ошибке записи лога
                Console.WriteLine("Ошибка записи в LoginHistory: " + ex.Message);
            }
        }

    }
}
