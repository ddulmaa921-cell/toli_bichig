#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace toli_bichig
{
    public partial class Form1 : Form
    {
        // Neg ugiin 3 helnii helber
        private class Entry
        {
            public string En { get; set; } = "";
            public string Mn { get; set; } = "";
            public string Ru { get; set; } = "";
            public bool Fav { get; set; } = false;
        }

        private List<Entry> toli = new List<Entry>();
        private bool showFavOnly = false;

        // Ugsiig ene file-d hadgalna (exe-giin hajuud)
        private readonly string filePath = Path.Combine(Application.StartupPath, "toli.txt");

        public Form1()
        {
            InitializeComponent();
            LoadData();
            RefreshList(null);
        }

        // ---------------- Data ----------------

        private void LoadData()
        {
            toli.Clear();

            if (File.Exists(filePath))
            {
                foreach (string line in File.ReadAllLines(filePath))
                {
                    string[] p = line.Split('\t');
                    if (p.Length >= 3)
                    {
                        toli.Add(new Entry
                        {
                            En = p[0],
                            Mn = p[1],
                            Ru = p[2],
                            Fav = p.Length >= 4 && p[3] == "1"
                        });
                    }
                }
            }

            if (toli.Count == 0)
            {
                SeedData();
                SaveData();
            }
        }

        private void SaveData()
        {
            var lines = toli.Select(w => w.En + "\t" + w.Mn + "\t" + w.Ru + "\t" + (w.Fav ? "1" : "0"));
            File.WriteAllLines(filePath, lines);
        }

        private void SeedData()
        {
            string[,] d =
            {
                { "zero",  "тэг",    "ноль" },
                { "one",   "нэг",    "один" },
                { "two",   "хоёр",   "два" },
                { "three", "гурав",  "три" },
                { "four",  "дөрөв",  "четыре" },
                { "five",  "тав",    "пять" },
                { "six",   "зургаа", "шесть" },
                { "seven", "долоо",  "семь" },
                { "eight", "найм",   "восемь" },
                { "nine",  "ес",     "девять" },
                { "ten",   "арав",   "десять" },
                { "book",     "ном",      "книга" },
                { "water",    "ус",       "вода" },
                { "fire",     "гал",      "огонь" },
                { "sun",      "нар",      "солнце" },
                { "moon",     "сар",      "луна" },
                { "friend",   "найз",     "друг" },
                { "home",     "гэр",      "дом" },
                { "horse",    "морь",     "лошадь" },
                { "school",   "сургууль", "школа" },
                { "teacher",  "багш",     "учитель" },
                { "mountain", "уул",      "гора" }
            };

            for (int i = 0; i < d.GetLength(0); i++)
            {
                toli.Add(new Entry { En = d[i, 0], Mn = d[i, 1], Ru = d[i, 2] });
            }
        }

        // ---------------- Helper ----------------

        private static string Clean(string s)
        {
            return s.Trim().Replace('\t', ' ');
        }

        private Entry GetSelected()
        {
            if (listView1.SelectedItems.Count == 0) return null;
            return listView1.SelectedItems[0].Tag as Entry;
        }

        // Jagsaaltyg shuuj dahin haruulna. select ugsun bol tuuniig songono.
        private void RefreshList(Entry select)
        {
            string f = txtSearch.Text.Trim();

            var result = toli.Where(w => !showFavOnly || w.Fav)
                             .Where(w => f == "" ||
                                         w.En.Contains(f, StringComparison.OrdinalIgnoreCase) ||
                                         w.Mn.Contains(f, StringComparison.OrdinalIgnoreCase) ||
                                         w.Ru.Contains(f, StringComparison.OrdinalIgnoreCase));

            listView1.BeginUpdate();
            listView1.Items.Clear();

            foreach (Entry w in result)
            {
                var item = new ListViewItem((w.Fav ? "★ " : "") + w.En);
                item.SubItems.Add(w.Mn);
                item.SubItems.Add(w.Ru);
                item.Tag = w;
                listView1.Items.Add(item);

                if (w == select)
                {
                    item.Selected = true;
                    item.EnsureVisible();
                }
            }

            listView1.EndUpdate();
        }

        private void ClearFields()
        {
            txtEn.Clear();
            txtRu.Clear();
            txtMn.Clear();
        }

        // Talbaruudyg unshaad shalgana. Zuv bol true.
        private bool ReadFields(out string en, out string mn, out string ru)
        {
            en = Clean(txtEn.Text);
            mn = Clean(txtMn.Text);
            ru = Clean(txtRu.Text);

            if (en == "" || mn == "" || ru == "")
            {
                MessageBox.Show("Англи, Монгол, Орос гурван талбарыг бүгдийг нь бөглөнө үү.",
                                "Анхааруулга", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // ---------------- Events ----------------

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshList(GetSelected());
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Entry w = GetSelected();
            if (w == null) return;

            txtEn.Text = w.En;
            txtRu.Text = w.Ru;
            txtMn.Text = w.Mn;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ReadFields(out string en, out string mn, out string ru)) return;

            bool exists = toli.Any(w =>
                string.Equals(w.En, en, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(w.Mn, mn, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(w.Ru, ru, StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                MessageBox.Show("Энэ үг аль хэдийн толинд байна.", "Мэдээлэл",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var entry = new Entry { En = en, Mn = mn, Ru = ru };
            toli.Add(entry);
            SaveData();

            txtSearch.Clear();
            RefreshList(entry);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Entry w = GetSelected();
            if (w == null)
            {
                MessageBox.Show("Засах үгээ жагсаалтаас сонгоно уу.", "Анхааруулга",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ReadFields(out string en, out string mn, out string ru)) return;

            w.En = en;
            w.Mn = mn;
            w.Ru = ru;
            SaveData();
            RefreshList(w);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Entry w = GetSelected();
            if (w == null)
            {
                MessageBox.Show("Устгах үгээ жагсаалтаас сонгоно уу.", "Анхааруулга",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var answer = MessageBox.Show("\"" + w.En + "\" гэсэн үгийг устгах уу?", "Баталгаажуулах",
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            toli.Remove(w);
            SaveData();
            ClearFields();
            RefreshList(null);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            listView1.SelectedItems.Clear();
            txtSearch.Clear();   // TextChanged ni jagsaaltyg shinechilne
            txtSearch.Focus();
        }

        // ★ Санах: songoson ugiig sanasan ugs-d nemne / hasna
        private void btnRemember_Click(object sender, EventArgs e)
        {
            Entry w = GetSelected();
            if (w == null)
            {
                MessageBox.Show("Санах үгээ жагсаалтаас сонгоно уу.", "Анхааруулга",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            w.Fav = !w.Fav;
            SaveData();
            RefreshList(w);
        }

        // Санасан үгс: zovhon sanasan ugsiig haruulah / buh ugiig haruulah
        private void btnFavorites_Click(object sender, EventArgs e)
        {
            showFavOnly = !showFavOnly;
            btnFavorites.Text = showFavOnly ? "Бүх үгс" : "Санасан үгс";
            RefreshList(null);
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Гурван хэлний толь бичиг\n" +
                "Англи • Монгол • Орос\n\n" +
                "Үгс: " + toli.Count + "\n\n" +
                "Нэр: М.Даваадулам\n" +
                "Код: M.SW24D022",
                "Тухай",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
