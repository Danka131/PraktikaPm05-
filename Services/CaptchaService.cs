using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Cinema.Services
{
    public class CaptchaService
    {
        private Random _random = new Random();
        private string _currentCode = "";

        public string Generate()
        {
            _currentCode = _random.Next(1000, 9999).ToString();
            return _currentCode;
        }

        public string GetCurrentCode()
        {
            return _currentCode;
        }

        public bool Validate(string input)
        {
            return _currentCode == input?.Trim();
        }

        // Создаёт картинку с кодом (использует встроенный System.Drawing)
        public Bitmap GenerateCaptchaImage(int width = 130, int height = 40)
        {
            Bitmap bitmap = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                // Фон
                g.Clear(Color.WhiteSmoke);

                // Рамка
                g.DrawRectangle(Pens.Gray, 0, 0, width - 1, height - 1);

                // Шум (линии)
                for (int i = 0; i < 8; i++)
                {
                    g.DrawLine(Pens.LightGray,
                        _random.Next(0, width), _random.Next(0, height),
                        _random.Next(0, width), _random.Next(0, height));
                }

                // Текст кода
                using (Font font = new Font("Arial", 14, FontStyle.Bold))
                using (Brush brush = new SolidBrush(Color.FromArgb(50, 50, 80)))
                {
                    SizeF textSize = g.MeasureString(_currentCode, font);
                    float x = (width - textSize.Width) / 2;
                    float y = (height - textSize.Height) / 2;
                    g.DrawString(_currentCode, font, brush, x, y);
                }
            }
            return bitmap;
        }
    }
}
