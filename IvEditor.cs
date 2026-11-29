using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Test
{
    // Pop-up IV customiser, built entirely in code (no designer file needed).
    // Usage:  using var dlg = new IvEditor(currentIvs, "Venusaur");
    //         if (dlg.ShowDialog(this) == DialogResult.OK) { use dlg.Ivs; }
    public class IvEditor : Form
    {
        static readonly string[] StatNames = { "HP", "Atk", "Def", "SpA", "SpD", "Spe" };

        // Gen 3 Hidden Power types, in the order the formula indexes them (no Normal / Fairy).
        static readonly string[] HpTypes =
        {
            "Fighting", "Flying", "Poison", "Ground", "Rock", "Bug", "Ghost", "Steel",
            "Fire", "Water", "Grass", "Electric", "Psychic", "Ice", "Dragon", "Dark"
        };

        // Hidden Power reads the IVs in the order HP, Atk, Def, Spe, SpA, SpD;
        // these are the matching indexes into our order (HP, Atk, Def, SpA, SpD, Spe).
        static readonly int[] HpOrder = { 0, 1, 2, 5, 3, 4 };

        public int[] Ivs { get; private set; }

        readonly NumericUpDown[] nums = new NumericUpDown[6];
        readonly TrackBar[] bars = new TrackBar[6];
        readonly Label hpLabel = new Label { AutoSize = true, Left = 15, Top = 262 };
        readonly ComboBox hpCombo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Left = 110, Top = 288, Width = 100 };
        bool syncing;

        public IvEditor(int[] current, string speciesName)
        {
            Ivs = (int[])current.Clone();

            Text = string.IsNullOrWhiteSpace(speciesName) ? "Customise IVs" : $"IVs - {speciesName}";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(350, 380);

            for (int i = 0; i < 6; i++)
            {
                int row = i, top = 15 + i * 34;
                Controls.Add(new Label { Text = StatNames[i], Left = 15, Top = top + 4, Width = 40 });

                var bar = new TrackBar { Minimum = 0, Maximum = 31, TickFrequency = 1, LargeChange = 4, Left = 55, Top = top - 2, Width = 190, Height = 30 };
                var num = new NumericUpDown { Minimum = 0, Maximum = 31, Left = 255, Top = top, Width = 60 };
                bars[i] = bar; nums[i] = num;

                bar.Scroll += (_, _) => Set(row, bar.Value);
                num.ValueChanged += (_, _) => Set(row, (int)num.Value);
                Controls.Add(bar); Controls.Add(num);
            }

            // quick presets
            int px = 15;
            /*foreach (var (text, ivs) in new (string, Func<int[]>)[]
            {
                ("All 31",       () => Enumerable.Repeat(31, 6).ToArray()),
                ("All 0",        () => new int[6]),
                ("0 Atk",        () => Spread(atk: 0)),
                ("0 Spe",        () => Spread(spe: 0)),
                ("0 Atk / 0 Spe",() => Spread(atk: 0, spe: 0)),
                ("Random",       () => { var r = new Random(); return Enumerable.Range(0, 6).Select(_ => r.Next(32)).ToArray(); }),
            }.Select(t => (t.Item1, t.Item2)))
            {
                var b = new Button { Text = text, Left = px, Top = 218, Height = 28, AutoSize = true };
                b.Click += (_, _) => SetAll(ivs());
                Controls.Add(b);
                px += b.PreferredSize.Width + 6;
                if (px > 300) { px = 15; }   // (6 short buttons fit on one row at this width)
            }*/

            // Hidden Power
            Controls.Add(hpLabel);
            Controls.Add(new Label { Text = "Hidden Power:", Left = 15, Top = 292, AutoSize = true });
            hpCombo.Items.AddRange(HpTypes);
            hpCombo.SelectedIndex = 13;   // Ice, a common pick
            Controls.Add(hpCombo);
            var setHp = new Button { Text = "Set IVs for it", Left = 220, Top = 286, Height = 28, AutoSize = true };
            setHp.Click += (_, _) => SetAll(IvsForHiddenPower(hpCombo.SelectedIndex));
            Controls.Add(setHp);

            var ok = new Button { Text = "OK", Left = 170, Top = 335, Width = 80, DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", Left = 258, Top = 335, Width = 80, DialogResult = DialogResult.Cancel };
            ok.Click += (_, _) => Ivs = nums.Select(n => (int)n.Value).ToArray();
            Controls.Add(ok); Controls.Add(cancel);
            AcceptButton = ok; CancelButton = cancel;

            SetAll(current);
        }

        // 31 everywhere except the stats given
        static int[] Spread(int atk = 31, int spe = 31)
        {
            var v = Enumerable.Repeat(31, 6).ToArray();
            v[1] = atk; v[5] = spe;
            return v;
        }

        void Set(int index, int value)
        {
            if (syncing) return;
            syncing = true;
            value = Math.Clamp(value, 0, 31);
            nums[index].Value = value;
            bars[index].Value = value;
            syncing = false;
            UpdateHiddenPowerLabel();
        }

        void SetAll(int[] values)
        {
            syncing = true;
            for (int i = 0; i < 6; i++)
            {
                int v = Math.Clamp(i < values.Length ? values[i] : 31, 0, 31);
                nums[i].Value = v;
                bars[i].Value = v;
            }
            syncing = false;
            UpdateHiddenPowerLabel();
        }

        void UpdateHiddenPowerLabel()
        {
            var (type, power) = HiddenPower(nums.Select(n => (int)n.Value).ToArray());
            hpLabel.Text = $"Hidden Power is {type} ({power} power).";
        }

        // Gen 3 formula: the lowest bit of each IV picks the type, the second-lowest bit sets the power.
        public static (string Type, int Power) HiddenPower(int[] iv)
        {
            int typeBits = 0, powerBits = 0;
            for (int k = 0; k < 6; k++)
            {
                int v = iv[HpOrder[k]];
                typeBits += (v & 1) << k;
                powerBits += ((v >> 1) & 1) << k;
            }
            return (HpTypes[typeBits * 15 / 63], powerBits * 40 / 63 + 30);
        }

        private void InitializeComponent()
        {

        }

        // IVs (each 30 or 31, so power is always 70) that give the wanted Hidden Power type,
        // keeping as many stats at 31 as possible.
        public static int[] IvsForHiddenPower(int typeIndex)
        {
            int best = -1, bestPop = -1;
            for (int m = 0; m < 64; m++)
            {
                if (m * 15 / 63 != typeIndex) continue;
                int pop = Convert.ToString(m, 2).Count(c => c == '1');
                if (pop >= bestPop) { best = m; bestPop = pop; }
            }
            var iv = new int[6];
            for (int k = 0; k < 6; k++)
                iv[HpOrder[k]] = ((best >> k) & 1) == 1 ? 31 : 30;
            return iv;
        }
    }
}
