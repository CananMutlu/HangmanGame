using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HangmanGame
{
    public partial class FormGame : Form
    {
        private List<(string kelime, string ipucu)> kelimeler = new List<(string, string)>
        {
            ("elma", "Kırmızı ve yuvarlak bir meyve."),
            ("bilgisayar", "Kod yazmak için kullandığımız cihaz."),
            ("kalem", "Yazmak için kullanılan ince uzun nesne."),
            ("bulut", "Gökyüzünde beyaz, pamuk gibi şey."),
            ("yazılım", "Donanımı yöneten görünmeyen zekâ."),
            ("kitap", "Sayfalardan oluşan, okumak için kullanılan nesne."),
            ("gitar", "Telli bir müzik aleti."),
            ("penguen", "Uçamayan, buzullarda yaşayan bir kuş."),
            ("zürafa", "Boynu en uzun olan hayvan."),
            ("şemsiye", "Yağmurdan korunmak için açılan eşya."),
            ("klavye", "Bilgisayara yazı yazmak için kullanılır."),
            ("gökkuşağı", "Yağmurdan sonra gökyüzünde görülen renkli yay."),
            ("kütüphane", "Kitapların toplu bulunduğu yer."),
            ("dondurma", "Yazın sevilen soğuk tatlı."),
            ("astronot", "Uzaya giden kişi."),
        };

        private string secilenKelime;
        private char[] gorunenKelime;
        private int kalanHak = 10;
        private int puan = 100;
        private List<char> yanlisTahminler = new List<char>();

        public FormGame()
        {
            InitializeComponent();
        }

        private void FormGame_Load(object sender, EventArgs e)
        {
            Random rnd = new Random();
            var secim = kelimeler[rnd.Next(kelimeler.Count)];
            secilenKelime = secim.kelime.ToLower();
            lblHint.Text = "İpucu: " + secim.ipucu;
            lblLength.Text = "Kelime Uzunluğu: " + secilenKelime.Length;
            gorunenKelime = new string('_', secilenKelime.Length).ToCharArray();
            lblWordDisplay.Text = string.Join(" ", gorunenKelime);
            lblWrongGuesses.Text = "Yanlış Tahminler: ";
            lblScore.Text = "PUAN: " + puan;
            picHangman.Image = Image.FromFile(Application.StartupPath + $"\\images\\0.jpg");
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            string giris = txtGuess.Text.ToLower();
            if (string.IsNullOrEmpty(giris) || giris.Length != 1 || !char.IsLetter(giris[0]))
            {
                MessageBox.Show("Lütfen geçerli bir harf girin.");
                return;
            }

            char harf = giris[0];
            txtGuess.Clear();

            if (gorunenKelime.Contains(harf) || yanlisTahminler.Contains(harf))
            {
                MessageBox.Show("Bu harfi zaten denediniz!");
                return;
            }

            if (secilenKelime.Contains(harf))
            {
                for (int i = 0; i < secilenKelime.Length; i++)
                {
                    if (secilenKelime[i] == harf)
                        gorunenKelime[i] = harf;
                }
            }
            else
            {
                kalanHak--;
                puan -= 10;
                yanlisTahminler.Add(harf);
                picHangman.Image = Image.FromFile(Application.StartupPath + $"\\images\\{10 - kalanHak}.jpg");
            }

            lblWordDisplay.Text = string.Join(" ", gorunenKelime);
            lblWrongGuesses.Text = "Yanlış Tahminler: " + string.Join(", ", yanlisTahminler);
            lblScore.Text = "PUAN: " + puan;

            if (!lblWordDisplay.Text.Contains("_"))
            {
                MessageBox.Show("Tebrikler! Kazandınız. 🎉");
                btnGuess.Enabled = false;
            }
            else if (kalanHak == 1)
            {
                MessageBox.Show($"Kaybettiniz! Kelime: {secilenKelime}");
                btnGuess.Enabled = false;
                lblWordDisplay.Text = string.Join(" ", secilenKelime.ToCharArray());
            }
        }

        private void btnEndGame_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
